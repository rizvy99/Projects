---
name: "ShopSphere Commerce"
description: "A crisp, structured retail and operations design system pairing deep cobalt blue with clean tonal surfaces and tabular clarity."
---

## Overview

ShopSphere Commerce is built for two connected worlds: an inviting, trustworthy customer storefront and a high-clarity operations console for Admin and Staff teams. The aesthetic is **Corporate / Modern** with editorial restraint—generous white space, crisp 1px structural borders, and subtle tonal surface layering keep product photography, pricing, and inventory metrics immediately scannable.

## Colors

The palette anchors on a deep cobalt primary (`#00288E` in light mode) that conveys reliability and precision across checkout buttons, active navigation states, and key metrics. Neutral surfaces step cleanly from pure white cards (`surface-container-lowest`) over a cool alabaster canvas (`surface`) to soft slate-tinted containers (`surface-container-low`). Semantic status colors (`success`, `warning`, `error`) are reserved strictly for order, payment, delivery, and stock-level states.

```yaml
colors:
  success: "#15803D"
  on-success: "#FFFFFF"
  success-container: "#DCFCE7"
  on-success-container: "#14532D"
  warning: "#B45309"
  on-warning: "#FFFFFF"
  warning-container: "#FEF3C7"
  on-warning-container: "#78350F"
  light:
    primary: "#00288E"
    on-primary: "#FFFFFF"
    primary-container: "#1E40AF"
    on-primary-container: "#FFFFFF"
    secondary: "#525C87"
    on-secondary: "#FFFFFF"
    secondary-container: "#C3CCFE"
    on-secondary-container: "#1E274A"
    tertiary: "#A23F13"
    on-tertiary: "#FFFFFF"
    tertiary-container: "#FFDBCE"
    on-tertiary-container: "#380D00"
    error: "#BA1A1A"
    on-error: "#FFFFFF"
    error-container: "#FFDAD6"
    on-error-container: "#93000A"
    background: "#FBF8FF"
    on-background: "#1A1B22"
    surface: "#FBF8FF"
    surface-dim: "#DAD9E3"
    surface-bright: "#FBF8FF"
    surface-container-lowest: "#FFFFFF"
    surface-container-low: "#F4F2FC"
    surface-container: "#EEEDF7"
    surface-container-high: "#E8E7F1"
    surface-container-highest: "#E3E1EB"
    on-surface: "#1A1B22"
    surface-variant: "#E1E1F2"
    on-surface-variant: "#444653"
    outline: "#757684"
    outline-variant: "#C4C5D5"
    inverse-surface: "#2F3037"
    inverse-on-surface: "#F1F0FA"
    inverse-primary: "#B8C4FF"
  dark:
    primary: "#B8C4FF"
    on-primary: "#002584"
    primary-container: "#1E40AF"
    on-primary-container: "#DDE1FF"
    secondary: "#BBC4F6"
    on-secondary: "#242E56"
    secondary-container: "#3B446E"
    on-secondary-container: "#DDE1FF"
    tertiary: "#FFB59A"
    on-tertiary: "#5A1B00"
    tertiary-container: "#872D00"
    on-tertiary-container: "#FFDBCE"
    error: "#FFB4AB"
    on-error: "#690005"
    error-container: "#93000A"
    on-error-container: "#FFDAD6"
    background: "#12131A"
    on-background: "#E3E1EB"
    surface: "#12131A"
    surface-dim: "#12131A"
    surface-bright: "#383940"
    surface-container-lowest: "#0D0E14"
    surface-container-low: "#1A1B22"
    surface-container: "#1E1F26"
    surface-container-high: "#282A31"
    surface-container-highest: "#33343C"
    on-surface: "#E3E1EB"
    surface-variant: "#444653"
    on-surface-variant: "#C4C5D5"
    outline: "#8E909F"
    outline-variant: "#444653"
    inverse-surface: "#E3E1EB"
    inverse-on-surface: "#2F3037"
    inverse-primary: "#3755C3"
```

## Typography

**Alata** brings geometric clarity and modern retail confidence to display and section headings. **Instrument Sans** handles all interface copy, product descriptions, form labels, and table cells with crisp legibility. **Red Hat Mono** formats SKUs, order numbers, tracking references, and API/transaction IDs.

