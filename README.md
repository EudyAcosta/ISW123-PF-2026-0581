\# DealerMotos: Dealer de motocicletas (inventario, ventas y financiamiento)



Estudiante: Eudy Acosta Gutiérrez · Matrícula: 2026-0581 · ISW-123-50



\## Qué problema resuelve



Un dealer que vende motos y pasolas lleva hoy su inventario, sus ventas y los financiamientos de forma manual, y se equivoca en los precios, en las cuotas y en el stock. DealerMotos permite consultar y buscar el inventario, registrar ventas al contado o financiadas, calcular la cuota de un financiamiento y generar un reporte. Además avisa cuando quedan pocas motos disponibles.



\## Reglas del negocio



1\. El precio de una moto debe ser mayor que cero.

2\. La inicial de un financiamiento debe ser al menos el 20% del precio.

3\. La inicial no puede ser igual ni mayor al precio de la moto.

4\. El plazo del financiamiento va de 1 a 36 meses.

5\. El financiamiento cobra 12% de interés anual simple: cuota = (monto + monto × 12% × meses / 12) / meses.

6\. Toda moto nueva entra al inventario como Disponible.

7\. Solo se puede vender una moto en estado Disponible.

8\. Al registrar una venta, la moto pasa a Vendida.

9\. Si después de una venta quedan menos de 3 motos disponibles, el sistema avisa.

10\. El pago de contado tiene un 5% de descuento.

11\. Las motos se clasifican por precio: Económica (menos de 100,000), Gama media (de 100,000 a menos de 180,000) y Premium (180,000 o más).



\## Cómo usarlo



1\. Clona el repositorio y abre la solución `DealerMotos.slnx` en Visual Studio.

2\. Presiona F5. El sistema abre con 5 motos de ejemplo.

3\. \*\*Inventario:\*\* busca por marca o modelo (sin importar mayúsculas) y ordena por precio.

4\. \*\*Ventas:\*\* elige una moto y el tipo de pago, y pulsa Vender. Al quedar menos de 3 disponibles, la barra de abajo muestra el aviso.

5\. \*\*Financiamiento:\*\* elige una moto, escribe la inicial y los meses, y pulsa Generar cuotas. Puedes cancelar mientras corre la barra.

6\. \*\*Reportes:\*\* pulsa Generar para ver el reporte del inventario con el resumen por marca.



\## Dónde está cada requisito



Las rutas son relativas a la carpeta del proyecto `DealerMotos/DealerMotos/`.



| Requisito | Archivo y método |

|-----------|------------------|

| Validaciones con if | Modelos/Motocicleta.cs → CalcularMontoFinanciado, CalcularCuotaMensual; Servicios/ServicioVentas.cs → Vender |



| Expresión switch con patrones | Utilidades/Clasificador.cs → ClasificarPorPrecio, TextoEstado |



| Ciclos sobre List y Dictionary | Servicios/Inventario.cs → ContarPorMarca; Utilidades/GeneradorReportes.cs → Generar |



| Evento propio con EventHandler<T> | Servicios/ServicioVentas.cs → event StockBajo |



| 2 suscriptores del evento | Servicios/RegistroAvisos.cs → AlStockBajo; Form1.cs → lblAviso (barra de estado) |



| Delegados o lambdas para filtrar | Servicios/Inventario.cs → BuscarPorTexto; Servicios/Repositorio.cs → Buscar(Func<T, bool>) |



| Async con barra de progreso y cancelación | Servicios/GeneradorCuotas.cs → GenerarAsync; Form1.cs → btnGenerar\_Click, btnCancelar\_Click |



| Excepción propia | Modelos/InicialInsuficienteException.cs |



| try/catch específicos | Form1.cs → btnVender\_Click, btnGenerar\_Click |



| Enum | Modelos/EstadoMoto.cs, Modelos/TipoPago.cs |



| Record | Modelos/CuotaFinanciamiento.cs |



| Genérico | Servicios/Repositorio.cs → Repositorio<T> |



| 2 métodos de extensión | Utilidades/Extensiones.cs → ARd, ContieneSinMayusculas |



| Clase base abstracta con 2 hijas | Modelos/Motocicleta.cs; Modelos/Moto.cs; Modelos/Pasola.cs |



| Interfaz propia | Modelos/IFinanciable.cs |



| Propiedades con validación | Modelos/Motocicleta.cs → Precio |



| IComparable | Modelos/Motocicleta.cs → CompareTo |



| IEnumerable | Servicios/Inventario.cs → GetEnumerator |



| Atributo propio leído con reflection | Utilidades/ColumnaAttribute.cs; Utilidades/GeneradorReportes.cs → Generar |



| Reporte con StringBuilder y formato es-DO | Utilidades/GeneradorReportes.cs → Generar; Utilidades/Extensiones.cs → ARd |



| Búsqueda sin importar mayúsculas | Utilidades/Extensiones.cs → ContieneSinMayusculas |







\## Capturas



Están en el PDF de entrega.

