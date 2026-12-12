# Documento de Casos de Prueba — UC Comprar Accesorios

## 1. Identificación
- **Proyecto:** AppForSEII (`commit-de-las-4am/ISII2627commitdelas4am`)
- **Caso de Uso:** UC-Comprar Accesorios
- **Vistas Blazor cubiertas:**
  - `SelectAccesoriosForPurchase.razor` (selección y filtrado de accesorios)
  - `CreateCompraAccesorios.razor` (creación de la compra)
  - `DetailCompraAccesorios.razor` (detalle de la compra realizada)
- **Tarea asociada:** `#164` — Corregir POST/UT de Comprar accesorios y añadir documentación de pruebas en `req/` (rama `issue164`)
- **Suite automatizada:** `test/AppForSEII.UIT/UCCompraAccesorios/UCCompraAccesorios_UIT.cs`
- **Page Objects (todos con locators `By.Id`):**
  - `SelectAccesoriosForPurchase_PO.cs`
  - `CreateCompraAccesorios_PO.cs`
  - `DetailCompraAccesorios_PO.cs`

---

## 2. Precondiciones Generales
1. La API (`AppForSEII.API`) y la aplicación Web Blazor (`AppForSEII.Web`) están en ejecución sobre LocalDB (`(localdb)\mssqllocaldb`).
2. El usuario `elena@uclm.es` (`Password1234%`) está registrado y se autentica en `/Account/Login`.
3. La base de datos contiene los accesorios iniciales cargados por `SeedData.cs`:
   - **Accesorio 1:** `Bobina PLA Rojo`, categoría `Repuestos`, compatibilidad `Cualquier impresora FDM`, precio `19,99 €`, stock disponible > 0.
   - **Accesorio 2:** `Boquilla Latón 0.4mm`, categoría `Boquillas`, compatibilidad `Creality Ender 3`, precio `4,50 €`, stock disponible > 0.

---

## 3. Clases de Equivalencia y Flujos Cubiertos

| Aspecto | Clases Válidas | Clases No Válidas |
| :--- | :--- | :--- |
| Filtro `Nombre` | Vacío (todos), coincidencia parcial (`"Bobina"`) | Texto sin coincidencias (`"AccesorioInexistenteXYZ"`) |
| Filtro `Categoría` | Todas (`""`), `Boquillas`, `Repuestos`, `Herramientas`, `Adhesivos` | — |
| Filtro `Compatibilidad` | Vacío (todas), coincidencia parcial (`"Ender 3"`) | Texto sin coincidencias |
| Carrito de accesorios | ≥ 1 accesorio seleccionado | 0 accesorios (botón `Comprar accesorios` deshabilitado) |
| Datos del cliente (`Nombre`, `Apellidos`, `Dirección`, `Teléfono`) | Todos rellenos con texto no vacío | Alguno vacío (`""`) |
| Método de pago | `TarjetaCredito`, `PayPal`, `Bizum` | — |

---

## 4. Especificación de Casos de Prueba

| ID | Flujo | Precondición | Entradas / Pasos | Resultado Esperado | Método Selenium (`UCCompraAccesorios_UIT`) |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **UC1_CP1** | **Flujo Básico** — Compra correcta de accesorio | Usuario autenticado en `/compraaccesorios/selectaccesoriosforpurchase` | 1. Añadir `Bobina PLA Rojo`.<br>2. Pulsar `Comprar accesorios`.<br>3. Rellenar `Jorge`, `García López`, `Calle Mayor 10, Albacete`, `600123456`, `Tarjeta de Crédito`.<br>4. Pulsar `Finalizar compra` y confirmar diálogo. | Se registra la compra y redirige a la vista de detalle mostrando dirección `Calle Mayor 10, Albacete`, total `19,99 €` y la línea `Bobina PLA Rojo` (`1`, `19,99 €`). | `UC1_CP1_FlujoBasico_CompraCorrecta` |
| **UC1_CP2.1** | **Flujo Alternativo 1** — Filtro por categoría | Usuario en vista Select | Seleccionar `Categoría = "Boquillas"`, dejar nombre y compatibilidad vacíos y pulsar `Buscar`. | La tabla `TableOfAccesorios` muestra únicamente `Boquilla Latón 0.4mm` (`Boquillas`, `Creality Ender 3`, `4,50 €`). | `UC1_CP2_FlujoAlternativo_FiltrarAccesoriosConResultados` |
| **UC1_CP2.2** | **Flujo Alternativo 1** — Filtro por compatibilidad | Usuario en vista Select | Introducir `Compatibilidad = "Ender 3"`, dejar nombre y categoría vacíos y pulsar `Buscar`. | La tabla `TableOfAccesorios` muestra únicamente `Boquilla Latón 0.4mm` (`Boquillas`, `Creality Ender 3`, `4,50 €`). | `UC1_CP2_FlujoAlternativo_FiltrarAccesoriosConResultados` |
| **UC1_CP2.3** | **Flujo Alternativo 1** — Filtro por nombre | Usuario en vista Select | Introducir `Nombre = "Bobina"`, dejar categoría y compatibilidad vacíos y pulsar `Buscar`. | La tabla `TableOfAccesorios` muestra únicamente `Bobina PLA Rojo` (`Repuestos`, `Cualquier impresora FDM`, `19,99 €`). | `UC1_CP2_FlujoAlternativo_FiltrarAccesoriosConResultados` |
| **UC1_CP3** | **Flujo Alternativo 2** — Búsqueda sin resultados | Usuario en vista Select | Introducir `Nombre = "AccesorioInexistenteXYZ"` y pulsar `Buscar`. | No se muestran resultados y aparece el mensaje `"No hay accesorios disponibles con esos filtros."`. | `UC1_CP3_FlujoAlternativo_FiltrarAccesoriosSinResultados` |
| **UC1_CP4** | **Flujo Alternativo 3** — Carrito vacío y quitar accesorio | Usuario en vista Select | 1. Verificar carrito inicial vacío.<br>2. Añadir `Bobina PLA Rojo`.<br>3. Pulsar `Quitar` en `Bobina PLA Rojo`. | Inicialmente muestra `"El carrito está vacío."` y botón de compra deshabilitado; al añadir se habilita; al quitar vuelve a quedar vacío y deshabilitado. | `UC1_CP4_FlujoAlternativo_CarritoVacioYQuitarAccesorio` |
| **UC1_CP5** | **Flujo Alternativo 4** — Modificar accesorios seleccionados | Usuario en vista Select | 1. Añadir `Bobina PLA Rojo` y `Boquilla Latón 0.4mm`.<br>2. Ir a `Create` y pulsar `Modificar accesorios`.<br>3. Quitar `Boquilla Latón 0.4mm` y volver a `Create`. | El resumen de compra se actualiza mostrando únicamente `Bobina PLA Rojo`. | `UC1_CP5_FlujoAlternativo_ModificarAccesoriosSeleccionados` |
| **UC1_CP6.1–6.4** | **Flujo Alternativo 5** — Campos obligatorios vacíos | Usuario en vista Create con `Bobina PLA Rojo` en carrito | Dejar vacío en cada ejecución `Nombre`, `Apellidos`, `Dirección` o `Teléfono`, elegir `PayPal` y pulsar `Finalizar compra`. | Se muestra error de validación en el formulario y no se registra la compra. | `UC1_CP6_FlujoAlternativo_CamposObligatoriosVacios` |