# 17 utilidades para Windows

Herramientas independientes para organizar archivos, capturar texto de la pantalla, gestionar ventanas y controlar el sonido de cada aplicación.

**[Descargar las 17 utilidades para Windows x64](https://github.com/fuskio64/utilidades-windows/releases/latest/download/Utilidades-Windows-x64.zip)**

Extrae el ZIP y abre el ejecutable que quieras usar. La guía incluida se puede consultar sin conexión. Los ejecutables no tienen firma digital.

Windows x64 desktop tools. [Download the ZIP](https://github.com/fuskio64/utilidades-windows/releases/latest/download/Utilidades-Windows-x64.zip), extract it and run the tool you need. The binaries are unsigned.

## Qué hace cada programa

| Ejecutable | Función |
| --- | --- |
| Ordenar archivos.exe | Ordena los archivos de una carpeta en subcarpetas por tipo. Puedes revisar qué se moverá antes de aplicar los cambios y deshacer la última organización. |
| CarpetaTemporal.exe | Crea una carpeta temporal en el Escritorio. Con Examinar puedes crearla en otra ubicación para esa sesión. Puedes vaciar la carpeta activa, vaciar la del Escritorio al iniciar Windows o eliminar la activa al cerrar el programa, previa confirmación. |
| QueUsaEsteArchivo.exe | Elige o arrastra un archivo para ver qué procesos lo tienen abierto. Resulta práctico cuando Windows te impide moverlo o borrarlo. |
| Modo presentación.exe | Prepara el escritorio para presentar. Puedes ocultar iconos, silenciar avisos o audio, minimizar ventanas y usar un fondo gris o una imagen propia. Para recuperar el estado anterior, elige Restaurar todo desde el icono junto al reloj de Windows. |
| CensurarZona.exe | Pixela zonas de la pantalla antes de capturarla. El programa trabaja en la pantalla donde está el ratón y permite copiar o guardar el resultado. |
| FijarVentana.exe | Mantiene la ventana activa por encima de las demás. Pulsa el mismo atajo para desfijarla. |
| Cuentagotas.exe | Captura el color de cualquier punto de la pantalla y copia su código HEX. También muestra el valor RGB y los colores recientes. |
| Pizarra.exe | Dibuja en pizarras flotantes y ajusta el color, el grosor y la opacidad. Puedes abrir imágenes y guardar el dibujo como PNG, incluido con fondo transparente. |
| Copiar texto de pantalla.exe | Selecciona un recuadro de la pantalla y usa el reconocimiento de texto de Windows para copiar lo que aparece al portapapeles. |
| Temporizador.exe | Reúne una cuenta atrás y un cronómetro con vueltas en una ventana flotante. Puedes elegir una duración rápida o introducir la tuya. |
| Descansos.exe | Te recuerda que hagas una pausa para descansar la vista o la espalda. Desde el icono junto al reloj puedes personalizar el intervalo y el mensaje, probar el aviso o pausar los recordatorios. |
| Cafeina.exe | Mantiene activa la pantalla mientras está encendida la utilidad. Actívala y desactívala desde el icono junto al reloj. |
| ApagadoProgramado.exe | Programa el apagado o el reinicio del ordenador con un plazo fijo o personalizado. Muestra la cuenta atrás y te permite cancelarla. |
| PostIts.exe | Pega notas en el escritorio. Las notas usan ocho tonos pastel y conservan su texto, color y posición al salir del programa. Cada nota tiene menús de Archivo y Edición. Haz clic derecho sobre ella para guardar, cambiar el color o cerrarla y borrarla previa confirmación. |
| SilenciarApp.exe | Silencia o reactiva una aplicación sin cambiar el volumen general. En la lista aparecen las aplicaciones que han reproducido sonido recientemente. |
| Desactivar teclado o ratón.exe | Desactiva temporalmente el teclado o el ratón desde la ventana o el icono junto al reloj. Puedes desactivar uno cada vez. Al pausar el ratón, aparece un aviso con el atajo para reactivarlo. |
| RemapeadorTeclas.exe | Configura una tecla para que envíe otra o una secuencia de varias. Las asignaciones se guardan y se aplican al abrir el programa. Puedes activarlo al iniciar Windows. |

## Compilar desde el código fuente

En Windows x64, abre Windows PowerShell de 64 bits en la carpeta del proyecto y ejecuta ` .\build.ps1 `. El script usa el compilador de .NET Framework 4 y los metadatos de Windows para el reconocimiento de texto. Genera los ejecutables en `bin`.

[Web del autor](https://eugenioms.com/) · [Invítame a un café](https://buymeacoffee.com/eugecomic)
