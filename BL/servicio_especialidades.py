"""Servicio de lógica de negocio para especialidades"""

from Entidades.especialidad import Especialidad
from DAL.repositorio import cargar_especialidades, guardar_especialidades


class ServicioEspecialidades:
    """Gestiona el registro, modificación y consulta de especialidades"""

    def __init__(self):
        """Carga las especialidades desde el repositorio e inicializa el índice"""
        self.especialidades = cargar_especialidades()
        self.indice = {e.id_especialidad: e for e in self.especialidades}

    def _nombre_duplicado(self, nombre: str) -> bool:
        """Verifica si ya existe una especialidad con el mismo nombre (case-insensitive)"""
        nombre_normalizado = nombre.strip().lower()
        return any(e.nombre.strip().lower() == nombre_normalizado for e in self.especialidades)

    def registrar(self, nombre: str) -> tuple:
        """Registra una nueva especialidad con id autogenerado"""
        if self._nombre_duplicado(nombre):
            return False, f"Ya existe una especialidad con el nombre '{nombre.strip()}'.", None

        nuevo_id = max(self.indice.keys()) + 1 if self.indice else 1

        try:
            nueva = Especialidad(nuevo_id, nombre)
        except ValueError as e:
            return False, str(e), None

        self.especialidades.append(nueva)
        self.indice[nueva.id_especialidad] = nueva
        self.guardar()
        return True, "Especialidad registrada correctamente.", nueva

    def modificar(self, id_especialidad: int, nombre: str) -> tuple:
        """Modifica el nombre de una especialidad existente"""
        especialidad = self.indice.get(id_especialidad)
        if especialidad is None:
            return False, f"No se encontró una especialidad con id '{id_especialidad}'.", None

        if self._nombre_duplicado(nombre) and nombre.strip().lower() != especialidad.nombre.strip().lower():
            return False, f"Ya existe una especialidad con el nombre '{nombre.strip()}'.", None

        try:
            actualizada = Especialidad(id_especialidad, nombre)
        except ValueError as e:
            return False, str(e), None

        pos = self.especialidades.index(especialidad)
        self.especialidades[pos] = actualizada
        self.indice[id_especialidad] = actualizada
        self.guardar()
        return True, "Especialidad modificada correctamente.", actualizada

    def listar(self) -> list:
        """Retorna la lista de todas las especialidades"""
        return self.especialidades

    def existe(self, id_especialidad: int) -> bool:
        """Verifica si existe una especialidad con el id dado"""
        return id_especialidad in self.indice

    def guardar(self) -> None:
        """Persiste la lista de especialidades en el repositorio"""
        guardar_especialidades(self.especialidades)
