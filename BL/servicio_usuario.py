"""Servicio de lógica de para autenticación de usuarios"""

from DAL.repositorio import cargar_usuarios


class ServicioUsuarios:
    """Gestiona el login de clientes y empleados"""

    def __init__(self):
        """Carga los usuarios desde el repositorio e inicializa el índice"""
        self.usuarios = cargar_usuarios()
        self.indice = {u.usuario: u for u in self.usuarios}

    def _validar_login(self, nombre_usuario: str, contrasena: str, rol_esperado: str) -> tuple:
        """Lógica compartida de validación entre login de cliente y de empleado.
        Retorna (exito, mensaje, usuario)"""
        usuario = self.indice.get(nombre_usuario)

        if usuario is None:
            return False, "Usuario o contraseña incorrectos.", None

        if usuario.contrasena != contrasena:
            return False, "Usuario o contraseña incorrectos.", None

        if not usuario.activo:
            return False, "Esta cuenta se encuentra inactiva.", None

        # Un cliente no puede loguearse como empleado y viceversa
        if rol_esperado == "Cliente" and usuario.rol != "Cliente":
            return False, "Esta cuenta no corresponde a un cliente.", None
        if rol_esperado == "Empleado" and usuario.rol == "Cliente":
            return False, "Esta cuenta no corresponde a un empleado.", None

        return True, "Inicio de sesión exitoso.", usuario

    def login_cliente(self, nombre_usuario: str, contrasena: str) -> tuple:
        """Valida el login de un cliente (solo usuarios activos con rol Cliente)"""
        return self._validar_login(nombre_usuario, contrasena, "Cliente")

    def login_empleado(self, nombre_usuario: str, contrasena: str) -> tuple:
        """Valida el login de un empleado (solo empleados activos, cualquier
        rol distinto de Cliente: Administrador, Recepcionista o Medico)"""
        return self._validar_login(nombre_usuario, contrasena, "Empleado")