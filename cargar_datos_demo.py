"""Carga un juego de datos completo para la demostración del sistema.

BORRA todo lo que haya en MongoDB y en SQL Server y lo reemplaza por datos
pensados para mostrar el sistema funcionando: médicos y pacientes activos e
inactivos, horarios de varias semanas, citas en los tres estados y facturas
pendientes y pagadas.

Se ejecuta desde la raíz del proyecto:
    python cargar_datos_demo.py

Todas las cuentas quedan con la contraseña: demo123
"""

from datetime import date, timedelta

from Entidades.cita import Cita
from Entidades.clinica import Clinica
from Entidades.detalle_factura import DetalleFactura
from Entidades.especialidad import Especialidad
from Entidades.factura import Factura
from Entidades.horario import Horario
from Entidades.medico import Medico
from Entidades.paciente import Paciente
from Entidades.servicio import Servicio
from Entidades.usuario import Usuario

from BL.seguridad import generar_hash
from DAL import repositorio, sqlserver
from DAL.mongo import guardar_documentos

CONTRASENA_DEMO = "demo123"

# Todas las fechas se calculan a partir de hoy, así el juego de datos sigue
# sirviendo cualquier día que se ejecute
HOY = date.today()


def _fecha(dias: int) -> str:
    """Retorna la fecha de hoy más (o menos) los días indicados, como texto.

    Si cae sábado o domingo se corre al lunes siguiente, porque los horarios
    solo se generan de lunes a viernes.
    """
    fecha = HOY + timedelta(days=dias)
    while fecha.weekday() > 4:
        fecha += timedelta(days=1)
    return fecha.strftime("%Y-%m-%d")


# ---------------------------------------------------------------------------
# MongoDB
# ---------------------------------------------------------------------------

def cargar_especialidades() -> list:
    """Seis especialidades activas y una inactiva, para mostrar el estado"""
    especialidades = [
        Especialidad(1, "Cardiología"),
        Especialidad(2, "Pediatría"),
        Especialidad(3, "Medicina General"),
        Especialidad(4, "Dermatología"),
        Especialidad(5, "Oftalmología"),
        Especialidad(6, "Ginecología"),
        Especialidad(7, "Nutrición", activo=False),
    ]
    repositorio.guardar_especialidades(especialidades)
    return especialidades


def cargar_medicos() -> list:
    """Cinco médicos activos con varias especialidades y uno inactivo"""
    medicos = [
        Medico("M001", "105340221", "Carlos", "Ramírez", "Solano",
               "83421100", "c.ramirez@personal.com",
               "22341100", "c.ramirez@clinica.com", [1, 3]),
        Medico("M002", "204580332", "Laura", "Quesada", "Mora",
               "83421101", "l.quesada@personal.com",
               "22341101", "l.quesada@clinica.com", [2, 3]),
        Medico("M003", "108970445", "Andrés", "Mora", "Vega",
               "83421102", "a.mora@personal.com",
               "22341102", "a.mora@clinica.com", [4, 1]),
        Medico("M004", "303450778", "Patricia", "Núñez", "Rojas",
               "83421103", "p.nunez@personal.com",
               "22341103", "p.nunez@clinica.com", [5]),
        Medico("M005", "112230669", "Javier", "Fonseca", "Arias",
               "83421104", "j.fonseca@personal.com",
               "22341104", "j.fonseca@clinica.com", [6, 3]),
        # Médico eliminado: no debe aparecer en las búsquedas ni al agendar
        Medico("M006", "115560998", "Elena", "Castro", "Rivas",
               "83421105", "e.castro@personal.com",
               "22341105", "e.castro@clinica.com", [3], activo=False),
    ]
    repositorio.guardar_medicos(medicos)
    return medicos


