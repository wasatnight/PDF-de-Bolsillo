# PDF de Bolsillo

**Your PDFs. Put together.** A local Windows workspace to merge, split, extract, rotate and rearrange PDF pages, and turn JPG/PNG images into PDF.

[Visit the website](https://wasatnight.github.io/PDF-de-Bolsillo/) · [Download Windows v0.3.0](https://github.com/wasatnight/PDF-de-Bolsillo/releases/download/v0.3.0/PDF-de-Bolsillo-0.3.0-Windows-x64.zip) · [Español](README.es.md)

![PDF de Bolsillo 0.3.0, English dark theme](docs/assets/desktop-dark-en.png)

## Violeta Líquida — v0.3.0

Black and translucent graphite, soft violet reflections, pink actions, Barlow text and Barlow Condensed headings follow the visual language of StreamVox, Ordena and API Sentinel. A complementary light theme is available. Appearance and language preferences are saved locally between sessions.

The original icon, composition workflow, English/Spanish, shortcuts and document safeguards remain. GitHub Pages presents the project; the Windows application processes documents.

## Open, arrange, export

1. Open PDF, JPG and PNG files, or drag them into the window. Each import joins the end of the composition.
2. Inspect with a double click or Enter. Select several with Ctrl/Shift, rotate, drag to reorder, move with arrows or remove pages.
3. Export the whole composition to merge it, extract selected pages or enter ranges, or split into files by page/range.
4. Image settings include A4 portrait/landscape, fit-to-image, and margins from 0 to 70 mm.

Ranges refer to the **current output order**, left to right and top to bottom. Repeated, overlapping, reversed and out-of-bounds ranges are rejected. Image settings apply only to images; source PDFs keep their page size and orientation.

Ctrl+Z/Ctrl+Y undo/redo; Ctrl+R rotates; Delete removes pages; Alt+arrows moves the selection. Escape cancels work or dismisses a dialog. New composition asks for confirmation and clears the composition/history.

## Screenshots

These captures show the actual WPF app using **fictional sample documents**, included under <code>ejemplos/presentacion/</code>.

<details><summary>Light theme</summary>

![English light theme](docs/assets/desktop-light-en.png)

</details>

<details><summary>Spanish interface</summary>

![Spanish dark theme](docs/assets/desktop-dark-es.png)

</details>

<details><summary>Page ranges and image settings</summary>

![Actual export dialog](docs/assets/export-dark-en.png)

</details>

<details><summary>Expanded page preview</summary>

![Actual expanded page preview](docs/assets/preview-dark-en.png)

</details>

![Interface tour: themes and languages](docs/assets/pdf-bolsillo-0.3.0.gif)

The GIF cycles through actual interface captures. It is a visual tour, not a performance benchmark.

## Run on Windows

Download the Windows ZIP, extract **all** its contents and open <code>PdfDeBolsillo.exe</code>. Keep all included runtime files beside the executable. No .NET installation or account is required.

Windows x64, using Windows PDF APIs with a minimum contract of Windows 10 build 19041. Verified on the development computer; clean-machine certification is not claimed. The executable is unsigned.

Appearance/language are saved in <code>%LOCALAPPDATA%/PDF de Bolsillo/appearance.json</code>, without document content or paths. <code>PDF_BOLSILLO_SETTINGS_DIR</code> selects an isolated preferences directory for tests.

## Original documents and compatibility

- Originals are never overwritten. The app works with temporary session copies and independent output files.
- Replacing existing outputs requires confirmation. Temporary files and rollback protect previous outputs if writing fails.
- Encrypted/restricted PDFs, including protected files with an empty opening password, are rejected.
- PDF export omits interactive form widgets and does not preserve valid digital signatures. Form values/appearance, bookmarks, annotations and metadata may change. The app warns before export; review results before sharing.
- Limits: 100 files per import, 2,000 pages, 256 MB per file, 40 megapixels per image and 30 undo actions.

## Develop and verify

C#, .NET 10, WPF, PDFsharp-WPF **6.2.2** and Windows.Data.Pdf. Open <code>PDF-de-Bolsillo.code-workspace</code> in VS Code, or <code>PDF-de-Bolsillo.sln</code> in Visual Studio with .NET 10 support.

    .\tools\Compilar.ps1
    .\tools\Verificar.ps1

SDK 10.0.402 and package versions are pinned. Restore uses NuGet.Config; the Windows package includes the runtime. Review PDFsharp's version-specific license before upgrading.

The visual harness compiles only with <code>-p:RecordDemo=true</code> and is excluded from normal distributions. It uses synthetic files and tests controls, native scrollbar paging, preferences and hashes. See [validation](VALIDATION-0.3.0.md).

## Website

The bilingual static GitHub Pages presentation, fonts and actual app screenshots live in <code>docs/</code>. Pages serves <code>main:/docs</code>. The website does not open, upload or process visitors' documents.

## Third-party notices

The author's source license remains pending selection; public source alone grants no reuse license. PDFsharp 6.2.2, .NET, Windows SDK components and fonts retain their own licenses. Notices are in <code>third_party/licenses/</code> and the Windows package. Barlow and Barlow Condensed use the SIL Open Font License.
