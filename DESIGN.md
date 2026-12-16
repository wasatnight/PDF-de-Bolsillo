---
name: "PDF de Bolsillo"
description: "Violeta Líquida for native Windows document composition and its static website."
colors:
  canvas: "#0b0a0e"
  canvas-light: "#f3edf7"
  ink: "#fcf2ff"
  ink-light: "#261b2e"
  muted-ink: "#e0d4e8"
  muted-ink-light: "#5d486b"
  line: "#e5ceff2b"
  line-light: "#5e3f713a"
  glass-edge: "#e5ceff3a"
  glass-edge-light: "#b89ac955"
  shell-base: "#2d2736dd"
  shell-base-light: "#fff9ffdc"
  field: "#17141dc9"
  field-light: "#fffbffdc"
  raised: "#ece0ff18"
  raised-light: "#ffffffb0"
  hover: "#f995d22c"
  hover-light: "#8a286f22"
  selected: "#53344870"
  selected-light: "#ead2e5ea"
  accent: "#f995d2"
  accent-light: "#8a286f"
  accent-ink: "#260f30"
  accent-ink-light: "#fff3fc"
  accent-end: "#f09bd9"
  accent-end-light: "#782461"
  error-ink: "#ffb1ce"
  error-ink-light: "#a3224e"
  popover: "#211c29ff"
  popover-light: "#fff9ffff"
  overlay: "#0b0910ad"
  overlay-light: "#50425a80"
  rose-light: "#62386968"
  rose-light-light: "#d3a7d844"
  violet-light: "#5d427966"
  violet-light-light: "#bfa4d955"
  highlight: "#f3dcff15"
  highlight-light: "#ffffffa0"
  paper-thumbnail: "#fffdf8"
  paper-preview: "#fffefa"
  mark: "#ad3e20"
  web-surface: "#28232f"
  web-quiet: "#bcaec9"
  web-lavender: "#cbabf8"
typography:
  display:
    fontFamily: "Barlow Condensed"
    fontSize: "34px"
    fontWeight: 700
  empty-title:
    fontFamily: "Barlow Condensed"
    fontSize: "32px"
  dialog-title:
    fontFamily: "Barlow Condensed"
    fontSize: "24px"
    fontWeight: 600
  body:
    fontFamily: "Barlow"
    fontSize: "13px"
  muted:
    fontSize: "12px"
  action:
    fontSize: "13px"
    fontWeight: 600
rounded:
  checkbox: "4px"
  control: "18px"
  field: "10px"
  card: "12px"
  panel: "20px"
spacing:
  field: "9px"
  gap: "16px"
  workspace: "18px"
  outer: "20px"
  dialog: "28px"
components:
  button-primary:
    textColor: "{colors.accent-ink}"
    typography: "{typography.action}"
    rounded: "{rounded.control}"
    padding: "9px 13px"
  button-secondary:
    backgroundColor: "{colors.raised}"
    textColor: "{colors.ink}"
    rounded: "{rounded.control}"
    padding: "9px 13px"
  input:
    backgroundColor: "{colors.field}"
    textColor: "{colors.ink}"
    rounded: "{rounded.field}"
    padding: "9px"
  panel:
    backgroundColor: "{colors.shell-base}"
    textColor: "{colors.ink}"
    rounded: "{rounded.panel}"
  page-selected:
    backgroundColor: "{colors.selected}"
    textColor: "{colors.ink}"
    rounded: "{rounded.card}"
    padding: "9px"
---

# Design System: PDF de Bolsillo

## Overview

**Creative North Star: "Violeta Líquida, adapted to the document workbench"**

The requested current StreamVox, Ordena and API Sentinel language uses black and translucent graphite, violet and rose ambient light, pink actions and condensed headings. The native PDF composition workflow and original orange p. mark remain the product anchors. Light mode uses pale violet with deep rose actions. Documents stay white and untinted.

The source of truth is VisualTheme.cs, App.xaml, MainWindow.xaml, ExportWindow.xaml, PagePreviewWindow.xaml and docs/styles.css. Ordena's current DESIGN.md supplies visual provenance, not native geometry. Current captures are docs/assets/desktop-dark-en.png and docs/assets/desktop-light-es.png. Native language and theme choices persist locally; this document makes no publication claim.