def cargar_pacientes() -> list:
    """Siete pacientes activos y uno inactivo"""
    pacientes = [
        Paciente("102340567", "Costarricense", "María", "Jiménez", "Solís",
                 "88112233", "maria.jimenez@correo.com",
                 padecimientos=["Hipertensión"], tratamientos=["Enalapril 10mg"]),
        Paciente("118450023", "Costarricense", "Roberto", "Vargas", "López",
                 "87892345", "r.vargas@correo.com"),
        Paciente("205340112", "Costarricense", "Ana", "Rodríguez", "Castro",
                 "86554433", "ana.rodriguez@correo.com",
                 padecimientos=["Asma"]),
        Paciente("119260680", "Costarricense", "Emanuel", "Torres", "Núñez",
                 "85667788", "emanuel.torres@correo.com"),
        Paciente("401230456", "Nicaragüense", "Sofía", "Herrera", "Blanco",
                 "84223344", "sofia.herrera@correo.com",
                 padecimientos=["Diabetes tipo 2"], tratamientos=["Metformina 850mg"]),
        Paciente("123456789", "Costarricense", "Diego", "Salas", "Ureña",
                 "83445566", "diego.salas@correo.com"),
        Paciente("305670889", "Panameña", "Valeria", "Campos", "Rojas",
                 "82337788", "valeria.campos@correo.com"),
        # Paciente eliminado: no puede agendar citas
        Paciente("208990334", "Costarricense", "Luis", "Mena", "Alfaro",
                 "81119900", "luis.mena@correo.com", activo=False),
    ]
    repositorio.guardar_pacientes(pacientes)
    return pacientes


def cargar_usuarios() -> list:
    """Cuentas de los tres roles de empleado y de varios clientes.
    Se incluye un empleado y un cliente inactivos, que no pueden ingresar."""
    clave = generar_hash(CONTRASENA_DEMO)

    usuarios = [
        Usuario("admin", clave, "Administrador"),
        Usuario("recepcion", clave, "Recepcionista"),
        Usuario("dr.ramirez", clave, "Medico", referencia="M001"),
        Usuario("dra.quesada", clave, "Medico", referencia="M002"),
        # Empleado eliminado: no debe poder ingresar
        Usuario("recepcion.old", clave, "Recepcionista", activo=False),

        Usuario("102340567", clave, "Cliente", referencia="102340567"),
        Usuario("118450023", clave, "Cliente", referencia="118450023"),
        Usuario("205340112", clave, "Cliente", referencia="205340112"),
        Usuario("119260680", clave, "Cliente", referencia="119260680"),
        Usuario("401230456", clave, "Cliente", referencia="401230456"),
        Usuario("123456789", clave, "Cliente", referencia="123456789"),
        # Esta clienta tiene una cita para mañana: sirve para mostrar que el
        # sistema no deja cancelar con menos de 2 días de anticipación
        Usuario("305670889", clave, "Cliente", referencia="305670889"),
        # Cliente eliminado: no debe poder ingresar
        Usuario("208990334", clave, "Cliente", referencia="208990334", activo=False),
    ]
    repositorio.guardar_usuarios(usuarios)
    return usuarios


def cargar_clinica() -> Clinica:
    """Datos generales de la clínica"""
    clinica = Clinica(
        nombre="Clínica Salud y Bienestar",
        direccion="Av. Central 120, San José, Costa Rica",
        telefono="22340000",
        correo="info@saludybienestar.cr",
        hora_apertura="07:00",
        hora_cierre="19:00",
        dias_laborales=["Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"]
    )
    repositorio.guardar_clinica(clinica)
    return clinica


def cargar_horarios(codigos_medicos: list) -> list:
    """Genera slots de 30 minutos para cada médico activo.

    Se cubren cuatro semanas: la pasada (para el historial), la actual y las
    dos siguientes (dentro del mes de anticipación que permite el sistema).
    """
    horas = ["08:00", "08:30", "09:00", "09:30", "10:00", "10:30"]
    horarios = []
    siguiente_id = 1

    # Lunes de la semana pasada
    lunes_actual = HOY - timedelta(days=(HOY.weekday()))
    primer_lunes = lunes_actual - timedelta(days=7)

    for semana in range(4):
        for dia in range(5):                      # lunes a viernes
            fecha = primer_lunes + timedelta(days=semana * 7 + dia)
            for codigo in codigos_medicos:
                for hora in horas:
                    fin_h = int(hora[:2])
                    fin_m = int(hora[3:]) + 30
                    if fin_m >= 60:
                        fin_h += 1
                        fin_m -= 60
                    horarios.append(Horario(
                        siguiente_id, codigo,
                        fecha.strftime("%Y-%m-%d"),
                        hora, f"{fin_h:02d}:{fin_m:02d}"
                    ))
                    siguiente_id += 1

    repositorio.guardar_horarios(horarios)
    return horarios


