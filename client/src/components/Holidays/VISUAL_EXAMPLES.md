# Holiday Calendar View - Visual Examples

## Calendar Day States

### 1. Normal Day
```
┌─────────────┐
│ 15          │
│             │
│             │
└─────────────┘
```
- White background
- Gray text
- Subtle hover effect

### 2. Today
```
┌═════════════┐ ← Blue border (2px)
║ 28          ║ ← Blue text, bold
║             ║
║             ║
└═════════════┘
```
- Blue border (#2196F3)
- Blue text, bold
- Glow shadow effect

### 3. Regular Holiday
```
┌─────────────┐
│ 1           │ ← Red text, bold
│             │
│ Yılbaşı     │ ← Description
└─────────────┘
```
- Red background (#ffebee)
- Red border (#f44336)
- Red text
- Cannot create appointments

### 4. Official Holiday
```
┌─────────────┐
│ 10          │ ← Orange text, bold
│             │
│ Ramazan     │ ← Description
│         📅  │ ← Calendar icon
└─────────────┘
```
- Orange background (#fff3e0)
- Orange border (#ff9800)
- Orange text
- Calendar emoji indicator
- Clickable for appointments

### 5. Today + Holiday
```
┌═════════════┐ ← Blue border (today)
║ 1           ║ ← Red text (holiday)
║             ║
║ Yılbaşı     ║
└═════════════┘
```
- Combines both styles
- Blue border takes precedence
- Red background from holiday

### 6. Other Month Day
```
┌─────────────┐
│ 30          │ ← Grayed out (40% opacity)
│             │
│             │
└─────────────┘
```
- Grayed out (opacity: 0.4)
- No hover effect
- Not clickable

## Context Menu

```
┌──────────────────────────┐
│ • Tatil Günü Olarak      │ ← Hover: blue dot
│   İşaretle               │
├──────────────────────────┤
│ • Resmi Tatil Olarak     │
│   İşaretle               │
├──────────────────────────┤
│ • Tatil İşaretini Kaldır │ ← Red text (danger)
└──────────────────────────┘
```
- White background
- Shadow and border
- Fade-in animation
- Hover: shift right, show dot

## Filter Bar

```
┌────────────────────────────────────────────────┐
│  [Tüm Tatiller (15)]  [Tatil Günleri (8)]     │
│  [Resmi Tatiller (7)]                          │
└────────────────────────────────────────────────┘
```

Active state:
```
┌────────────────────────────────────────────────┐
│  ■ Tüm Tatiller (15) ■  [Tatil Günleri (8)]   │
│  [Resmi Tatiller (7)]                          │
└────────────────────────────────────────────────┘
```
- Active: Blue gradient background
- Inactive: White background
- Badge counters for each type

## Month Navigator

```
┌──────────────────────────────────────────────┐
│  [◄]  [Kasım 2024]  [►]  [Bugüne Dön]       │
└──────────────────────────────────────────────┘
```
- Prev/Next: Arrow buttons
- Month display: Centered, bold
- Today button: Blue gradient

## Full Calendar Layout

```
┌────────────────────────────────────────────────────────┐
│ 📅 Tatil Günleri                                       │
├────────────────────────────────────────────────────────┤
│                                                         │
│  [◄]  [Kasım 2024]  [►]  [Bugüne Dön]                 │
│                                                         │
│  [Tüm Tatiller (15)]  [Tatil Günleri (8)]             │
│  [Resmi Tatiller (7)]                                  │
│                                                         │
├────────────────────────────────────────────────────────┤
│ Paz │ Pzt │ Sal │ Çar │ Per │ Cum │ Cmt │
├─────┼─────┼─────┼─────┼─────┼─────┼─────┤
│  27 │  28 │  29 │  30 │  31 │   1 │   2 │
├─────┼─────┼─────┼─────┼─────┼─────┼─────┤
│   3 │   4 │   5 │   6 │   7 │   8 │   9 │
├─────┼─────┼─────┼─────┼─────┼─────┼─────┤
│  10 │  11 │  12 │  13 │  14 │  15 │  16 │
├─────┼─────┼─────┼─────┼─────┼─────┼─────┤
│  17 │  18 │  19 │  20 │  21 │  22 │  23 │
├─────┼─────┼─────┼─────┼─────┼─────┼─────┤
│  24 │  25 │  26 │  27 │ ═28═│  29 │  30 │ ← Today
└─────┴─────┴─────┴─────┴─────┴─────┴─────┘
```

## Color Reference

### Holiday Types
- **Regular Holiday**: 🔴 Red (#ffebee background, #f44336 border)
- **Official Holiday**: 🟠 Orange (#fff3e0 background, #ff9800 border)
- **Today**: 🔵 Blue (#2196F3 border)

### Interactive States
- **Hover**: Slight scale up, shadow
- **Active**: Pressed down effect
- **Disabled**: 50% opacity, no interaction

## Responsive Behavior

### Desktop (>768px)
- Full calendar grid
- All hover effects
- Large touch targets
- Detailed descriptions

### Tablet (≤768px)
- Slightly smaller cells
- Reduced padding
- Maintained hover effects
- Abbreviated descriptions

### Mobile (≤480px)
- Compact cells
- Minimal padding
- No transform effects
- Single-line descriptions
- Vertical filter layout
- Full-width buttons

## Animation Examples

### Context Menu Open
```
Frame 1: opacity: 0, scale: 0.95
Frame 2: opacity: 0.5, scale: 0.97
Frame 3: opacity: 1, scale: 1
Duration: 150ms
```

### Button Hover
```
Frame 1: translateY(0)
Frame 2: translateY(-1px), shadow appears
Duration: 200ms
```

### Calendar Load
```
Frame 1: opacity: 0, translateY(10px)
Frame 2: opacity: 0.5, translateY(5px)
Frame 3: opacity: 1, translateY(0)
Duration: 300ms
```

## Accessibility Features

### Visual Indicators
- ✅ Color coding (red/orange)
- ✅ Border styling
- ✅ Icon indicators (📅)
- ✅ Text labels

### Interactive Feedback
- ✅ Hover states
- ✅ Active states
- ✅ Focus outlines
- ✅ Loading spinners

### Screen Reader Support
- ✅ Semantic HTML
- ✅ ARIA labels
- ✅ Descriptive text
- ✅ Status messages
