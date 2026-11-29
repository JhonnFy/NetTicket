 
# Sistema de Gestión de Tickets
Menu → MenuContext→ CategoriaMenu → CategoriaService → CategoriaRepository → MySQL

Sistema completo de gestión de tickets de soporte IT, desarrollado con **Arquitectura Por Capas** integrado con una base de datos 
**MySQL** y una aplicación de consola desarrollada en **.NET (C#)** que consume los datos.
 
El sistema permite gestionar el ciclo completo de un ticket: registro de usuarios,
creación de solicitudes, clasificación por categoría y estado, y seguimiento mediante
comentarios. 
     
---

## Funcionalidades

### Gestión de tickets
- Registro y gestión de usuarios (nombre, email, área)
- Creación de tickets con título, descripción, categoría y estado
- Clasificación por categorías (Red, Hardware, Software)
- Seguimiento de estados (Abierto, En Proceso, Cerrado)
- Historial de comentarios por ticket

### Consultas y reportes
- Tickets por estado
- Tickets por usuario
- Usuarios sin tickets asignados
- Tickets filtrados por estado
- Tickets más recientes
- Detalle completo de tickets (usuario + categoría + estado)

### Desde la aplicación .NET (cliente de consola)
- Listar todos los tickets con su usuario, categoría y estado
- Crear nuevos tickets desde la aplicación
- Cambiar el estado de un ticket
- Agregar comentarios a un ticket
- Ver el detalle de un ticket con todos sus comentarios

---

## Arquitectura

El proyecto está separado en dos capas independientes:

### 1. Base de datos (MySQL)
- 5 tablas relacionadas con claves foráneas
- Modelo relacional con integridad referencial
- Scripts versionados para crear y poblar la base
- Dump completo para restaurar en cualquier máquina

### 2. Aplicación .NET (C#)
Aplicación de consola que se conecta a MySQL mediante `MySqlConnector` y expone
las operaciones de gestión de tickets a través de un menú interactivo.

Estructura del proyecto:

```
SistemaTickets/
├── Program.cs                  → Menú principal y flujo de la aplicación
├── Models/                     → Clases que representan las tablas (POCO)
│   ├── Ticket.cs
│   ├── Usuario.cs
│   ├── Categoria.cs
│   ├── Estado.cs
│   └── Comentario.cs
├── Data/
│   ├── Conexion.cs             → Cadena de conexión a MySQL
│   └── TicketRepository.cs     → Métodos CRUD contra la base de datos
└── SistemaTickets.csproj
```

Separación de responsabilidades:
- **Models** → estructura de los datos
- **Data** → acceso a la base de datos (consultas SQL parametrizadas)
- **Program** → interacción con el usuario (menú de consola)

---

## Tecnologías

| Capa | Tecnología |
|---|---|
| Base de datos | MySQL 8.0 |
| Backend | C# / .NET 9 |
| Conector | MySqlConnector (NuGet) |
| Administración de BD | MySQL Workbench |
| Control de versiones | Git / GitHub |

---

## Modelo de datos

### Tablas

| Tabla | Descripción |
|---|---|
| `Usuarios` | Personas que crean tickets y comentarios |
| `Categorias` | Tipo de ticket (Red, Hardware, Software) |
| `Estados` | Estado actual del ticket (Abierto, En Proceso, Cerrado) |
| `Tickets` | Solicitudes de soporte |
| `Comentarios` | Seguimiento y respuestas de cada ticket |

### Relaciones

- Un **usuario** puede crear muchos **tickets** (1:N)
- Un **ticket** pertenece a una **categoría** (N:1)
- Un **ticket** tiene un **estado** (N:1)
- Un **ticket** puede tener muchos **comentarios** (1:N)
- Un **comentario** pertenece a un **usuario** (N:1)

---

## Estructura del repositorio

```
SistemaTickets/
├── README.md
├── db/
│   ├── 01_create_database.sql
│   ├── 02_create_tables.sql
│   ├── 03_insert_data.sql
│   ├── 04_consultas.sql
│   ├── TicketsDb_dump.sql
│   └── diagrama.png
└── src/
    └── SistemaTickets/
        ├── Program.cs
        ├── Models/
        ├── Data/
        └── SistemaTickets.csproj
```
---

## Reglas de arquitectura por capas

| Regla | Cómo se garantiza |
|---|---|
| `Program` solo llama a `Services` | Disciplina: nunca `new TicketRepository()` en `Program` |
| `Services` llama a `Data` | El servicio tiene el repositorio inyectado o lo instancia |
| Nadie más toca `Data` | Si otra capa lo toca, se rompe el flujo |

---


## Repositorios (Data Layer) — CRUD completo

Cada repositorio implementa el patrón CRUD completo usando Stored Procedures en MySQL, con tests automáticos.

### Métodos implementados por repositorio

| Método | Operación | Retorna | SP usado |
|---|---|---|---|
| `ObtenerTodos()` | SELECT todos | `List<T>` | `{Entidad}Repository` |
| `ObtenerPorId(int id)` | SELECT por id | `T?` (o `null`) | `{Entidad}RepositoryId` |
| `Create(...)` | INSERT | `T?` (con id) | `{Entidad}Repository_Create` |
| `Update(int id, ...)` | UPDATE | `bool` | `{Entidad}Repository_Update` |
| `Delete(int id)` | DELETE | `bool` | `{Entidad}Repository_Delete` |

### Repositorios implementados

- ✅ `CategoriaRepository`
- ✅ `EstadoRepository`
- ✅ `UsuarioRepository`
- ✅ `ComentarioRepository`
- ✅ `TicketRepository`

### Patrón de conexión

Todos los repositorios reciben `Conexion` por constructor (inyección de dependencias manual):

```csharp
private readonly Conexion _conexion;

public XRepository(Conexion conexion)
{
    _conexion = conexion;
}

// Dentro de cada método:
using var cn = _conexion.ObtenerConexion();
cn.Open();
```

### Tests

Cada repositorio tiene tests con MSTest que prueban contra la DB real:

- `TestObtenerTodos` — verifica que trae datos
- `TestObtenerPorId` — verifica que trae uno o null
- `TestCreate` — verifica INSERT + id generado
- `TestUpdate` — verifica UPDATE + lectura posterior
- `TestDelete` — verifica DELETE + ausencia posterior

---

## Lecciones aprendidas durante el desarrollo

### Stored Procedures en Workbench

- **`DELIMITER $$` falla en el editor de Workbench** (error 1064). Solución: usar la interfaz gráfica (Stored Procedures → Create) o ejecutar el script con `mysql.exe` desde CMD.
- **El `DELIMITER` final debe ser `DELIMITER ;`**, no `$$`.

### Parámetros del SP

- **Nunca nombrar un parámetro igual que una columna.** En MySQL (Windows, case-insensitive), `WHERE id = Id` compara la columna consigo misma → actualiza/borra TODAS las filas.
- **Usar prefijo `p_`:** `p_Id`, `p_Nombre`, `p_Texto`.

### INSERT + id generado

- **`cmd.LastInsertedId` no funciona con SPs** (bug conocido de `MySqlConnector`).
- **Solución:** el SP hace `INSERT` + `SELECT LAST_INSERT_ID() AS id_insertado`, y en C# se usa `ExecuteScalar()`.

### Ejecución según operación

| Operación | Método | Devuelve |
|---|---|---|
| SELECT (varias filas) | `ExecuteReader()` | `MySqlDataReader` |
| SELECT (un valor) | `ExecuteScalar()` | `object` (primer valor) |
| INSERT / UPDATE / DELETE | `ExecuteNonQuery()` | `int` (filas afectadas) |

### DELETE y FKs

- `DELETE FROM tabla WHERE id = X` borra la FILA completa**, no columnas.
- Falla si otra tabla referencia esa fila por FK.**
- `comentarios` es la única tabla "hoja"** (nadie la referencia) → su DELETE siempre funciona.
- Los ids borrados no se reutilizan** (`AUTO_INCREMENT` sigue avanzando).

### Tests

- **No usar `try/catch` en tests** → si el `Assert` falla, el `catch` lo oculta y el test "pasa" falsamente.
- **`Console.WriteLine` en MSTest** aparece en "Standard Output" del resultado.
- **`Assert.AreEqual(esperado, real)`** compara; no imprime.

## ticketsdb
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/c4466d77-c6ef-4577-917c-bb8933396440" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/d2cb5a68-c6b2-4e78-8a51-3a9477c665a9" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/840748c1-9468-4949-9bad-6709fdc58724" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/b6749c20-44d9-42ce-9cfb-8733ddc7ab4b" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/503e87e6-a6ff-4a1e-b962-97e0f4993251" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/778c9faa-1c56-41ba-bafe-08a7854506f7" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/e6972cf2-65a1-486f-bdaa-dcd6f6b1e642" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/a1f318be-5555-4761-aef9-18a5263b335c" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/b8629cfc-647a-4757-957e-9cec576a2624" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/62e2da05-8420-4ca1-9bd8-07de8feccc30" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/2043a859-d58e-4172-8a4f-9b85c4278016" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/9dc2050c-cbf5-47f4-b192-a04ad904a4a9" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/921156de-13a2-4a9a-ae1e-03b2167f0a6e" />




## Dockerfile
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/58abea6a-89b2-4f13-a5bd-a5c1bfb9f262" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/40546495-1e5b-49f2-8ee7-ad7b344f4567" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/c02f5a7c-bf76-43c9-95c0-dabfe6e149b5" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/099e9730-9d52-4ea9-9bfc-ab8e0a29aebb" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/c57b9f9d-7534-45eb-970c-3ccd27230b7b" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/d571d48f-4b2d-4a7d-bd34-5a3c28d77a7c" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/fdfeab3c-7b63-4a00-9a30-a994702a7196" />

## Aislamiento Puertos 3307 QA / 3306 Prod
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/e13d3af2-21d1-49c7-bedf-1dcae83079c7" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/dcae4e49-3039-45ac-a29c-41fa281b6b81" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/d978c655-057c-4abc-8e29-76d8c04297e9" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/1e9602d3-de26-418d-8982-37afb83b828e" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/d1c9b7c7-c640-44cf-9a28-e45074845945" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/ff687c37-4389-4324-adbc-8d727e513075" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/6b3c277a-4e59-4b11-adfd-1b0ae074cd70" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/d0cab579-59c6-4f19-ab52-407c30a4005f" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/b452735b-36b4-46bb-a0e7-9e6b13b58aef" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/adaa08a1-77df-4349-8ed0-2d7040f31b0f" />

## API
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/40510f7c-6c2e-476e-87ad-714433433e1f" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/aaf9e929-fc66-4b56-8e06-b532a90f6635" />

## Objetivo

Leer archivos JSON locales, deserializarlos a DTOs de Input e insertar los registros en la base de datos.

## Pasos

1. ✅ Crear los DTOs de Input (CategoriaInput, EstadosInput, UsuariosInput, TicketsInput, ComentariosInput).
2. ✅ Crear el método que lee y deserializa el JSON de categorías (DeserializarCategorias).
3. ✅ Crear los deserializadores para las otras 4 entidades (Estados, Usuarios, Tickets, Comentarios).
4. ✅ Crear la tabla RutasJson en la DB con las rutas de los 5 JSON.
5. ✅ Crear el SP ConsultarRutasJson que devuelve la ruta de una entidad.
6. ✅ Crear RutaJsonRepository con el método ConsultarRutasJson(string entidad).
7. ⬜ Registrar RutaJsonRepository en DependencyInjection.
8. ✅ Modificar los 5 deserializadores para que obtengan la ruta desde RutaJsonRepository.
9. ✅ Crear la capa `Services/JsRules`.
10. ⬜ Crear las clases de servicio JSON, una por entidad (CategoriaJsonService, EstadoJsonService, UsuarioJsonService, TicketJsonService, ComentarioJsonService).
11. ⬜ Implementar en cada servicio el método que recibe la lista deserializada y llama a su repositorio de inserción.
12. ⬜ Crear la capa `JsonRepositoriesCRUD` con un repositorio por entidad para insertar en MySQL.
13. ⬜ Registrar los servicios y repositorios JSON en DependencyInjection.
14. ⬜ Recorrer la lista de cada entidad deserializada.
15. ⬜ Insertar cada registro en la DB usando los servicios JSON nuevos.
16. ⬜ Manejar errores por inserción (try/catch, decidir si parar o continuar).
17. ⬜ Confirmar cuántos registros se insertaron o mostrar error.
18. ⬜ Configurar `<CopyToOutputDirectory>` en el `.csproj` para que los JSON se copien al directorio de salida.


## ETL
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/7ba94c7a-fb13-4c44-af71-de885ea28fbf" />
<img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/c74754fe-b194-4d0c-8c06-9d4d54c30d39" />



