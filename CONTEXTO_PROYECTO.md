# Contexto · PDF de Bolsillo 0.3.0

Actualización: 16 de diciembre de 2026. Autor: Iván Solano.

## Encargo actual

El usuario pidió sustituir el diseño anterior por el estilo vigente de StreamVox, Ordena y API Sentinel: **Violeta Líquida**, y publicar cambios, GitHub Pages y nuevas imágenes en el README. La captura aportada muestra también la tarjeta de PDF de Bolsillo en el README de wasatnight/Wasatnight.

## Producto y preservación

WPF / C# / .NET 10.0.402, Windows x64, PDFsharp-WPF fijado a 6.2.2. Herramienta local para unir, extraer, separar, ordenar, girar/quitar páginas y convertir JPG/PNG a PDF. Se conservaron motor, validaciones, límites, historial, avisos de PDF, protección de originales y logo/icono naranja p.

No reintroducir franjas editoriales, encabezados promocionales ni numeraciones de página eliminadas de la interfaz. Las miniaturas muestran nombre del documento y página original; la doble pulsación abre la vista ampliada.

## Diseño vigente

Fondo negro #0b0a0e, grafito translúcido, iluminación violeta/rosa, acciones #f995d2. Barlow 400/700 y Barlow Condensed 700 empaquetadas con OFL. Tema claro violeta complementario. Estilo nativo con gradientes alfa: no Acrylic del escritorio. Documentos en blanco sin tintar. Las fuentes y el fondo decorativo de la web proceden de la familia de proyectos del mismo autor; ver docs/media-provenance.json.

El tema y el idioma ahora se guardan en appearance.json dentro de LocalApplicationData/PDF de Bolsillo. No se guardan rutas ni contenido de documentos. PDF_BOLSILLO_SETTINGS_DIR aísla pruebas.

## Código, pruebas y capturas

Abrir PDF-de-Bolsillo.sln o PDF-de-Bolsillo.code-workspace. Compilar con tools/Compilar.ps1; verificar con tools/Verificar.ps1. El arnés tools/VisualReview.cs solo se compila con RecordDemo=true y está excluido del ejecutable normal. Captura WPF, no el escritorio ni archivos personales.

Se añadieron ejemplos ficticios en ejemplos/presentacion. Las comprobaciones 26+49+16+12 pasan; VALIDATION-0.3.0.md describe su alcance. La revisión visual independiente emitió ship sin correcciones materiales.

## Publicación autorizada

Repositorio: https://github.com/wasatnight/PDF-de-Bolsillo
Sitio previsto: https://wasatnight.github.io/PDF-de-Bolsillo/
Fuente de Pages: main:/docs, presentación estática bilingüe sin procesar documentos.
Versión nueva: v0.3.0; conservar v0.2.1 como publicación histórica.
Paquete: PDF-de-Bolsillo-0.3.0-Windows-x64.zip, runtime y licencias incluidos.

La actualización de medios abarca el README del proyecto, la tarjeta del perfil wasatnight/Wasatnight y la tarjeta correspondiente de wasatnight.github.io, preservando los demás proyectos. Verificar las URLs y hashes públicos al terminar el despliegue.

## Límites conservados

No admite PDF protegidos/cifrados. La exportación omite widgets de formulario y no conserva firmas digitales válidas; valores/apariencias, marcadores, anotaciones y metadatos pueden cambiar. Aplicar aviso existente y revisar resultados. Máximos: 100 archivos/importación, 2.000 páginas, 256 MB/archivo, 40 MP/imagen, 30 acciones.

Licencia del código del autor pendiente de selección. Los avisos de terceros están en third_party/licenses. No actualizar PDFsharp automáticamente: las licencias posteriores difieren.
