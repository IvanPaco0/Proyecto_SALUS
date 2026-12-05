# Salus · Sistema de gestión de turnos médicos

Aplicación de escritorio para que un centro médico gestione pacientes, médicos y turnos, con control de acceso por perfiles.

Proyecto de la materia **Ingeniería de Software** (Ingeniería en Sistemas Informáticos, UAI).  
Autor: **Iván Marcelino Paco** · [LinkedIn](https://www.linkedin.com/in/ivan-paco-626745298/)

> **Estado:** en desarrollo. Los módulos de *Gestión de consultas* y *Reportes* todavía no están implementados.

---

## Funcionalidades

**Turnos**
- Reserva, reprogramación y cancelación de turnos.
- Filtros por estado (confirmado, reprogramado, finalizado, cancelado), especialidad, médico y paciente.
- Reglas de negocio: un paciente puede tener hasta 3 reservas activas y cada médico tiene un cupo de reservas.

**Maestros**
- Registro de pacientes.
- Alta de médicos con su especialidad y turno de atención.

**Administración y seguridad**
- Login con contraseñas hasheadas con **SHA-256**.
- Bloqueo del usuario después de 3 intentos fallidos.
- Gestión de usuarios y cambio de contraseña.
- Perfiles con permisos compuestos (familias y patentes).
- Interfaz en 3 idiomas: español, inglés y japonés.

## Tecnologías

| Área | Tecnología |
|---|---|
| Lenguaje | C# |
| Plataforma | .NET, Windows Forms |
| Base de datos | SQL Server, acceso con ADO.NET |
| Control de versiones | Git y GitHub |

## Arquitectura

El sistema está organizado en cinco capas:

| Capa | Responsabilidad |
|---|---|
| **View** | Formularios de Windows Forms (presentación) |
| **BLL** | Lógica de negocio y validaciones |
| **DAL** | Acceso a datos con ADO.NET |
| **BE** | Entidades de negocio |
| **Security and Services** | Encriptación, sesión e idiomas |

### Patrones de diseño aplicados
- **Composite:** permisos agrupados en familias y patentes.
- **Observer:** cambio de idioma en todos los formularios abiertos.
- **Singleton:** manejo de la sesión del usuario.

## Cómo ejecutarlo

**Requisitos:** Windows 10 u 11, Visual Studio 2022 y SQL Server (instancia local predeterminada) con SQL Server Management Studio.

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/IvanPaco0/Proyecto_SALUS.git
   ```
2. Crear la base **Salus** en SQL Server (el script `Salus.sql` con la estructura y los datos de prueba está disponible a pedido).
3. Abrir `BETA-Trabajo de Ingenieria de software-VersionBeta.sln` en Visual Studio y ejecutar el proyecto **View**.

La conexión está configurada para la instancia local con autenticación de Windows:
```
Data Source=.;Initial Catalog=Salus;Integrated Security=True
```
