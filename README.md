TiendaApi

1. Descripción del sistema:
TiendaApi es una Web API desarrollada para administrar los productos de una tienda. 
El sistema permite consultar todos los productos registrados y consultar un producto 
específico mediante su identificador.

Cada producto contiene los siguientes datos:
- Id
- Nombre
- Precio
- Stock

La aplicación fue desarrollada utilizando una arquitectura en capas, separando las 
responsabilidades de Controller, Service y Repository para facilitar el mantenimiento 
y organización del sistema.

2. Tecnologías utilizadas
- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger and OpenAPI
- Visual Studio 2022
- Git y GitHubm para la version del codigo 

3. Arquitectura en capas

El proyecto utiliza la siguiente estructura:

Controller, Service, IRepository, Repository, Base de datos

Controller

Es responsable de recibir las solicitudes HTTP y devolver las respuestas al cliente.
En este proyecto se utiliza:

"ProductsController"

Endpoints principales:

GET /api/Products
GET /api/Products/{id}

Service:
Contiene la lógica de negocio de la aplicación y se comunica con el Repository
mediante una interfaz y para eso utilizamos:

IProductService
ProductService
IRepository

Define las operaciones que debe proporcionar el Repository sin depender de una
implementación concreta para esto utilizamos: 

IProductRepository
Repository
Es responsable de acceder a los datos mediante Entity Framework Core.
Se utiliza:

ProductRepository
Model
Representa la entidad producto utilizada por el sistema.
La entidad contiene:

Id
Name
Price
Stock
Base de datos en sql server

La persistencia de datos se realiza utilizando SQL Server y Entity Framework Core.

La tabla principal utilizada por el sistema es: dbo.Products

4. Estructura del proyecto

La estructura principal del proyecto es:

TiendaApi/
│
├── Controllers/
│   └── ProductsController.cs
│
├── Models/
│   └── Products.cs
│
├── Services/
│   ├── IProductService.cs
│   └── ProductService.cs
│
├── Repositories/
│   ├── IProductRepository.cs
│   └── ProductRepository.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Migrations/
│
├── Program.cs
├── appsettings.json
└── TiendaApi.csproj

Instrucciones para crear la base de datos y migraciones 
proyecto utiliza SQL Server como sistema gestor de base de datos y Entity Framework
Core para la persistencia.

Paso 1: Configurar la cadena de conexión

En el archivo appsettings.json se debe configurar la conexión a SQL Server.
En caso utilizo SQL Server para desarrolladores, la cadena de conexion hiria de la siguiente manera 
{
  "ConnectionStrings": {

    "DefaultConnection": "Server=localhost;Database=TiendaDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
Acorde a la version de sql server que se utilice asi mismo ira la cadena de conexion. 

Paso 2: Crear la migración

Desde la terminal, ubicada en la carpeta del proyecto, ejecutar:

dotnet ef migrations add InitialCreate
Puede ser en la powerSell yo lo hice en la consola de paquetes nuget 
este comando nos genera la estructura necesaria para crear la db.

Paso 3: Crear o actualizar la base de datos

Ejecutar:

dotnet ef database update

Entity Framework Core utilizará la migración para crear la base de datos y las
tablas correspondientes en SQL Server.

Instrucciones para ejecutar el proyecto
Paso 1: Clonar el repositorio
utilizamos git clone y la URl 

Paso 2 entramos al proeyecto de solucion 
cd TiendaApi
 restaurar las dependencias 
 con el comando dotnet restore 

La API estará disponible en las direcciones indicadas por ASP.NET Core al iniciar
la aplicación.

Swagger puede utilizarse para probar los endpoints de la API.


7. Endpoints disponibles
Obtener todos los productos
GET /api/Products
Devuelve todos los productos registrados en la base de datos.
Obtener un producto por ID
GET /api/Products/{id}
Devuelve el producto correspondiente al identificador proporcionado.

Ejemplo:
GET /api/Products/1

9. Pregunta de reflexion

¿Qué ventaja obtiene el sistema al hacer que el Service dependa de una interfaz IRepository en lugar de depender directamente de una clase concreta de Repository?

La principal ventaja es que se reduce el acoplamiento entre el Service y la implementación concreta del Repository.

Al depender de IRepository, el Service solamente conoce las operaciones que necesita realizar y no necesita conocer cómo se implementan internamente.

Esto permite reemplazar la implementación del Repository sin modificar el Service. Por ejemplo, se podría cambiar un Repository que utiliza Entity Framework Core por otro que utilice una API externa,
otra base de datos o una implementación utilizada para pruebas.

Además, el uso de interfaces facilita la aplicación de Dependency Injection y permite realizar pruebas unitarias utilizando implementaciones simuladas.
