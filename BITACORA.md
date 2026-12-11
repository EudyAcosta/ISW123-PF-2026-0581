## 2026-12-01

- Hice: creé el repositorio ISW123-PF-2026-0581 en GitHub, lo cloné en Visual Studio y creé el proyecto Windows Forms DealerMotos. Agregué las carpetas Modelos, Servicios y Utilidades y el archivo BITACORA.md.

- Problema: al principio las carpetas quedaron en la raíz del repo, fuera del proyecto, y una tenía mal escrito el nombre (Servcios).

- Cómo lo resolví: borré las carpetas sueltas, creé el proyecto dentro del repo y las agregué de nuevo desde el Explorador de soluciones, con el nombre corregido.

- Commit: "Estructura inicial del proyecto"







## 2026-12-01 · duración 35 min

- Hice: aquí cree la clase base que en nuestro caso es la clase "Motocicleta" y el enum requerido llamado EstadoMoto.

- Problema: el constructor tenía un punto y coma que no correspondía, usé un valor del enum que no existía (Nuevo) y el archivo del enum no estaba guardado.

- Cómo lo resolví: quité el punto y coma y escribí el cuerpo del constructor, cambié a EstadoMoto.Disponible y guardé el archivo.

- Commit: "se creo la clase Motocicleta y Enum EstadoMoto".





## 2026-12-01 · duración 20 min

- Hice: cree la clase moto, hija de la clase motocicleta la cual por ende hereda marca, modelo y precio, pero en este caso le agregue el cilindraje.

- Problema: solo habia creado la clase sin un metodo que la describiera.

- Cómo lo resolví: cree el metodo Describir()  cerre la clase moto.

- Commit: "cree clase Moto con cilindraje"





## 2026-12-01 · duración 20 min

- Hice: cree otra clase hija llamada pasola, que hereda de motocicleta, fue básicamente la misma estructura que la de la clase moto.

- Problema: ninguno.

- Cómo lo resolví: ninguno.

- Commit: se creo clase pasola.





## 2026-12-06 · duración 17min

- Hice: cree la interfaz IFinanciable agregando dos métodos "CalcularMontoFinanciado" y "CalcularCuotaMensual"

- Problema: ninguno.

- Cómo lo resolvi: ninguno.

- Commit: se creo interfaz IFinanciable.





## 2026-12-06 · duración 50min

- Hice: cree la excepción InicialInsuficienteException y la interfaz IFinanciable, hice que Motocicleta la implemente y programe al monto financiado y la cuota Mensual con las reglas del negocio (inicial mínima, plazo máximo e interés simple).

- Problema: Error CS0535 por no implementar la interfaz, y variables con nombres distintos en el calculo de la cuota.

- Cómo lo resolvi: Escribi los dos métodos con los mismo nombres de la interfaz y corregi los nombres de las variables.

- Commit: Reglas de financiamiento en motocicleta.





## 2026-12-06 · duración 27 min

- Hice: hice que Motocicleta implemente IComparable<Motocicleta> con el método CompareTo, para ordenar las motos por precio con Sort().

- Problema: al agregar la interfaz salió el error CS0535 porque todavía no existía el método CompareTo.

- Cómo lo resolví: escribí CompareTo comparando los precios y probé el orden con una lista de tres motos.

- Commit: Motocicleta implementa IComparable.





## 2026-12-06 · duración 21 min
- Hice: creé el record CuotaFinanciamiento y la clase estática Extensiones con ARd() para formato de moneda dominicana y ContieneSinMayusculas() para poder buscar cualquier moto sin importar si tiene mayuscula.

- Problema: ninguno.

- Cómo lo resolví: ninguno.

- Commit: Record CuotaFinanciamiento y métodos de extensión.





## 2026-12-06 · duración 30 min
- Hice: creé la clase genérica Repositorio<T> con los métodos Agregar, Eliminar, ObtenerTodos y Buscar, que recibe una condición con Func<T, bool>.

- Problema: al principio los métodos solo tenían la firma terminada en punto y coma, sin cuerpo.

- Cómo lo resolví: les puse llaves y escribí la instrucción de cada uno.

- Commit: Repositorio generico.





## 2026-12-06 · duración 35 min
- Hice: creé la clase Inventario, que usa Repositorio<Motocicleta> por dentro e implementa IEnumerable<Motocicleta>. Agregué BuscarPorTexto (con lambda y mi método de extensión) y ObtenerOrdenadasPorPrecio (con Sort e IComparable).

- Problema: usé un campo _repositorio sin haberlo declarado y me salió el error CS0103.

- Cómo lo resolví: declaré el campo y lo creé en el constructor.

- Commit: Inventario con IEnumerable.





## 2026-12-07 · duración 1 h
- Hice: creé el enum TipoPago, la clase StockBajoEventArgs y el servicio ServicioVentas con el método Vender. Aplique las reglas de que solo se vende una moto disponible, descuento del 5% por pago de contado, cambio de estado a Vendida y evento StockBajo cuando quedan menos de 3 motos disponibles.