# ---------------------------------------------------------------------------
# SQL Server
# ---------------------------------------------------------------------------

def limpiar_sql() -> None:
    """Borra las tablas de SQL Server y reinicia los contadores de id"""
    sqlserver.ejecutar_accion("DELETE FROM DetalleFactura")
    sqlserver.ejecutar_accion("DELETE FROM Facturas")
    sqlserver.ejecutar_accion("DELETE FROM Citas")
    sqlserver.ejecutar_accion("DELETE FROM Servicios")

    for tabla in ("DetalleFactura", "Facturas", "Citas", "Servicios"):
        sqlserver.ejecutar_accion(f"DBCC CHECKIDENT ('{tabla}', RESEED, 0)")


def cargar_servicios() -> list:
    """Catálogo de servicios facturables, con uno inactivo"""
    servicios = [
        Servicio(None, "Consulta general", 25000, "Consulta médica general de valoración"),
        Servicio(None, "Consulta especializada", 40000, "Consulta con médico especialista"),
        Servicio(None, "Toma de presión arterial", 5000, "Control de presión arterial"),
        Servicio(None, "Aplicación de inyección", 8000, "Aplicación de medicamento inyectable"),
        Servicio(None, "Electrocardiograma", 35000, "Estudio del ritmo cardíaco"),
        Servicio(None, "Laboratorio básico", 18000, "Hemograma y química sanguínea"),
        # Servicio descontinuado: no debe ofrecerse al cobrar
        Servicio(None, "Consulta a domicilio", 60000, "Servicio descontinuado", activo=False),
    ]
    for s in servicios:
        s.id_servicio = repositorio.insertar_servicio(s)
    return servicios


def _ocupar(horarios: list, codigo: str, fecha: str, hora: str):
    """Busca el slot de ese médico, fecha y hora, y lo marca como ocupado"""
    for h in horarios:
        if h.codigo_medico == codigo and h.fecha == fecha and h.hora_inicio == hora:
            h.disponible = False
            return h
    return None


def cargar_citas(horarios: list) -> list:
    """Crea citas en los tres estados: completadas, reservadas y canceladas.

    Cada cita ocupa su slot, menos las canceladas, que lo liberan.
    """
    lunes_pasado = (HOY - timedelta(days=HOY.weekday() + 7)).strftime("%Y-%m-%d")
    martes_pasado = (HOY - timedelta(days=HOY.weekday() + 6)).strftime("%Y-%m-%d")

    # (paciente, médico, fecha, hora, estado)
    planeadas = [
        # --- Completadas la semana pasada: sirven para el historial y el cobro
        ("102340567", "M001", lunes_pasado, "08:00", "Completada"),
        ("118450023", "M002", lunes_pasado, "09:00", "Completada"),
        ("205340112", "M001", martes_pasado, "08:30", "Completada"),
        ("401230456", "M003", martes_pasado, "10:00", "Completada"),
        ("119260680", "M005", lunes_pasado, "10:30", "Completada"),

        # --- Reservadas a futuro: se pueden reprogramar y cancelar
        ("102340567", "M001", _fecha(7), "08:00", "Reservada"),
        ("118450023", "M004", _fecha(8), "09:00", "Reservada"),
        ("205340112", "M002", _fecha(9), "10:00", "Reservada"),
        ("123456789", "M005", _fecha(14), "08:30", "Reservada"),

        # --- Reservada para mañana: NO se puede cancelar (regla de 2 días)
        ("305670889", "M003", _fecha(1), "09:30", "Reservada"),

        # --- Canceladas
        ("119260680", "M002", _fecha(10), "08:00", "Cancelada"),
        ("401230456", "M001", _fecha(11), "10:30", "Cancelada"),
    ]

    citas = []
    for identificacion, codigo, fecha, hora, estado in planeadas:
        slot = _ocupar(horarios, codigo, fecha, hora)
        if slot is None:
            print(f"  OJO: no hay slot para {codigo} el {fecha} a las {hora}")
            continue

        # Las canceladas liberan el slot, como hace el sistema al cancelar
        if estado == "Cancelada":
            slot.disponible = True

        cita = Cita(None, identificacion, codigo, slot.id_horario,
                    fecha, hora, estado)
        cita.id_cita = repositorio.insertar_cita(cita)
        citas.append(cita)

    repositorio.guardar_horarios(horarios)
    return citas


