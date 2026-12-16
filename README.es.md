# PDF de Bolsillo

**Une tus PDF. Conserva tus originales.** Herramienta local para Windows para unir, separar, extraer, girar y reorganizar páginas PDF, y convertir imágenes JPG/PNG a PDF.

[Sitio del proyecto](https://wasatnight.github.io/PDF-de-Bolsillo/) · [Descargar Windows v0.3.0](https://github.com/wasatnight/PDF-de-Bolsillo/releases/download/v0.3.0/PDF-de-Bolsillo-0.3.0-Windows-x64.zip) · [English](README.md)

![PDF de Bolsillo en español, tema oscuro](docs/assets/desktop-dark-es.png)

## Violeta Líquida

La versión 0.3.0 adopta la familia visual de StreamVox, Ordena y API Sentinel: negro, grafito translúcido, reflejos violetas, acciones rosas y tipografía Barlow. Incluye tema claro complementario y guarda el idioma y la apariencia entre sesiones. Conserva el icono y las funciones existentes.

## Usarla

1. Extrae todo el ZIP y abre <code>PdfDeBolsillo.exe</code>. Conserva juntos los archivos incluidos; no hace falta instalar .NET.
2. Abre PDF, JPG o PNG, o arrástralos a la ventana. Cada importación se añade al final.
3. Selecciona con clic, Ctrl+clic o Mayús+clic. Doble clic o Enter amplía la página.
4. Arrastra o usa las flechas para ordenar; gira o quita páginas. Ctrl+Z/Ctrl+Y deshacen y rehacen.
5. Exporta toda la composición para unirla, extrae la selección o números/rangos, o separa por página/rango.

Los rangos usan la **posición actual de salida**, de izquierda a derecha y de arriba abajo. Las opciones A4, orientación, ajuste a la imagen y márgenes se aplican solo a las imágenes.

## Capturas reales

Todas las imágenes muestran la aplicación WPF con documentos ficticios incluidos en <code>ejemplos/presentacion/</code>.

![Tema claro](docs/assets/desktop-light-es.png)

<details><summary>Exportar por páginas o rangos</summary>

![Opciones de exportación](docs/assets/export-dark-es.png)

</details>

<details><summary>Vista ampliada de una página</summary>

![Vista previa real](docs/assets/preview-dark-es.png)

</details>

## Originales y compatibilidad

Se trabaja con copias temporales y salidas independientes. Los originales nunca se sobrescriben. Reemplazar salidas existentes requiere confirmación. La exportación usa temporales y reversión si falla una escritura.

No se admiten PDF cifrados o restringidos. Las copias exportadas no conservan campos de formulario interactivos ni firmas digitales válidas; los valores/apariencias de formularios, marcadores, anotaciones y metadatos pueden cambiar. La app muestra un aviso antes de exportar; revisa el resultado antes de compartirlo.

Límites: 100 archivos por importación, 2.000 páginas, 256 MB por archivo, imágenes de hasta 40 megapíxeles e historial de 30 acciones.

## Código y verificación

Abre <code>PDF-de-Bolsillo.code-workspace</code> en VS Code o <code>PDF-de-Bolsillo.sln</code> en Visual Studio compatible con .NET 10. Compila con tools/Compilar.ps1 y verifica con tools/Verificar.ps1. Consulta [la validación](VALIDATION-0.3.0.md).

El procesamiento ocurre en Windows. GitHub Pages publica la presentación, las capturas y enlaces de descarga; no procesa documentos del visitante.

Las preferencias se guardan en <code>%LOCALAPPDATA%/PDF de Bolsillo/appearance.json</code>, sin rutas ni contenido de documentos. <code>PDF_BOLSILLO_SETTINGS_DIR</code> permite aislarlas durante pruebas.

La licencia del código del autor está pendiente de selección. Los avisos de terceros están en <code>third_party/licenses/</code>; las fuentes usan SIL Open Font License. PDFsharp-WPF está fijado a 6.2.2 y requiere revisar su licencia antes de actualizarlo.
