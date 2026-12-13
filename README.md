# Sistema de Gestión de Cursos — Grupo 04

Aplicación de escritorio desarrollada en **C# (.NET / Windows Forms)** para la gestión de cursos, profesores, alumnos, capítulos y materiales didácticos en una empresa de formación.

Proyecto desarrollado para la asignatura **Tecnología Orientada a Objetos**.

---

## Arquitectura del Proyecto

La solución sigue una **arquitectura multicapa (3 capas)** desacoplada mediante interfaces para garantizar extensibilidad, reutilización y separación de responsabilidades:

- **`Principal`**: Punto de entrada de la aplicación (`Program.cs`) y precarga de datos iniciales (`DatosPrueba.cs`). Inicializa la capa de persistencia, la lógica de negocio y gestiona el ciclo de autenticación y cambio de usuario.
- **`Presentacion_windows`**: Interfaz gráfica de usuario en Windows Forms. Implementa herencia de formularios (`FPrincipal` -> `FGestor` y `FProfesor`) y diálogos reutilizables.
- **`ILN`**: Contratos e interfaces de la capa de lógica de negocio diferenciados por rol (`ILNE`, `ILNG`, `ILNP`).
- **`LN` (`LN_A`, `LN_C`, `LN_P`)**: Implementación de las reglas de negocio, validaciones de permisos por rol y coordinación de operaciones sobre alumnos, cursos y profesores.
- **`MD`**: Modelo de dominio (`Empleado`, `Gestor`, `Profesor`, `Alumno`, `Curso`, `Capitulo`, `Material`, `FormatoArchivo`).
- **`Persistencia`**: Almacenamiento de datos en memoria junto con sus interfaces de acceso.

---

## Roles y Funcionalidades Principales

El acceso a la aplicación requiere autenticación (`FLogin`), redirigiendo automáticamente al entorno correspondiente al rol del empleado:

### Operaciones Comunes (`FPrincipal`)
- Matriculación de alumnos en cursos.
- Consulta de ficha de alumno y de los cursos en los que está matriculado.
- Listado general de cursos y listado de cursos habilitados.
- Consulta de detalle, estado (habilitado/deshabilitado) y materiales disponibles de un curso.
- Cambio de usuario sin cerrar la aplicación.

### Rol Gestor (`FGestor`)
- **Alumnos**: Alta, modificación, baja, búsqueda por DNI mediante desplegable, listado ordenado interactivo, recorrido uno a uno (`BindingNavigator`) y desmatriculación.
- **Profesores**: Alta, modificación, baja, consulta por login o desplegable, listado ordenado interactivo, recorrido uno a uno y gestión de asignaciones docentes (`FAsignarProfesorCurso`).
- **Cursos**: Alta (con asignación inicial de docentes), baja, habilitación/deshabilitación, cálculo de rentabilidad económica, filtrado mediante delegados/predicados (`FFiltrarCursos`) y vistas maestro-detalle con capítulos o alumnos matriculados (`FMaestroDetalleCursos`).

### Rol Profesor (`FProfesor`)
- **Consulta personal y alumnado**: Consulta de ficha personal, búsqueda por DNI y listado de alumnos matriculados en sus cursos.
- **Cursos propios**: Vistas maestro-detalle de sus cursos con capítulos y alumnos, y filtrado dinámico por criterios.
- **Capítulos y Materiales**: Creación, modificación, eliminación y consulta de capítulos numerados; adición, edición, borrado y cambio de disponibilidad de materiales en formatos permitidos (`mp3`, `mp4`, `jpg`, `pdf`).

---

## Credenciales de Prueba

Usuarios precargados en `Principal\DatosPrueba.cs` para acceder a la aplicación:

| Rol | Login | Contraseña | Acceso |
| :--- | :--- | :--- | :--- |
| **Gestor** | `admin` | `admin` | Gestión completa de alumnos, profesores y cursos |
| **Gestor** | `diego` | `1234` | Gestión completa de alumnos, profesores y cursos |
| **Profesor** | `luis` | `1234` | Gestión de capítulos, materiales y consulta de cursos asignados |
| **Profesor** | `eva` | `1234` | Gestión de capítulos, materiales y consulta de cursos asignados |
| **Profesor** | `carlos` | `1234` | Gestión de capítulos, materiales y consulta de cursos asignados |

---

## Instrucciones de Ejecución

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/ainhoainchusta-hub/Grupo04Cursos.git
   ```
2. Abrir la solución `Grupo04Cursos/Grupo04Cursos.sln` con Visual Studio.
3. Verificar que `Principal` figura como proyecto de inicio (en negrita en el *Explorador de soluciones*).
4. Pulsar **F5** (o *Iniciar*) para compilar y ejecutar la aplicación.