def cargar_facturas(citas: list, servicios: list) -> list:
    """Factura las citas completadas: dos pagadas, dos pendientes y una sin
    facturar, para poder mostrar el cobro en vivo durante la demostración."""
    completadas = [c for c in citas if c.estado == "Completada"]

    # (cita, [(servicio, cantidad)], estado, metodo_pago)
    planeadas = [
        (completadas[0], [(servicios[0], 1), (servicios[2], 2)], "Pagada", "Efectivo"),
        (completadas[1], [(servicios[1], 1), (servicios[4], 1)], "Pagada", "Tarjeta"),
        (completadas[2], [(servicios[0], 1)], "Pendiente", None),
        (completadas[3], [(servicios[5], 1), (servicios[3], 1)], "Pendiente", None),
        # completadas[4] queda SIN factura: es la que se cobra en la demo
    ]

    facturas = []
    for cita, lineas, estado, metodo in planeadas:
        subtotal = sum(s.precio * cantidad for s, cantidad in lineas)

        factura = Factura(None, cita.id_cita, cita.identificacion_paciente,
                          subtotal=subtotal, estado=estado, metodo_pago=metodo)
        factura.id_factura = repositorio.insertar_factura(factura)

        for servicio, cantidad in lineas:
            detalle = DetalleFactura(None, factura.id_factura,
                                     servicio.id_servicio, cantidad, servicio.precio)
            repositorio.insertar_detalle_factura(detalle)

        facturas.append(factura)

    return facturas


# ---------------------------------------------------------------------------

def main():
    """Borra todo y vuelve a cargar el juego de datos de la demostración"""
    print("Limpiando MongoDB...")
    for coleccion in ("pacientes", "doctores", "especialidades", "horarios",
                      "usuarios", "clinica"):
        guardar_documentos(coleccion, [])

    print("Limpiando SQL Server...")
    limpiar_sql()

    print("\nCargando MongoDB:")
    especialidades = cargar_especialidades()
    print(f"  especialidades: {len(especialidades)} (1 inactiva)")

    medicos = cargar_medicos()
    activos = [m for m in medicos if m.activo]
    print(f"  médicos: {len(medicos)} ({len(activos)} activos, 1 inactivo)")

    pacientes = cargar_pacientes()
    print(f"  pacientes: {len(pacientes)} (1 inactivo)")

    usuarios = cargar_usuarios()
    print(f"  usuarios: {len(usuarios)} (2 inactivos)")

    cargar_clinica()
    print("  datos de la clínica: cargados")

    horarios = cargar_horarios([m.codigo for m in activos])
    print(f"  horarios: {len(horarios)} slots en 4 semanas")

    print("\nCargando SQL Server:")
    servicios = cargar_servicios()
    print(f"  servicios: {len(servicios)} (1 inactivo)")

    citas = cargar_citas(horarios)
    completadas = len([c for c in citas if c.estado == "Completada"])
    reservadas = len([c for c in citas if c.estado == "Reservada"])
    canceladas = len([c for c in citas if c.estado == "Cancelada"])
    print(f"  citas: {len(citas)} ({completadas} completadas, "
          f"{reservadas} reservadas, {canceladas} canceladas)")

    facturas = cargar_facturas(citas, servicios)
    pagadas = len([f for f in facturas if f.estado == "Pagada"])
    print(f"  facturas: {len(facturas)} ({pagadas} pagadas, "
          f"{len(facturas) - pagadas} pendientes)")

    print("\nListo. Todas las cuentas usan la contraseña:", CONTRASENA_DEMO)
    print("\n  Empleados:  admin | recepcion | dr.ramirez | dra.quesada")
    print("  Clientes:   102340567 | 118450023 | 205340112 | 119260680")
    print("              401230456 | 123456789 | 305670889")
    print("  Inactivos:  recepcion.old | 208990334  (no pueden ingresar)")


if __name__ == "__main__":
    main()