**Key Characteristics:**
- Native alpha layers and radial ambient light without OS blur.
- Embedded Barlow body and Barlow Condensed headings.
- Untinted document imagery, existing workflows and safety confirmations.
- Centered bilingual static website with real app screenshots.

Frontmatter converts WPF #AARRGGBB exactly to CSS #RRGGBBAA. The sidecar retains original notation. Native sizes are DIP, represented as px for portable consumers, rather than physical pixels. Web CSS measurements are separate.

## Colors

### Primary

Accent and accent-end define the primary diagonal gradient, from accent-end at the top-left to accent at the bottom-right. Accent-ink supplies its text. Dark mode uses pink over graphite; light mode uses deep rose with pale text. Accent also marks focus and selected page edges.

### Secondary

Rose-light and violet-light provide environmental light beneath the main window's translucent panels. Error-ink is reserved for validation feedback. These are document-tool roles; API Sentinel's monitoring status palette is not imported.

### Neutral

Canvas supports shell-base, field, raised, hover, and selected layers. Ink and muted-ink separate content from supporting information. Line and glass-edge are distinct: internal boundaries versus illuminated outer edges. Popover is nearly opaque to protect dialog and menu text; overlay dims the surrounding workspace. Highlight fades diagonally into transparent white inside buttons. Paper-thumbnail and paper-preview retain the actual warm whites used by the document frames. Mark records the original identity color, not an action accent.

**The Document Fidelity Rule.** Keep document imagery untinted; apply theme materials around the paper.

High contrast replaces resource colors at runtime: Ink, MutedInk, and ErrorInk become WindowText; Accent and Selected become Highlight; AccentInk becomes HighlightText; Line and GlassEdge become WindowText; remaining resources become Window. Caption customization is skipped. App.xaml.cs reapplies the palette when Windows high contrast changes. Hard-coded paper and mark colors remain, as do disabled opacity and transparent gradient endpoints. This is an implemented accommodation, not a comprehensive forced-color redesign. High contrast has not been visually exercised in this review.

## Typography

Native BodyFont is embedded Barlow and DisplayFont is embedded Barlow Condensed. Bundled faces are Barlow 400/700 and Barlow Condensed 700. Body uses 13 DIP; supporting text commonly uses 12. The brand requests 34 Bold, the empty-state title 32, export title 28 SemiBold and dialog title 24 SemiBold. WPF resolves weights against bundled faces; no separate 600 face is established. Preview headings and busy titles use 18. Native text wraps and measures naturally.

The website self-hosts matching WOFF2 faces. Body is 17px/1.55, falling to 16px at 700px. Hero headings use clamp(64px,7.6vw,100px), weight 700, line height .94 and tracking -.025em. Mobile overrides reach clamp(48px,12vw,64px) at 520px. These CSS values do not define native controls.

## Layout

The main window opens at 1380 by 960 with an 840 by 640 minimum. A full-width header sits above a flexible composition panel and right inspector. Outer margins are 20, the header has 24 horizontal / 18 vertical padding and 16 below it, and the composition-to-inspector gap is 16. The composition's inner margin is 18. Inspector width is 268, changing to 228 below a 1050 window width; its content margin is 22 horizontal / 24 vertical.

Toolbar and page list WrapPanels let tools and pages wrap as width changes; vertical scrolling carries overflow. Each page content stack is 174 wide with a 244-high paper frame; item padding is 9 and inter-item margins are 12 horizontal / 16 vertical. The empty-state message is centered with a 340 maximum width. These are this surface's measurements, not mandatory geometry for every future dialog.

Export is an owner-centered 560-wide native window with height measured to content, 28 content margin, and a scroll area capped at 760. Preview opens at 830 by 860, minimum 540 by 480, and uses a uniform Viewbox to fit the document. Native title bars and window controls remain. Native windows have no mobile breakpoint system or monitoring navigation rail.

The static website centers its opening and uses a 1260px main container. CSS adaptations occur at 1280px, 700px and 520px. The workflow becomes one column at 700px. Screenshot tabs switch app images, not the website palette. Web actions use capsule corners (999px), 12px 25px padding and 49px minimum height. The site presents downloads and does not process files.

## Elevation & Depth

