# Documento de Casos de Prueba — UC Reservar Impresoras 3D

## 1. Identificación
- **Proyecto:** AppForSEII (`commit-de-las-4am/ISII2627commitdelas4am`)
- **Caso de Uso:** UC-Reservar Impresoras 3D (Épica `#70`)
- **Historias de Usuario cubiertas:**
  - `#92` — Como cliente quiero seleccionar impresoras 3D para reservarlas (`SelectImpresorasForReserva.razor`)
  - `#95` — Como cliente quiero encargar la reserva de impresoras 3D para ser propietario (`CreateReservaImpresora.razor`)
  - `#98` — Como cliente quiero ver los detalles de las reservas de Impresora3D (`DetailReservaImpresora.razor`)
- **Tarea asociada:** `#157` — Desarrollo de las Pruebas Funcionales "Reservar Impresoras 3D" (rama `issue70`)
- **Suite automatizada:** `test/AppForSEII.UIT/UCReservaImpresoras/UCReservaImpresoras_UIT.cs`
- **Page Objects (todos con locators `By.Id`):**
  - `SelectImpresorasForReserva_PO.cs`
  - `CreateReservaImpresora_PO.cs`
  - `DetailReservaImpresora_PO.cs`

---

## 2. Precondiciones Generales
1. La API (`AppForSEII.API`) y la aplicación Web Blazor (`AppForSEII.Web`) están en ejecución sobre LocalDB.
2. El usuario `elena@uclm.es` (`Password1234%`) está registrado y se autentica en `/Account/Login`.
3. La base de datos contiene las 3 impresoras iniciales cargadas por `SeedData.cs`:
   - **Impresora 1:** `Creality Ender 3`, modelo `V2`, tipo `Filamento`, descripción `Impresora FDM para filamento PLA/PETG`, `0,20 €/kWh`, `10,00 €` reserva.
   - **Impresora 2:** `Anycubic Photon Mono`, modelo `4K`, tipo `Resina`, descripción `Impresora MSLA de alta resolución en resina`, `0,50 €/kWh`, `15,00 €` reserva.
   - **Impresora 3:** `Formlabs Form 3`, modelo `Plus`, tipo `Polimero`, descripción `Impresora industrial de polímero avanzado`, `0,25 €/kWh`, `30,00 €` reserva.

---

## 3. Clases de Equivalencia y Flujos Cubiertos

| Aspecto | Clases Válidas | Clases No Válidas |
| :--- | :--- | :--- |
| Filtro `Nombre` | Vacío (todas), coincidencia parcial (`"Ender"`, `"Formlabs"`) | Texto sin coincidencias (`"ImpresoraInexistenteXYZ"`) |
| Filtro `TipoImpresora` | Todos (`""`), `Filamento`, `Resina`, `Polimero` | — |
| Carrito de impresoras | ≥ 1 impresora seleccionada (1 hora por defecto) | 0 impresoras (botón deshabilitado) |
| `TiempoReserva` | `UnaHora` (1h), `DosHoras` (2h), `TresHoras`, `CuatroHoras`, `CincoHoras`, `UnDia`, `DosDias` | `NoDefinido` (no seleccionable en desplegable) |
| Datos del cliente (`Nombre`, `Apellidos`, `Dirección`, `Teléfono`) | Todos rellenos con texto no vacío | Alguno vacío (`""`) |
| Confirmación modal | Confirmar (`Button_DialogOK`) | Cancelar (`Button_DialogCancel`) |

---

## 4. Especificación de Casos de Prueba

