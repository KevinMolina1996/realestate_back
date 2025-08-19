# Real Estate API (API de Bienes Raíces)

## Descripción General

Este proyecto es una API de Bienes Raíces desarrollada con .NET 9, siguiendo los principios de la Arquitectura Limpia (Clean Architecture). Proporciona un backend robusto y escalable para la gestión de propiedades inmobiliarias, propietarios e información relacionada. La solución está estructurada para separar responsabilidades (Separation of Concerns), lo que la hace mantenible, fácil de probar y de evolucionar.

## Características

-   **Gestión de Propiedades:** Crear, actualizar y consultar información de propiedades.
-   **Gestión de Propietarios:** Crear y consultar detalles de los propietarios.
-   **Búsqueda Avanzada:** Filtrar propiedades por nombre, dirección y rango de precios.
-   **Subida de Imágenes:** (Implícito) Soporte para imágenes de propiedades.
-   **Manejo de Errores:** Middleware centralizado para respuestas de error consistentes.
-   **Validación:** Uso de FluentValidation para la validación de datos de entrada.

## Arquitectura del Proyecto

El proyecto implementa la Arquitectura Limpia, que se organiza en las siguientes capas:

### 1. Domain (Dominio)

Es el núcleo de la aplicación. Contiene toda la lógica de negocio, las entidades y las interfaces que son independientes de cualquier framework o tecnología externa.

-   **Entidades:** `Property`, `Owner`, `PropertyImage`, `PropertyTrace`
-   **Interfaces:** `IPropertyRepository`, `IOwnerRepository`, etc.
-   **Excepciones:** Excepciones personalizadas específicas del dominio.

### 2. Application (Aplicación)

Esta capa contiene la lógica de la aplicación. Orquesta el flujo de datos entre el Dominio y la capa de presentación (API). Es responsable de los casos de uso y las reglas de negocio específicas de la aplicación.

-   **Servicios:** `PropertyService`, `OwnerService`
-   **DTOs (Data Transfer Objects):** `PropertyDto`, `OwnerDto`, etc.
-   **Interfaces:** `IPropertyService`, `IOwnerService`
-   **Validación:** `PropertyDtoValidator` usando FluentValidation.
-   **Mapeos:** Perfiles de AutoMapper para el mapeo de objeto a objeto.

### 3. Infrastructure (Infraestructura)

Esta capa contiene la implementación de las interfaces definidas en las capas de Dominio y Aplicación. Maneja todas las preocupaciones externas como bases de datos, sistemas de archivos y otros servicios externos.

-   **Persistencia:** `MongoContext` para la integración con MongoDB.
-   **Repositorios:** `PropertyRepository`, `OwnerRepository` (implementaciones de las interfaces del dominio).
-   **Inyección de Dependencias:** Configuración para servicios y repositorios.

### 4. API (Presentación)

Este es el punto de entrada a la aplicación. Es una Web API de ASP.NET Core que expone la funcionalidad de la aplicación a través de un conjunto de endpoints RESTful.

-   **Controladores:** `PropertiesController`, `OwnerController`
-   **Middleware:** `ErrorHandlingMiddleware`
-   **Configuración:** `appsettings.json`, configuración del contenedor de inyección de dependencias.

## Tecnologías Utilizadas

-   **.NET 9**
-   **ASP.NET Core 9**
-   **MongoDB** (como base de datos)
-   **AutoMapper**
-   **FluentValidation**
-   **Swagger (OpenAPI)** para la documentación de la API
-   **NUnit** (para pruebas)
-   **Moq** (para simular dependencias en las pruebas)
-   **AutoFixture** (para generar datos de prueba)

## Cómo Empezar

### Prerrequisitos

-   [SDK de .NET 9](https://dotnet.microsoft.com/download/dotnet/9.0)
-   [MongoDB](https://www.mongodb.com/try/download/community) instalado y en ejecución.

### Instalación y Configuración

1.  **Clona el repositorio:**
    ```bash
    git clone <url-del-repositorio>
    cd RealEstate
    ```

2.  **Configura la conexión a la base de datos:**
    Abre `src/RealEstate.Api/appsettings.Development.json` y actualiza `MongoDbSettings` con tu cadena de conexión de MongoDB.

    ```json
    {
      "MongoDbSettings": {
        "ConnectionString": "mongodb://localhost:27017",
        "DatabaseName": "RealEstateDb"
      }
    }
    ```

3.  **Restaura las dependencias:**
    ```bash
    dotnet restore
    ```

### Ejecutar la Aplicación

1.  **Construye la solución:**
    ```bash
    dotnet build
    ```

2.  **Ejecuta el proyecto de la API:**
    ```bash
    dotnet run --project src/RealEstate.Api
    ```

La API se ejecutará en `https://localhost:5001` (o un puerto similar). Puedes acceder a la interfaz de usuario de Swagger para la documentación interactiva de la API en `https://localhost:5001/swagger`.

### Ejecutar las Pruebas

Para ejecutar las pruebas unitarias y de integración, navega al directorio raíz de la solución y ejecuta:

```bash
dotnet test
```

## Endpoints de la API

### Owner (Propietario)

-   `GET /api/Owner/{id}`: Obtiene un propietario por su ID.
-   `POST /api/Owner`: Crea un nuevo propietario.

    **Cuerpo de la Petición:**
    ```json
    {
      "name": "string",
      "address": "string",
      "photo": "string",
      "birthday": "2024-08-19T00:00:00Z"
    }
    ```

### Properties (Propiedades)

-   `GET /api/Properties`: Obtiene una lista de propiedades con filtros opcionales.
    -   **Parámetros de Consulta:** `name`, `address`, `minPrice`, `maxPrice`
-   `GET /api/Properties/{id}`: Obtiene una única propiedad por su ID.
-   `POST /api/Properties`: Crea una nueva propiedad.

    **Cuerpo de la Petición:**
    ```json
    {
      "name": "string",
      "address": "string",
      "price": 0,
      "codeInternal": "string",
      "year": 0,
      "ownerId": "string",
      "images": [
        {
          "file": "string"
        }
      ]
    }
    ```
-   `PUT /api/Properties/{id}`: Actualiza una propiedad existente.

    **Cuerpo de la Petición:**
    ```json
    {
      "name": "string",
      "address": "string",
      "price": 0
    }
    ```

## Estructura del Proyecto

```
/
├── src/
│   ├── RealEstate.Api/           # Capa de Presentación (API de ASP.NET Core)
│   ├── RealEstate.Application/   # Capa de Aplicación
│   ├── RealEstate.Domain/        # Capa de Dominio
│   └── RealEstate.Infrastructure/  # Capa de Infraestructura
└── test/
    └── RealEstate.Test/          # Proyectos de prueba
```

## Contribuciones

Creado por: Kevin Molina
¡Las contribuciones son bienvenidas! No dudes en enviar una pull request.

1.  Haz un fork del repositorio.
2.  Crea tu rama de funcionalidad (`git checkout -b feature/AmazingFeature`).
3.  Confirma tus cambios (`git commit -m 'Add some AmazingFeature'`).
4.  Empuja a la rama (`git push origin feature/AmazingFeature`).
5.  Abre una pull request.

## Licencia

Este proyecto está bajo la Licencia MIT. Consulta el archivo `LICENSE` para más detalles.