```yaml
typography:
  display-lg:
    fontFamily: "Alata"
    fontSize: 44px
    fontWeight: 400
    lineHeight: 52px
    letterSpacing: -0.5px
  display-lg-mobile:
    fontFamily: "Alata"
    fontSize: 32px
    fontWeight: 400
    lineHeight: 40px
    letterSpacing: -0.25px
  headline-lg:
    fontFamily: "Alata"
    fontSize: 32px
    fontWeight: 400
    lineHeight: 40px
    letterSpacing: -0.25px
  headline-md:
    fontFamily: "Alata"
    fontSize: 24px
    fontWeight: 400
    lineHeight: 32px
    letterSpacing: 0px
  headline-sm:
    fontFamily: "Alata"
    fontSize: 20px
    fontWeight: 400
    lineHeight: 28px
    letterSpacing: 0px
  title-lg:
    fontFamily: "Instrument Sans"
    fontSize: 18px
    fontWeight: 600
    lineHeight: 26px
    letterSpacing: 0px
  title-md:
    fontFamily: "Instrument Sans"
    fontSize: 16px
    fontWeight: 600
    lineHeight: 24px
    letterSpacing: 0px
  body-lg:
    fontFamily: "Instrument Sans"
    fontSize: 16px
    fontWeight: 400
    lineHeight: 24px
    letterSpacing: 0px
  body-md:
    fontFamily: "Instrument Sans"
    fontSize: 14px
    fontWeight: 400
    lineHeight: 20px
    letterSpacing: 0px
  body-sm:
    fontFamily: "Instrument Sans"
    fontSize: 12px
    fontWeight: 400
    lineHeight: 16px
    letterSpacing: 0.1px
  label-lg:
    fontFamily: "Instrument Sans"
    fontSize: 14px
    fontWeight: 600
    lineHeight: 20px
    letterSpacing: 0.1px
  label-md:
    fontFamily: "Instrument Sans"
    fontSize: 12px
    fontWeight: 600
    lineHeight: 16px
    letterSpacing: 0.2px
  label-sm:
    fontFamily: "Instrument Sans"
    fontSize: 12px
    fontWeight: 600
    lineHeight: 16px
    letterSpacing: 0.3px
  mono-md:
    fontFamily: "Red Hat Mono"
    fontSize: 13px
    fontWeight: 500
    lineHeight: 20px
    letterSpacing: 0px
  mono-sm:
    fontFamily: "Red Hat Mono"
    fontSize: 12px
    fontWeight: 400
    lineHeight: 16px
    letterSpacing: 0px
```

## Layout & Spacing

Desktop storefront pages center inside a `1280px` max-width container with `24px` horizontal page margins and a 12-column CSS Grid (`16px` or `24px` gutters). Admin and Staff screens pair a fixed-width `240px` left sidebar with a fluid main workspace (`min-h-screen`), collapsing the sidebar into a mobile drawer below `1024px`. Every spacing value derives from a `4px` / `8px` grid.

```yaml
spacing:
  gutter-xs: 4px
  gutter-sm: 8px
  gutter-md: 16px
  gutter-lg: 24px
  gutter-xl: 32px
  section: 48px
  page-margin: 24px
```

## Elevation & Depth

Hierarchy relies on **tonal layers** and **low-contrast outlines** (`1px` `outline-variant`) rather than heavy drop shadows. Primary cards sit on `surface-container-lowest` (`#FFFFFF`) against `surface` (`#FBF8FF`) or `surface-container-low` (`#F4F2FC`) with a crisp `1px` border. Modals and dropdown menus use a soft, diffused ambient shadow only when floating over content. Glassmorphism and backdrop-blur are avoided so dense tables and pricing remain razor sharp.

## Shapes

Corner radii balance approachability with operational precision: interactive buttons, inputs, and table containers use `8px` (`DEFAULT`) or `12px` (`md`), product cards use `12px` (`md`), and status badges/pills use `full` (`9999px`) or `sm` (`4px`).

```yaml
rounded:
  sm: 4px
  DEFAULT: 8px
  md: 12px
  lg: 16px
  xl: 24px
  full: 9999px
```

## Motion & Micro-interaction

Transitions are crisp and purposeful: button hover states, border highlights, and table row hovers complete in `120ms`, while drawers, modals, and toast alerts enter over `220ms` with an ease-out deceleration curve. Nothing loops or bounces.

```yaml
motion:
  state-change:
    duration: 120ms
    delay: 0ms
    timingFunction: ease-out
  surface-enter:
    duration: 220ms
    delay: 0ms
    timingFunction: cubic-bezier(0.2, 0, 0, 1)
  surface-exit:
    duration: 150ms
    delay: 0ms
    timingFunction: cubic-bezier(0.3, 0, 1, 1)
```

## Voice & Content Strategy

- **Tone of voice:** Clear, helpful, and direct. Storefront copy is welcoming without hype; Admin/Staff copy is factual and action-oriented.
- **Capitalisation:** Sentence case for headings, form labels, navigation links, and buttons; uppercase only for compact monospaced SKU/status tags where needed.
- **Button labels:** Verb + outcome (`Add to Cart`, `Proceed to Checkout`, `Confirm Demo Payment`, `Adjust Stock`, `Schedule Delivery`). Never generic `Submit` or `OK`.
- **Numbers & Currency:** Use Bangladeshi taka (`৳`) with whole-taka amounts and `tabular-nums` on all prices, totals, quantities, and metrics. Dates use `Dec 26, 2026, 2:30 PM` format so pickup/delivery timestamps are unambiguous.
- **Demo/Sandbox clarity:** Clearly label the payment step as a Demo / Sandbox payment flow with no real card entry.

## Page references

The page-specific design references live in the page folders beside this file. Each page folder contains a code.html implementation reference and, where available, a screen.png design preview. Use these alongside the palette, typography, spacing, and component guidance above.