| ID | Flujo | Precondición | Entradas / Pasos | Resultado Esperado | Método Selenium (`UCReservaImpresoras_UIT`) |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **UC3_CP1** | **Flujo Básico** — Reserva completa con cambio de tiempo | Usuario autenticado en `/reservaimpresoras/selectimpresorasforreserva` | 1. Añadir `Creality Ender 3`.<br>2. Pulsar `Reservar impresoras`.<br>3. Cambiar tiempo a `2 horas`.<br>4. Rellenar `Juan`, `Perez`, `Calle Mayor 10, Albacete`, `600123456`, `Tarjeta de Crédito`.<br>5. Pulsar `Confirmar reserva` y `Guardar reserva`. | Se calcula `10,40 €` (`10,00 + 2 * 0,20`), se crea la reserva y redirige a `/reservaimpresoras/detailreserva?ReservaID=...` mostrando datos del cliente, tabla con `Creality Ender 3` (`2 horas`, `10,40 €`) y total `10,40 €`. | `UC3_CP1_FlujoBasico_ReservaCorrecta` |
| **UC3_CP2.1** | **Flujo Alternativo 1** — Filtro por nombre | Usuario en vista Select | Introducir `Nombre = "Ender"`, `Tipo = ""`, pulsar `Buscar`. | La tabla `TableOfImpresoras` muestra únicamente `Creality Ender 3` (`V2`, `Filamento`, `0,20 €`, `10,00 €`). | `UC3_CP2_FlujoAlternativo_FiltrarImpresorasConResultados` |
| **UC3_CP2.2** | **Flujo Alternativo 1** — Filtro por tipo | Usuario en vista Select | Introducir `Nombre = ""`, `Tipo = "Resina"`, pulsar `Buscar`. | La tabla `TableOfImpresoras` muestra únicamente `Anycubic Photon Mono` (`4K`, `Resina`, `0,50 €`, `15,00 €`). | `UC3_CP2_FlujoAlternativo_FiltrarImpresorasConResultados` |
| **UC3_CP2.3** | **Flujo Alternativo 1** — Filtro combinado | Usuario en vista Select | Introducir `Nombre = "Formlabs"`, `Tipo = "Polimero"`, pulsar `Buscar`. | La tabla `TableOfImpresoras` muestra únicamente `Formlabs Form 3` (`Plus`, `Polimero`, `0,25 €`, `30,00 €`). | `UC3_CP2_FlujoAlternativo_FiltrarImpresorasConResultados` |
| **UC3_CP3** | **Flujo Alternativo 2** — Búsqueda sin resultados | Usuario en vista Select | Introducir `Nombre = "ImpresoraInexistenteXYZ"`, pulsar `Buscar`. | Se muestra la alerta `NoImpresorasMessage` con `"No se encontraron impresoras 3D disponibles con los criterios seleccionados."`. | `UC3_CP3_FlujoAlternativo_FiltrarImpresorasSinResultados` |
| **UC3_CP4** | **Flujo Alternativo 3** — Carrito vacío y quitar impresora | Usuario en vista Select | 1. Verificar carrito inicial vacío.<br>2. Añadir `Creality Ender 3`.<br>3. Quitar `Creality Ender 3`. | Inicialmente `EmptyCartMessage` visible y `proceedToReserve` deshabilitado; al añadir se habilita con total `10,20 €` (1h por defecto); al quitar vuelve a quedar vacío y deshabilitado. | `UC3_CP4_FlujoAlternativo_CarritoVacioYQuitarImpresora` |
| **UC3_CP5** | **Flujo Alternativo 4** — Modificar impresoras seleccionadas | Usuario en vista Select | 1. Añadir `Creality Ender 3` y `Anycubic Photon Mono`.<br>2. Ir a `Create` y verificar ambas.<br>3. Pulsar `Modificar impresoras`, quitar `Anycubic Photon Mono` y volver a `Create`. | En `Create` aparece únicamente `Creality Ender 3` en `TableOfReservaItems`. | `UC3_CP5_FlujoAlternativo_ModificarImpresorasSeleccionadas` |
| **UC3_CP6.1–6.4** | **Flujo Alternativo 5** — Campos obligatorios vacíos | Usuario en vista Create con 1 impresora | Dejar vacío en cada ejecución `Nombre`, `Apellidos`, `Dirección` o `Teléfono`, elegir `PayPal` y pulsar `Confirmar reserva`. | Se muestra error de validación (`ValidationSummary` o `ErrorsShown`) y no se abre el diálogo de confirmación. | `UC3_CP6_FlujoAlternativo_CamposObligatoriosVacios` |
| **UC3_CP7** | **Flujo Alternativo 6** — Cancelar diálogo de confirmación | Usuario en vista Create con 1 impresora y datos válidos | Rellenar datos válidos con `Bizum`, pulsar `Confirmar reserva` y pulsar `Cancelar` en el modal. | El diálogo se cierra sin registrar la reserva y el usuario permanece en `/reservaimpresoras/createreserva`. | `UC3_CP7_FlujoAlternativo_CancelarConfirmacionReserva` |
