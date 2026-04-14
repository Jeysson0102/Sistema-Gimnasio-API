# API RESTful - Gestión de Gimnasio 🏋️‍♂️

## 📖 Descripción del Proyecto
Este proyecto es una API RESTful desarrollada en C# y .NET 8 que soluciona el problema de gestión manual de un gimnasio. Permite administrar de forma segura la inscripción de socios, el control de asistencias y la gestión de planes de entrenamiento.

Cuenta con una arquitectura estructurada, conexión a SQL Server mediante Entity Framework Core y un riguroso control de acceso basado en roles (ADMIN, ENTRENADOR, SOCIO) utilizando JSON Web Tokens (JWT).

## 🚀 Tecnologías Utilizadas
* **Framework:** .NET 8 (C#)
* **Base de Datos:** SQL Server (Database First)
* **ORM:** Entity Framework Core
* **Seguridad:** Autenticación y Autorización con JWT
* **Pruebas:** Thunder Client / Postman

## ⚙️ Requisitos Previos
* SDK de .NET 8 instalado.
* SQL Server y SQL Server Management Studio (SSMS).

## 🛠️ Pasos de Instalación y Ejecución
1. **Clonar el repositorio:**
   ```bash
   git clone 

2. **Configurar la Base de Datos:**

    Abre SSMS y ejecuta el script proporcionado (script-bdgym.sql) para crear la base de datos GimnasioDB y sus tablas con datos de prueba.

3. **Configurar la Conexión:**

    Abre el archivo appsettings.json en la API y verifica que la cadena de conexión DefaultConnection apunte a tu servidor local de SQL Server.

4. **Ejecutar la API:**

    Abre la terminal en la carpeta del proyecto y ejecuta:
   ```bash
   dotnet run

## 🔒 Endpoints Principales y Pruebas
| Endpoint | Método | Acceso | Descripción |
|----------|--------|--------|-------------|
| `/api/auth/login` | `POST` | Público | Autentica al usuario y devuelve el Token JWT. |
| `/api/membresias` | `GET` | Solo ADMIN | Retorna la lista de membresías disponibles. |
| `/api/asistencias`| `GET` | Solo ENTRENADOR | Retorna el historial de asistencias de los socios. |

## **Autor:** 
Jeysson Fernando Perez Rafael