- Problema: usé el nombre de la clase (Motocicleta.Estado) en lugar del parámetro moto, y la variable total no estaba declarada.

- Cómo lo resolví: usé moto.Estado y moto.Precio, y declaré decimal total antes del if del descuento.

- Commit: Servicio de ventas con evento StockBajo.





## 2026-12-08 · duración 1 h
- Hice: creé el atributo ColumnaAttribute, lo puse en las propiedades de Motocicleta, Moto y Pasola, y armé GeneradorReportes, que lee los atributos con reflection y construye el reporte con StringBuilder y formato es-DO.

- Problema: me salieron errores porque el return estaba dentro del foreach y me faltaba crear el método Formatear.

- Cómo lo resolví: moví el return fuera del ciclo y escribí Formatear como un método aparte.

- Commit: Atributo Columna con reflection y reporte.





## 2026-12-08 · duración 30 min
- Hice: cree una clase estatica clasificador con dos expresiones switch, una me sirve para clasificar las motos según su precio (económica, gama media y premium)
y la otra le "traduce" al cliente el EstadoMoto dándole un mensaje claro si esta en vente, Apartada por un cliente o vendida.

- Problema: salió la advertencia CS8524 porque el switch del enum no era "exhaustivo".

- Cómo lo resolví: agregué esta rayita (_) para cubrir cualquier otro valor.

- Commit: Clasificador con expresión switch.





## 2026-12-08 · duración 50 min
- Hice: agregué ContarPorMarca() en Inventario con un Dictionary<string, int> y un resumen por marca en el reporte. También mostré la clasificación por precio de cada moto.

- Problema: la linea del foreach de las motos las repetí dos veces y salieron los errores CS0136 y CS0161.

- Cómo lo resolví: borré el foreach duplicado y su llave, y dejé un solo ciclo para las descripciones.

- Commit: Dictionary para contar motos por marca.




## 2026-12-08 · duración 25 min
- Hice: creé la clase RegistroAvisos, que se suscribe al evento StockBajo y guarda los avisos. Es el segundo suscriptor del evento.

- Problema: ninguno.

- Cómo lo resolví: ninguno.

- Commit: Registro de avisos como segundo suscriptor.




## 2026-12-09 · duración 40 min
- Hice: creé GeneradorCuotas, un método async que genera la tabla de cuotas con IProgress para el avance y CancellationToken para cancelar.

- Problema: ninguno.

- Cómo lo resolví: ninguno.

- Commit: Generador de cuotas con async y cancelación.




## 2026-12-10 · duracion 47 min
- Hice: armé la pantalla de Inventario en Form1 con una tabla, búsqueda y botón para ordenar por precio, y cargué motos de ejemplo con DatosEjemplo.

- Problema: el diseñador quedó conectado a un método Form1_Load que ya no existía (error CS0103), y la búsqueda y el botón no respondían.

- Cómo lo resolví: agregué el método Form1_Load vacío y conecté los eventos TextChanged y Click desde el panel de eventos de los controles.

- Commit: Pantalla de inventario con búsqueda.




## 2026-12-10 · duracion 30 min
- Hice: armé la pantalla de Ventas con selección de moto y tipo de pago, el botón Vender con try/catch y el aviso de StockBajo en la barra de estado.

- Problema: ninguno.

- Cómo lo resolví: ninguno.

- Commit: Pantalla de ventas con aviso de stock bajo.





## 2026-12-10 · duración 50 min
- Hice: armé la pantalla de Financiamiento con selección de moto, inicial, meses, barra de progreso y botones Generar y Cancelar. Genera la tabla de cuotas con el método async y maneja los errores con try y catch.

- Problema: salieron errores porque el nombre del control nudInicial no coincidía con el del diseñador, y el programa seguía abierto y bloqueaba la compilación (MSB3027).

- Cómo lo resolví: corregí el nombre del control y cerré el programa antes de volver a compilar.

- Commit: Pantalla de financiamiento con async y cancelación.





## 2026-12-11 · 40 min
- Hice: armé la pantalla de Reportes con un botón que llama a GeneradorReportes y muestra el resultado en un cuadro de texto con barra de desplazamiento. El reporte usa reflection para leer el atributo Columna, StringBuilder, formato es-DO y un resumen por marca con Dictionary.

- Problema: el reporte se veía cortado porque el cuadro de texto no tenía barra de desplazamiento y era más alto que la pestaña.

- Cómo lo resolví: activé ScrollBars en Vertical, ajusté la ubicación y el tamaño del cuadro y configuré el Anchor para que se adapte a la ventana.

- Commit: Pantalla de reportes




## 2026-12-11 · 15 min
- Hice: escribí el README con el problema, las 11 reglas del negocio, cómo usar el sistema y la tabla de dónde está cada requisito. También corregí el nombre del archivo de la excepción propia.

- Problema: la tabla del README se veía cortada porque dejé líneas en blanco entre las filas, y un archivo tenía mal escrito el nombre.

- Cómo lo resolví: quité las líneas en blanco y renombré el archivo desde el Explorador de soluciones.

- Commit: README con reglas y tabla de requisitos



