# Manual de conexión y operación de la API

Este manual explica cómo levantar el servidor de la clínica y cómo consumirlo
desde otro programa (por ejemplo el ProyectoClinicaWeb).

El detalle de cada acción está en [api-socket.md](api-socket.md). Aquí se explica
el "cómo se usa".

---

## 1. Qué es esta API

El proyecto de Python tiene tres capas: Entidades, BL (lógica de negocio) y DAL
(acceso a datos). La API es una cuarta capa que expone esa misma lógica por un
**socket TCP**, para que otro programa pueda usarla sin repetir las reglas del
negocio.

```
ProyectoClinicaWeb  ──socket TCP──>  API  ──>  BL  ──>  DAL  ──>  MongoDB
                                                                  SQL Server
```

Importante: **no es HTTP**. No se puede consultar desde el navegador ni desde
Postman. Se conecta por socket, igual que el ejemplo visto en clase.

La aplicación de consola (`Principal.py`) sigue funcionando aparte y usa la
misma BL.

---

## 2. Requisitos

| Requisito | Para qué |
|---|---|
| Python 3.9 o superior | ejecutar el servidor |
| `pymongo` | conexión a MongoDB |
| `pyodbc` | conexión a SQL Server |
| MongoDB corriendo | pacientes, médicos, especialidades y horarios |
| SQL Server corriendo + ODBC Driver 17 | citas y facturación |

Instalación de las librerías:

```
pip install -r requirements.txt
```

En macOS `pyodbc` además necesita `unixodbc` y el driver de Microsoft:

```
brew install unixodbc
brew tap microsoft/mssql-release
brew install msodbcsql17
```

---

## 3. Preparar las bases de datos

**MongoDB** — crear la estructura y cargar los datos de ejemplo:

```
mongosh < Datos/mongo/script.js
python cargar_datos_mongo.py
```

Cuidado: `script.js` hace `drop()` de las colecciones antes de crearlas, así que
borra lo que haya en la base `clinica`.

**SQL Server** — ejecutar el script de estructura:

```
Datos/sql/script.sql
```

Si una de las dos bases no está levantada, el servidor igual arranca: las
acciones de esa base devuelven un error controlado y las demás siguen
funcionando normal.

---

## 4. Levantar el servidor

```
python ServidorAPI.py
```

Salida esperada:

```
Servidor de la clínica escuchando en localhost:8000
Presione Ctrl+C para detenerlo.
```

Para cambiar dirección o puerto se usan variables de entorno:

| Variable | Valor por defecto |
|---|---|
| `API_HOST` | `localhost` |
| `API_PUERTO` | `8000` |
| `MONGO_URL` | `mongodb://localhost:27017` |
| `MONGO_BD` | `clinica` |
| `SQL_SERVIDOR` | `localhost` |
| `SQL_BASE_DATOS` | `ClinicaSaludBienestar` |

Ejemplo:

```
API_PUERTO=9000 python ServidorAPI.py
```

Si el web va a correr en otra máquina, hay que poner `API_HOST=0.0.0.0` para que
el servidor acepte conexiones de afuera y no solo locales.

El servidor imprime en pantalla cada conexión que atiende, con el nombre del
hilo que la está atendiendo:

```
[Thread-3] Conexión establecida desde ('127.0.0.1', 55210)
[Thread-3] Acción solicitada: listar_medicos
[Thread-3] Conexión cerrada con ('127.0.0.1', 55210)
```

Para detenerlo: `Ctrl+C`.

---

## 5. Cómo se conversa con el servidor

La regla es simple: **una conexión, una petición, una respuesta**.

1. El cliente abre el socket.
2. Envía un objeto JSON en una sola línea, terminado en `\n`, en UTF-8.
3. Lee la respuesta hasta el `\n`.
4. El servidor cierra la conexión.

Para la siguiente petición se abre una conexión nueva.

### Formato de la petición

```json
{"accion": "obtener_medico", "datos": {"codigo": "M001"}}
```

