# Validation · PDF de Bolsillo 0.3.0

Scope: native Windows x64 development machine, synthetic PDF/image fixtures, actual WPF render captures, and static website in a fresh headless Edge context. Validation completed 2026-12-16. This is not clean-machine or assistive-technology certification.

## Checks performed

- 26 existing composition and localization checks: selection, movement, rotation, history, bilingual labels and live switching.
- 49 existing PDF/filesystem checks: import, Windows PDF thumbnails, merge/extract/split, page sizes/orientation, image decoding, forms/protection warnings, original-path safeguards, cancellation, atomic publication/rollback and original SHA-256 equality.
- 16 visual/control checks: bundled fonts, seven actual PDF/image pages, selection/export, rotate/undo, theme and language button events, native scrollbar track Invoke/paging, export fields in both languages/themes, original hashes, preference round-trip and invalid-JSON recovery.
- 12 browser checks: initial language, real screenshot loading, theme/language switching, modal screenshot assets, no horizontal overflow at 390/360px, reduced motion, versioned download URL, and no browser errors or failed local requests.
- Separate independent visual reviewer returned **ship**, with no material fixes, covering the native desktop/minimum window, export/preview and static desktop/mobile presentation.

Reports are in docs/validation-composition-0.3.0.json, docs/validation-pdf-0.3.0.json, docs/validation-ui-0.3.0.json and docs/validation-website-0.3.0.json. Public native screenshots are under docs/assets.

## Boundaries

The website tests used local static assets before publication; public download and deployment URLs must also be verified after release. This document does not itself confirm GitHub deployment.

High-contrast resource fallbacks exist in source but have not been visually certified. No actual OS Acrylic/backdrop blur is implemented or claimed. PDF forms, signatures, bookmarks and annotations retain the limits described in README.md. The core PDF engine and pinned PDFsharp dependency were not changed by the visual redesign.

The normal distributable excludes developer-only VisualReview and DemoRecorder code. Licenses are bundled beside the runtime. Source licensing remains pending selection.
