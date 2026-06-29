"""Servicio de lógica de negocio para citas"""

from datetime import datetime, timedelta
from Entidades.cita import Cita
from Entidades.constantes import FORMATO_FECHA, MAX_DIAS_ANTICIPACION
from DAL.repositorio import cargar_citas, guardar_citas


class ServicioCitas:
    """Gestiona la reserva, cancelación y consulta de citas médicas"""

    def __init__(self, serv_horarios, serv_pacientes, serv_medicos):
        """Carga las citas desde el repositorio e inicializa las dependencias"""
        self.citas = cargar_citas()
        self.serv_horarios = serv_horarios
        self.serv_pacientes = serv_pacientes
        self.serv_medicos = serv_medicos

    def _siguiente_id(self) -> int:
        """Retorna el próximo id disponible para una cita"""
        if not self.citas:
            return 1
        return max(c.id_cita for c in self.citas) + 1

    def reservar(self, identificacion_paciente: str, codigo_medico: str,
                 id_horario: int) -> tuple:
        """Reserva una cita validando paciente, médico, slot y restricciones de tiempo"""
        # 1. Paciente existe
        paciente = self.serv_pacientes.buscar_por_identificacion(identificacion_paciente)
        if paciente is None:
            return False, f"No se encontró un paciente con identificación '{identificacion_paciente}'.", None

        # 2. Médico existe
        medico = self.serv_medicos.buscar_por_codigo(codigo_medico)
        if medico is None:
            return False, f"No se encontró un médico con código '{codigo_medico}'.", None

        # 3. Slot existe y pertenece al médico
        slot = self.serv_horarios.buscar_slot(id_horario)
        if slot is None:
            return False, f"No se encontró el slot con id '{id_horario}'.", None
        if slot.codigo_medico != codigo_medico:
            return False, "El slot no pertenece al médico indicado.", None

        # 4. Validación clínica del slot
        valido, motivo = slot.es_valido()
        if not valido:
            return False, f"El slot no es válido: {motivo}", None

        # 5. Disponibilidad
        if not slot.disponible:
            return False, "El slot ya está ocupado.", None

        # 6. Anticipación: hoy <= fecha_slot <= hoy + 30 días
        hoy = datetime.today().date()
        fecha_slot = datetime.strptime(slot.fecha, FORMATO_FECHA).date()
        if fecha_slot < hoy:
            return False, "No se puede reservar una cita en una fecha pasada.", None
        if fecha_slot > hoy + timedelta(days=MAX_DIAS_ANTICIPACION):
            return False, f"No se puede reservar con más de {MAX_DIAS_ANTICIPACION} días de anticipación.", None

        # Todo correcto: marcar slot ocupado y crear la cita
        slot.cambiar_disponibilidad(False)
        self.serv_horarios.guardar()

        nueva_cita = Cita(
            id_cita=self._siguiente_id(),
            identificacion_paciente=identificacion_paciente,
            codigo_medico=codigo_medico,
            id_horario=id_horario,
            fecha=slot.fecha,
            hora=slot.hora_inicio
        )
        self.citas.append(nueva_cita)
        self.guardar()
        return True, "Cita reservada correctamente.", nueva_cita

    def cancelar(self, id_cita: int) -> tuple:
        """Cancela una cita y libera el slot asociado"""
        cita = None
        for c in self.citas:
            if c.id_cita == id_cita:
                cita = c
                break

        if cita is None:
            return False, f"No se encontró una cita con id '{id_cita}'.", None

        if cita.estado == "Cancelada":
            return False, "La cita ya está cancelada.", None

        cita.cambiar_estado("Cancelada")

        # Liberar el slot asociado
        slot = self.serv_horarios.buscar_slot(cita.id_horario)
        if slot is not None:
            slot.cambiar_disponibilidad(True)
            self.serv_horarios.guardar()

        self.guardar()
        return True, "Cita cancelada correctamente.", cita

    def guardar(self) -> None:
        """Persiste la lista de citas en el repositorio"""
        guardar_citas(self.citas)