- `accion`: obligatorio, el nombre de la operación.
- `datos`: los parámetros. Si la acción no lleva parámetros se manda `{}`.

### Formato de la respuesta

Siempre tiene los mismos tres campos:

```json
{"ok": true, "mensaje": "Cita reservada correctamente.", "datos": {"id_cita": 5}}
```

| Campo | Significado |
|---|---|
| `ok` | `true` si la operación se hizo, `false` si no |
| `mensaje` | explicación para mostrarle al usuario |
| `datos` | el resultado; `null` cuando hubo error |

**Lo primero que debe revisar el cliente es `ok`.** Si viene en `false`,
`mensaje` ya trae el texto listo para mostrar en pantalla.

El servidor nunca se cae por culpa de una petición mala: los errores viajan
dentro de la respuesta.

---

## 6. Ejemplos de conexión

### Desde la terminal (para probar)

```bash
echo '{"accion":"ping","datos":{}}' | nc -w 2 localhost 8000
```

o con curl usando el protocolo telnet, que manda bytes crudos:

```bash
echo '{"accion":"listar_medicos","datos":{}}' | curl -s --max-time 2 telnet://localhost:8000
```

### Con el cliente incluido en el proyecto

```bash
python ClientePrueba.py ping
python ClientePrueba.py listar_medicos
python ClientePrueba.py obtener_medico '{"codigo":"M001"}'
```

### Desde C# (ProyectoClinicaWeb)

```csharp
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

public class ClienteApiClinica
{
    private readonly string _host;
    private readonly int _puerto;

    public ClienteApiClinica(string host = "localhost", int puerto = 8000)
    {
        _host = host;
        _puerto = puerto;
    }

    public JsonElement Enviar(string accion, object datos)
    {
        var peticion = JsonSerializer.Serialize(new { accion, datos }) + "\n";

        using var cliente = new TcpClient(_host, _puerto);
        using var flujo = cliente.GetStream();

        var bytes = Encoding.UTF8.GetBytes(peticion);
        flujo.Write(bytes, 0, bytes.Length);

        using var lector = new StreamReader(flujo, Encoding.UTF8);
        var respuesta = lector.ReadLine();

        return JsonDocument.Parse(respuesta).RootElement;
    }
}
```

Uso:

```csharp
var api = new ClienteApiClinica();

var respuesta = api.Enviar("buscar_medicos", new { ids_especialidad = new[] { 1 } });

if (respuesta.GetProperty("ok").GetBoolean())
{
    foreach (var medico in respuesta.GetProperty("datos").EnumerateArray())
        Console.WriteLine(medico.GetProperty("nombre_completo").GetString());
}
else
{
    Console.WriteLine("Error: " + respuesta.GetProperty("mensaje").GetString());
}
```

### Desde Python

```python
import json
import socket

def enviar(accion, datos=None):
    peticion = json.dumps({"accion": accion, "datos": datos or {}}) + "\n"

    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as cliente:
        cliente.connect(("localhost", 8000))
        cliente.sendall(peticion.encode("utf-8"))

        partes = []
        while True:
            pedazo = cliente.recv(4096)
            if not pedazo:
                break
            partes.append(pedazo.decode("utf-8"))
            if "\n" in partes[-1]:
                break

    return json.loads("".join(partes))
```

---

## 7. Operaciones más comunes

### Agendar una cita (flujo completo)

```
1. buscar_medicos        -> el usuario escoge un médico
2. horarios_disponibles  -> el usuario escoge un slot (id_horario)
3. obtener_paciente      -> si no existe, registrar_paciente
4. reservar_cita         -> queda agendada y el slot se marca ocupado
```

```json
{"accion": "buscar_medicos", "datos": {"ids_especialidad": [1], "fecha_disponible": "2026-09-20"}}
{"accion": "horarios_disponibles", "datos": {"codigo_medico": "M001", "fecha": "2026-09-20"}}
{"accion": "reservar_cita", "datos": {"identificacion_paciente": "102340567", "codigo_medico": "M001", "id_horario": 13}}
```

