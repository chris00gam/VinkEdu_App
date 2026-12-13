# VinkEdu

Sistema de escritorio para la **Fundación Educar para la Vida (FUNDVIDA)**, Cochabamba.
Registra a voluntarios, pasantes y practicantes, controla sus horas y predice cuándo cada uno completa su meta.

Proyecto Integrador I – Ingeniería de Sistemas, UNIFRANZ.
Autor: Christopher Matthew Gamboa Rivero.

## Tecnologías
- C# Windows Forms (.NET)
- SQL Server (base de datos `VinkEduDB`)
- Microsoft.Data.SqlClient
- Git y GitHub

## Estructura (3 capas)
| Carpeta | Qué contiene |
|---|---|
| `Entidades` | Clases del negocio: `E_Persona`, `E_RegistroHora`, `Participante` (abstracta) con `Voluntario`, `Pasante` y `Practicante`, la interfaz `IModeloMatematico` y `RegresionLineal`. |
| `Datos` | Acceso a SQL Server con consultas parametrizadas: `Conexion`, `D_Usuario`, `D_Persona`, `D_Tutor`, `D_Inscripcion`, `D_Horas`, `D_Reportes`. |
| `Presentacion` | Formularios: Login, Cambiar clave, Menú, Personas, Tutores, Inscripciones, Horas y Reportes. |

## Funciones
- Inicio de sesión con 3 intentos y cambio de contraseña.
- CRUD de personas, con validación de menores de edad (tutor y autorización) y antecedentes.
- Registro de tutores.
- Inscripciones por tipo, con meta de horas sugerida por polimorfismo (Voluntario 100 h, Pasante 80 h, Practicante 120 h) y baja lógica.
- Registro de horas (entre 0 y 12 por día), barra de progreso y alerta de registros fuera de lo normal (promedio + 1,5 × desviación).
- Predicción con regresión lineal (mínimos cuadrados) de los días que faltan para cumplir la meta.
- Reportes: total y promedio de horas por persona, cantidad por tipo y personas con más horas.

## Cómo ejecutarlo
1. Crear la base de datos en SQL Server ejecutando el script `VinkEduDB.sql` (crea la base, las 6 tablas y los datos de prueba).
2. Revisar la cadena de conexión en `Datos/Conexion.cs` y cambiar `Server=` por el nombre de tu servidor SQL:
   `Server=LAPTOP-EJO6IT7G;Database=VinkEduDB;Trusted_Connection=True;TrustServerCertificate=True;`
3. Abrir `VinkEdu_App.slnx` en Visual Studio y ejecutar con **F5**.
4. Usuario de prueba: `admin`.
