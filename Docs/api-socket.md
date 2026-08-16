# API por sockets

El proyecto de Python funciona como servidor: expone la lógica de negocio (BL)
a través de un socket TCP para que el ProyectoClinicaWeb la consulte.
La aplicación de consola (`Principal.py`) sigue funcionando igual y por aparte.

## Cómo levantarlo

```
python ServidorAPI.py
```

Por defecto escucha en `localhost:8000`. Se puede cambiar con las variables de
entorno `API_HOST` y `API_PUERTO`.

Para probarlo sin el proyecto web:

```
python ClientePrueba.py ping
python ClientePrueba.py listar_medicos
python ClientePrueba.py horarios_disponibles '{"codigo_medico": "M001"}'
```

## Protocolo

Una petición por conexión. El mensaje es un objeto JSON en una sola línea,
terminado en salto de línea (`\n`), codificado en UTF-8.

Petición:

```json
{"accion": "reservar_cita", "datos": {"identificacion_paciente": "102340567", "codigo_medico": "M001", "id_horario": 12}}
```

Respuesta:

```json
{"ok": true, "mensaje": "Cita reservada correctamente.", "datos": {"id_cita": 5, "...": "..."}}
```

Cuando algo falla, `ok` es `false`, `mensaje` explica el motivo y `datos` es `null`.
El servidor nunca se cae por un error de una petición: lo devuelve como respuesta.

## Hilos

Cada conexión se atiende en su propio hilo, así que varios clientes pueden
consultar al mismo tiempo. Cada petición crea sus propios servicios de BL,
por lo que no comparten estado entre sí.

Las acciones que **escriben** datos y todas las que usan **SQL Server** se
ejecutan dentro de un candado (`threading.Lock`), por dos razones:

- al guardar en MongoDB se reemplaza la colección completa, y dos escrituras
  simultáneas sobre la misma colección podrían perder datos;
- la conexión de `pyodbc` es una sola y compartida, y no es segura entre hilos.

Las consultas que solo leen de MongoDB no usan el candado, así que sí corren
en paralelo de verdad.

## Acciones disponibles

### Consultas (MongoDB, en paralelo)

| Acción | Datos que recibe | Devuelve |
|---|---|---|
| `ping` | — | `"pong"` |
| `listar_especialidades` | — | lista de especialidades |
| `listar_medicos` | — | lista de médicos |
| `obtener_medico` | `codigo` | un médico |
| `buscar_medicos` | `nombre`, `apellido`, `ids_especialidad`, `fecha_disponible` (todos opcionales) | lista de médicos (vista pública) |
| `listar_pacientes` | — | lista de pacientes |
| `obtener_paciente` | `identificacion` | un paciente |
| `listar_horarios` | `codigo_medico`, `fecha` (opcional) | lista de slots |
| `horarios_disponibles` | `codigo_medico`, `fecha` (opcional) | lista de slots libres |

### Escrituras en MongoDB

| Acción | Datos que recibe |
|---|---|
| `registrar_paciente` | los campos del paciente (`identificacion`, `nacionalidad`, `nombre`, `apellido1`, `apellido2`, `telefono`, `correo`, `padecimientos`, `tratamientos`) |
| `modificar_paciente` | `identificacion`, `cambios` |
| `registrar_medico` | los campos del médico (`codigo`, `identificacion`, `nombre`, `apellido1`, `apellido2`, `telefono_personal`, `correo_personal`, `telefono_clinica`, `correo_clinica`, `especialidades`) |
| `modificar_medico` | `codigo`, `cambios` |
| `asignar_especialidades` | `codigo`, `ids_especialidad` |
| `registrar_especialidad` | `nombre` |
| `modificar_especialidad` | `id_especialidad`, `nombre` |
| `generar_horarios` | `codigo_medico`, `fecha`, `hora_inicio`, `hora_fin` |
| `marcar_no_disponible` | `codigo_medico`, `fecha`, `hora_inicio` (opcional) |

### Citas y facturación (SQL Server)

| Acción | Datos que recibe |
|---|---|
| `listar_citas` | `identificacion_paciente`, `codigo_medico`, `fecha` o `estado` (se usa el primero que venga; sin filtros devuelve todas) |
| `obtener_cita` | `id_cita` |
| `reservar_cita` | `identificacion_paciente`, `codigo_medico`, `id_horario` |
| `cancelar_cita` | `id_cita` |
| `reprogramar_cita` | `id_cita`, `id_horario` |
| `listar_servicios` | — |
| `generar_factura` | `id_cita`, `lineas` (lista de `{"id_servicio": n, "cantidad": n}`) |
| `obtener_factura` | `id_cita` |
| `registrar_pago` | `id_cita`, `metodo_pago` |
