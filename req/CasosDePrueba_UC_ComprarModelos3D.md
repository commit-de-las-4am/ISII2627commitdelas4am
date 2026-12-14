*Ingeniería del Software II (Sprint 3) \| Equipo: commit-de-las-4am \| Autor: Alejandro (Alex27040)*

# 1. Identificación

| **Campo**                       | **Valor**                                                                       |
|---------------------------------|---------------------------------------------------------------------------------|
| **Proyecto / Repositorio**      | AppForSEII (commit-de-las-4am/ISII2627commitdelas4am)                           |
| **Caso de Uso**                 | UC-Comprar Modelos 3D (Épica \#82)                                              |
| **Historias de Usuario**        | \#83 (Select), \#84 (Create), \#85 (Details)                                    |
| **Rama de Pruebas Funcionales** | issue82                                                                         |
| **Suite Automatizada**          | test/AppForSEII.UIT/UCCompraModelos3D/UCCompraModelos3D_UIT.cs                  |
| **Page Objects (By.Id)**        | SelectModelos3DForPurchase_PO, CreateCompraModelo3D_PO, DetailCompraModelo3D_PO |

# 2. Precondiciones Generales

- **Entorno activo:** AppForSEII.API y AppForSEII.Web ejecutándose contra LocalDB.

- **Autenticación:** Usuario autenticado en /Account/Login con elena@uclm.es / Password1234%.

- **Cliente registrado en BD:** cliente.modelos@uclm.es en la tabla Clientes (cargado en SeedData.cs).

- **Catálogo inicial de Modelos 3D:** Robot articulado (Personajes, OBJ, 15,00 €, licencia vigente), Dragon de fuego (Personajes, STL, 25,50 €, licencia vigente), Jarron moderno (Decoracion, TresMF, 8,00 €, licencia vigente), Lampara (Decoracion, STL, 12,00 €, licencia temporal que caduca en 10 días) y Modelo antiguo (Decoracion, STL, 5,00 €, licencia caducada).

# 3. Clases de Equivalencia

| **Entrada / Aspecto**     | **Clases Válidas**                                             | **Clases No Válidas**                                                   |
|---------------------------|----------------------------------------------------------------|-------------------------------------------------------------------------|
| **Filtro Nombre**         | Vacío, coincidencia parcial ('Robot', 'Dragon')                | Inexistente o modelo con licencia caducada ('Modelo antiguo')           |
| **Filtro Categoría**      | Vacío, 'Personajes', 'Decoracion'                              | Categoría sin resultados                                                |
| **Carrito**               | \>= 1 modelo 3D seleccionado                                   | 0 modelos (botón comprar deshabilitado)                                 |
| **Cantidad de licencias** | Entero \>= 1 (ej. 1, 2)                                        | \< 1                                                                    |
| **Datos del cliente**     | Nombre (!= 'Cliente'), Apellidos, Correo registrado, Dirección | Algún campo vacío, correo no registrado o Nombre = 'Cliente'            |
| **Método de pago**        | Tarjeta de Crédito, PayPal                                     | Bizum / NoDefinido                                                      |
| **Licencia**              | Vigente (\> 1 mes)                                             | Próxima a caducar (\< 1 mes -\> AvisoLicencia) / Caducada (no se lista) |

# 4. Especificación de Casos de Prueba

| **ID**      | **Flujo**                               | **Precondición**               | **Entradas / Pasos**                                                                                                          | **Resultado Esperado**                                                                             | **Método Selenium**                                            |
|-------------|-----------------------------------------|--------------------------------|-------------------------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------|----------------------------------------------------------------|
| **UC2_CP1** | Flujo Básico (Tarjeta y PayPal)         | Usuario autenticado en Select  | Añadir 'Robot articulado', pasar a Create, cambiar cantidad a 2, rellenar datos con cliente.modelos@uclm.es, confirmar modal. | Total 30,00 € y redirección a Details mostrando datos del cliente y fila de Robot articulado.      | UC2_CP1_FlujoBasico_CompraCorrecta                             |
| **UC2_CP2** | FA 1 — Filtros con resultados           | Usuario en Select              | Filtrar por 'Robot', por categoría 'Decoracion', y por 'Dragon' + 'Personajes'.                                               | La tabla TableOfModelos muestra únicamente los modelos vigentes que cumplen cada filtro.           | UC2_CP2_FlujoAlternativo_FiltrarModelosConResultados           |
| **UC2_CP3** | FA 2 — Sin resultados / caducado        | Usuario en Select              | Buscar 'Modelo antiguo' (solo tiene licencia caducada).                                                                       | Se muestra NoModelosMessage: 'No existen modelos 3D disponibles con los criterios seleccionados.'. | UC2_CP3_FlujoAlternativo_FiltrarModelosSinResultadosYCaducados |
| **UC2_CP4** | FA 3 — Carrito vacío y quitar           | Usuario en Select              | Comprobar carrito vacío, añadir 'Robot articulado' y quitarlo.                                                                | Botón deshabilitado cuando vacío, habilitado con 15,00 € al añadir, y vuelve a vacío al quitar.    | UC2_CP4_FlujoAlternativo_CarritoVacioYQuitarModelo             |
| **UC2_CP5** | FA 4 — Modificar selección              | Usuario en Select              | Añadir 2 modelos, pasar a Create, pulsar 'Modificar modelos', quitar el segundo y volver a Create.                            | Solo aparece el modelo restante en TableOfCompraModelos.                                           | UC2_CP5_FlujoAlternativo_ModificarModelosSeleccionados         |
| **UC2_CP6** | FA 5 — Campos obligatorios vacíos       | Usuario en Create con 1 modelo | Dejar vacío Nombre, Apellidos, Correo o Dirección en cada caso y pulsar Confirmar.                                            | Se muestra error de validación y no se abre el modal de confirmación.                              | UC2_CP6_FlujoAlternativo_CamposObligatoriosVacios              |
| **UC2_CP7** | FA 6 — Aviso licencia próxima a caducar | Usuario en Select              | Añadir 'Lampara' (caduca en 10 días) y pasar a Create.                                                                        | Se muestra el aviso visible avisoLicencia_4 alertando de la caducidad próxima.                     | UC2_CP7_FlujoAlternativo_AvisoLicenciaProximaACaducar          |
| **UC2_CP8** | FA 7 — Nombre 'Cliente' no válido       | Usuario en Create con 1 modelo | Introducir Nombre = 'Cliente', confirmar modal.                                                                               | La API devuelve 400 y se muestra '¡Error! Cliente no es un nombre válido' en ErrorsShown.          | UC2_CP8_FlujoAlternativo_NombreClienteInvalido                 |
