"""Conexión a SQL Server """

import os
import pyodbc

# Datos de conexión 
SQL_SERVIDOR = os.environ.get("SQL_SERVIDOR", "localhost")
SQL_BASE_DATOS = os.environ.get("SQL_BASE_DATOS", "ClinicaSaludBienestar")
SQL_USUARIO = os.environ.get("SQL_USUARIO", "sa")
SQL_CONTRASENA = os.environ.get("SQL_CONTRASENA", "")
SQL_DRIVER = os.environ.get("SQL_DRIVER", "{ODBC Driver 17 for SQL Server}")

# Se guarda la conexión una sola vez para no abrir una por consulta
_conexion = None


def obtener_conexion():
    """Retorna la conexión a SQL Server, abriéndola la primera vez"""
    global _conexion
    if _conexion is None:
        cadena = (
            f"DRIVER={SQL_DRIVER};"
            f"SERVER={SQL_SERVIDOR};"
            f"DATABASE={SQL_BASE_DATOS};"
            f"UID={SQL_USUARIO};"
            f"PWD={SQL_CONTRASENA};"
            f"TrustServerCertificate=yes;"
        )
        _conexion = pyodbc.connect(cadena)
    return _conexion


def ejecutar_consulta(sql: str, parametros: tuple = ()) -> list:
    """Ejecuta un SELECT y retorna una lista de diccionarios (columna -> valor)"""
    conexion = obtener_conexion()
    cursor = conexion.cursor()
    cursor.execute(sql, parametros)
    columnas = [col[0] for col in cursor.description]
    filas = cursor.fetchall()
    return [dict(zip(columnas, fila)) for fila in filas]


def ejecutar_accion(sql: str, parametros: tuple = ()) -> int:
    """Ejecuta un INSERT, UPDATE o DELETE y retorna el número de filas afectadas.
    Hace commit de inmediato."""
    conexion = obtener_conexion()
    cursor = conexion.cursor()
    cursor.execute(sql, parametros)
    conexion.commit()
    return cursor.rowcount


def ejecutar_insert_y_obtener_id(sql: str, parametros: tuple = ()) -> int:
    """Ejecuta un INSERT y retorna el idCita/idFactura/etc. generado (IDENTITY).
    El sql no debe incluir el SELECT del id; se agrega automáticamente."""
    conexion = obtener_conexion()
    cursor = conexion.cursor()
    cursor.execute(sql + "; SELECT SCOPE_IDENTITY();", parametros)
    nuevo_id = cursor.fetchval()
    conexion.commit()
    return int(nuevo_id)


def cerrar_conexion() -> None:
    """Cierra la conexión con SQL Server"""
    global _conexion
    if _conexion is not None:
        _conexion.close()
        _conexion = None