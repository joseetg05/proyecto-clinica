PROYECTO CLINICA SALUD Y BIENESTAR
==================================

Como ejecutar
-------------

1. Bases de datos: MongoDB y SQL Server deben estar corriendo.

2. Cargar los datos:

   python cargar_datos_demo.py

   Borra todo y carga el juego de datos completo de la demostracion.
   (Para cargar solo los datos iniciales desde los JSON: python cargar_datos_mongo.py
    y el script Datos/sql/script.sql en SQL Server.)

3. Servidor de Python (socket, siempre primero):

   python ServidorAPI.py

4. Proyecto web (en otra terminal):

   cd ProyectoClinicaWeb
   dotnet run

   Queda en http://localhost:5260

La aplicacion de consola es aparte y se ejecuta con: python Principal.py


Cuentas de la demostracion
--------------------------

Todas usan la contrasena: demo123

  Empleados
    admin          Administrador
    recepcion      Recepcionista
    dr.ramirez     Medico (M001)
    dra.quesada    Medico (M002)
    recepcion.old  INACTIVO - no puede ingresar

  Clientes (el usuario es la identificacion)
    102340567   Maria Jimenez Solis      1 cita completada con factura pagada y 1 reservada
    118450023   Roberto Vargas Lopez     1 completada con factura pagada y 1 reservada
    205340112   Ana Rodriguez Castro     1 completada con factura PENDIENTE y 1 reservada
    119260680   Emanuel Torres Nunez     1 completada SIN factura y 1 cancelada
    401230456   Sofia Herrera Blanco     1 completada con factura pendiente y 1 cancelada
    123456789   Diego Salas Urena        1 cita reservada
    305670889   Valeria Campos Rojas     cita para MANANA (no se puede cancelar)
    208990334   Luis Mena Alfaro         INACTIVO - no puede ingresar


Que se puede mostrar con estos datos
------------------------------------

  - Los tres roles de empleado y los clientes.
  - Cuentas inactivas que no pueden ingresar (recepcion.old, 208990334).
  - Medico inactivo (M006) que no aparece al agendar.
  - Especialidad inactiva (Nutricion) y servicio descontinuado.
  - Citas en los tres estados: Completada, Reservada y Cancelada.
  - Facturas pagadas (Efectivo y Tarjeta) y pendientes de pago.
  - La cita #5 de Emanuel Torres esta completada SIN factura: sirve para
    cobrar en vivo durante la presentacion.
  - La cita de Valeria Campos es para manana: al intentar cancelarla el
    sistema avisa que faltan menos de 2 dias.
  - Horarios de 4 semanas (la pasada, la actual y las dos siguientes) para
    navegar la agenda semanal hacia atras y hacia adelante.
