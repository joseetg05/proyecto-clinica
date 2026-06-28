"""Clase Especialidad del dominio de la clínica"""


class Especialidad:
    """Representa una especialidad médica"""

    def __init__(self, id_especialidad, nombre):
        """Crea una especialidad validando sus datos"""
        if not isinstance(id_especialidad, int) or id_especialidad <= 0:
            raise ValueError("El id_especialidad debe ser un entero positivo.")
        if not nombre.strip():
            raise ValueError("El nombre de la especialidad no puede estar vacío.")

        self.id_especialidad = id_especialidad
        self.nombre = nombre.strip()

    def to_dict(self) -> dict:
        """Convierte la especialidad a diccionario para guardar en JSON"""
        return {
            "id_especialidad": self.id_especialidad,
            "nombre": self.nombre
        }

    @classmethod
    def from_dict(cls, data):
        """Crea una Especialidad a partir de un diccionario leído del JSON"""
        return cls(
            id_especialidad=data["id_especialidad"],
            nombre=data["nombre"]
        )

    def __str__(self) -> str:
        return f"[{self.id_especialidad}] {self.nombre}"