Reglas que aplica el servidor solo: el paciente y el médico deben existir, el
slot debe pertenecer a ese médico y estar libre, y la fecha no puede ser pasada
ni tener más de 30 días de anticipación.

### Cancelar y reprogramar

```json
{"accion": "cancelar_cita", "datos": {"id_cita": 5}}
{"accion": "reprogramar_cita", "datos": {"id_cita": 5, "id_horario": 20}}
```

Cancelar libera el slot. Reprogramar solo acepta un slot del mismo médico.

### Facturar

```
1. listar_servicios  -> catálogo de servicios activos
2. generar_factura   -> con las líneas escogidas
3. obtener_factura   -> para mostrar el detalle antes de cobrar
4. registrar_pago    -> la cita pasa a Completada
```

```json
{"accion": "generar_factura", "datos": {"id_cita": 5, "lineas": [{"id_servicio": 1, "cantidad": 2}]}}
{"accion": "registrar_pago", "datos": {"id_cita": 5, "metodo_pago": "Efectivo"}}
```

Una cita solo se puede facturar una vez, y no se puede facturar una cita
cancelada.

### Abrir agenda de un médico

```json
{"accion": "generar_horarios", "datos": {"codigo_medico": "M002", "fecha": "2026-09-20", "hora_inicio": "08:00", "hora_fin": "12:00"}}
```

Genera slots de 30 minutos. No duplica los que ya existan en esa fecha.

---

## 8. Varios clientes al mismo tiempo

Cada conexión se atiende en su propio hilo, así que el web puede hacer varias
consultas simultáneas sin esperar a que termine la anterior.

Las consultas de solo lectura sobre MongoDB corren en paralelo de verdad. Las
que **escriben** datos y todas las de **SQL Server** se ejecutan de una en una,
protegidas por un candado, por dos razones:

- al guardar en MongoDB se reemplaza la colección completa, y dos escrituras al
  mismo tiempo podrían perder datos;
- la conexión de `pyodbc` es una sola y compartida, y no es segura entre hilos.

En la práctica esto significa que si dos usuarios reservan la misma cita al
mismo tiempo, uno la obtiene y el otro recibe `"El slot ya está ocupado."`, que
es justo lo que se espera.

---

## 9. Errores frecuentes

| Qué se ve | Qué pasó | Cómo se arregla |
|---|---|---|
| `Connection refused` en el cliente | el servidor no está corriendo | levantar `python ServidorAPI.py` |
| `Address already in use` al arrancar | el puerto 8000 está ocupado | cerrar el servidor anterior o usar `API_PUERTO` |
| `El mensaje recibido no es un JSON válido.` | se mandó texto que no es JSON, o falta el `\n` | revisar que el mensaje termine en salto de línea |
| `La petición debe incluir el campo 'accion'.` | el JSON venía sin `accion` | corregir el mensaje |
| `La acción 'x' no existe.` | nombre de acción mal escrito | ver la lista en `api-socket.md` |
| `ServerSelectionTimeoutError` | MongoDB no está levantado | iniciar MongoDB |
| `Can't open lib 'ODBC Driver 17 for SQL Server'` | falta el driver de Microsoft | instalar `msodbcsql17` |
| El cliente se queda esperando para siempre | se mandó la petición sin `\n` al final | agregar el salto de línea |

Para diagnosticar, lo primero es siempre:

```bash
echo '{"accion":"ping","datos":{}}' | nc -w 2 localhost 8000
```

Si responde `{"ok": true, "datos": "pong"}` el servidor está bien y el problema
está en la petición o en las bases de datos.

---

## 10. Resumen rápido

```
pip install -r requirements.txt      # una sola vez
mongosh < Datos/mongo/script.js      # una sola vez
python cargar_datos_mongo.py         # una sola vez
python ServidorAPI.py                # cada vez que se va a usar
```

Y desde el cliente: abrir socket, mandar `{"accion": "...", "datos": {...}}\n`,
leer la respuesta, revisar `ok`.