WPF uses tonal translucency, full-edge borders, diagonal button highlights, and two radial ambient fields. There is no DropShadowEffect, Acrylic, Mica, backdrop sampling, or blur. Rose begins at top-left; violet begins at top-right. The primary fill remains a two-stop diagonal gradient in both themes.

**The Native Material Rule.** Reproduce the approved glass character with the implemented native layers; do not import browser backdrop-filter recipes as if they were WPF behavior.

Control states change immediately through template triggers. No timed native animation or easing is established. No native reduced-transparency toggle or reduced-motion branch is present. The website disables smooth scrolling and button transitions under prefers-reduced-motion, and removes the liquid image under forced colors. Its screenshot shadow is 0 22px 52px #05040888; buttons transition background and transform for .18s. These effects are web-only.

## Shapes

Native GlassPanel corners are 20; in-app dialogs and preview headers use 16. Page selection frames, toolbar containers, and inset notices use 12; fields and combo popovers use 10. Buttons use 18, nesting an inner highlight radius of 17. Checkboxes use a compact 18-square frame with radius 4. Standard borders are 1; focused buttons/fields and selected page frames use 2. Paper remains rectangular. Preserve the original p. mark's compact rectangle and 3 corner radius.

## Components

### Buttons

Primary actions use the accent-end-to-accent gradient with accent-ink text; secondary actions use raised fill and ink. Both keep a thin glass-edge boundary and highlight-to-transparent inner layer. Default padding is 13 horizontal / 9 vertical and minimum height is 38. Hover changes the border to accent. Keyboard focus changes it to accent at thickness 2; press sets frame opacity to .72, disabled to .42. Contextual icon and language buttons adjust padding and width rather than replacing the shared template. Toolbar operation icons use consistent native Path outlines rather than text glyphs.

### Inputs / Fields

Text boxes use field fill, ink text/caret, selected text-selection brush, line border, and radius 10. Export fields use 8 or 9 padding. Keyboard focus changes the border to accent at thickness 2. Disabled text boxes use .45 opacity. Combo boxes use a matching rounded frame, minimum height 40, vector chevron, explicit keyboard focus ring, and near-opaque popover with 4 padding and 280 maximum scroll height. Highlighted options use selected; selected options use hover. Checkbox checks are vector paths in accent with a 2-thick focus border.

### Cards / Containers

GlassPanel supplies shell-base fill, glass-edge border, and radius 20. Panels use the surrounding ambient canvas to establish depth rather than shadows. Page items use a 12-radius frame: hover fills with hover; selection adds selected fill and a 2-thick accent border; keyboard focus preserves an accent edge. Page metadata stays outside the white paper. Inspector notices use field fill and quiet line borders.

### Dialogs, menus, and feedback

In-app confirmation and help dialogs use popover above the overlay, radius 16, 30 padding, a 470 width, and scrolling text capped at 330 with a 22 line height. Busy feedback uses a 420-wide panel with 28 padding, an 8-high progress bar, and cancel action. Export uses the same controls in a separate native owner window. Validation uses error-ink and polite live feedback. Tooltips use popover, ink, glass-edge, and 10 horizontal / 7 vertical padding. Native file pickers remain OS-owned surfaces.

### Preview and scrolling

Preview uses theme-aware header and footer around a white document frame without recoloring the page raster. Source text trims with ellipsis; metadata and close action remain native text controls. Preserve fit-to-window behavior and keyboard closing. Custom scrollbars use slim rounded line-colored thumbs; orientation-aware templates bind Track value/viewport and provide page-decrease/page-increase RepeatButtons so pointer paging and dragging remain functional.

## Do's and Don'ts

### Do:
- Do reuse DynamicResource theme brushes and shared control templates.
- Do preserve the original p. mark, white document fidelity, both languages, and visible keyboard focus.
- Do keep native PDF composition geometry and document safety confirmations.
- Do retain both theme palettes and record accessibility limits honestly.

### Don't:
- Don't transplant monitoring navigation, metrics, status colors, or mobile layouts from API Sentinel.
- Don't tint the document raster or replace the original mark to match an accent.
- Don't describe alpha gradients as OS Acrylic, backdrop blur, or proven high-contrast accessibility.
- Don't treat screenshots, successful builds, or this document as independent user acceptance.
