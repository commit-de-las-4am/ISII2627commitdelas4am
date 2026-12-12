# Plan de Pruebas — Proyecto AppForSEII

## 1. Introducción y Alcance
Este documento define la estrategia, entorno, herramientas y criterios de aceptación aplicados para verificar los casos de uso desarrollados en la solución **AppForSEII** (`commit-de-las-4am/ISII2627commitdelas4am`):
- **CU1:** Comprar Accesorios (`AccesoriosController`, `CompraAccesoriosController`, vistas Blazor `CompraAccesorios`).
- **CU2:** Comprar Modelos 3D (`Modelos3DController`, `CompraModelos3DController`, vistas Blazor `CompraModelo3D`).
- **CU3:** Reservar Impresoras 3D (`Impresoras3DController`, `ReservaImpresorasController`, vistas Blazor `ReservaImpresoras`).

---

## 2. Niveles y Estrategia de Pruebas

### 2.1. Pruebas Unitarias (`test/AppForSEII.UT`)
- **Framework:** xUnit sobre .NET 10 con base de datos relacional en memoria **SQLite** (`AppForSEII4SqliteUT`) para aislar cada prueba.
- **Estructura:** Patrón **Arrange / Act / Assert**, etiquetadas con `[Trait("LevelTesting", "Unit Testing")]`.
- **Verificación:** Comprobación explícita de códigos de estado HTTP (`200 OK`, `201 Created`, `400 BadRequest`, `404 NotFound`) y comparación de DTOs mediante `Assert.Equal` apoyado en `Equals` y `GetHashCode`.
- **Cobertura objetivo:** 100 % de las ramas de los métodos `GET` y `POST` de los controladores de la API.

### 2.2. Pruebas Funcionales / de Sistema (`test/AppForSEII.UIT`)
- **Herramientas:** xUnit + **Selenium WebDriver** (Google Chrome) siguiendo el patrón **Page Object** (`_PO.cs`) con localizadores por identificador (`By.Id`).
- **Técnica de diseño:** Partición en clases de equivalencia y análisis de valores límite, cubriendo tanto el **Flujo Básico** como todos los **Flujos Alternativos** definidos en los documentos de casos de prueba de cada caso de uso.

---

## 3. Entorno de Ejecución
- **Runtime:** .NET 10 (`AppForSEII.API` en `https://localhost:7206` / `http://localhost:5180` y `AppForSEII.Web` en `https://localhost:7229`).
- **Base de datos:** SQL Server LocalDB (`(localdb)\mssqllocaldb`, catálogo `AppForSEII_Web-26-27`) inicializada automáticamente mediante migraciones de Entity Framework Core y `SeedData.cs`.
- **Navegador:** Google Chrome actualizado con Selenium Manager.

---

## 4. Criterios de Aceptación
1. El 100 % de las pruebas unitarias (`dotnet test test/AppForSEII.UT/AppForSEII.UT.csproj`) finalizan sin errores.
2. El 100 % de las pruebas funcionales (`dotnet test test/AppForSEII.UIT/AppForSEII.UIT.csproj`) finalizan sin errores contra una base de datos recién inicializada.
3. Todos los cambios están integrados en la rama `development` mediante Pull Requests revisadas y vinculadas a sus respectivas issues.