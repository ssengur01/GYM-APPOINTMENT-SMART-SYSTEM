# Holiday Calendar View - Styling Guide

## Overview

This document describes the CSS styling system for the Holiday Calendar View feature. The styling follows a modern, responsive design approach with smooth animations and clear visual hierarchy.

## Color Scheme

### Primary Colors
- **Blue (#2196F3)**: Today indicator, active states, primary actions
- **Red (#f44336)**: Regular holidays, weekends, danger actions
- **Orange (#ff9800)**: Official holidays (clickable for appointments)

### Background Colors
- **White (#ffffff)**: Default calendar day background
- **Light Gray (#f9f9f9)**: Navigation and filter bar backgrounds
- **Red Tint (#ffebee)**: Regular holiday background
- **Orange Tint (#fff3e0)**: Official holiday background

### Border Colors
- **Light Gray (#e0e0e0)**: Default borders
- **Blue (#2196F3)**: Today indicator border
- **Red (#f44336)**: Regular holiday border
- **Orange (#ff9800)**: Official holiday border

## Component Styling

### 1. HolidayCalendarView

**Grid Layout**: 7 columns (days) × 4-6 rows (weeks)

**Key Classes**:
- `.calendar-day`: Base calendar cell
- `.calendar-day.today`: Today's date with blue border
- `.calendar-day.holiday`: Regular holiday with red background
- `.calendar-day.official-holiday`: Official holiday with orange background
- `.calendar-day.weekend`: Weekend days with red text
- `.calendar-day.other-month`: Days from adjacent months (grayed out)

**Special Features**:
- Rounded corners on calendar container
- Hover effects with scale transform and shadow
- Official holidays show a 📅 emoji indicator
- Smooth transitions on all interactive elements

### 2. HolidayContextMenu

**Features**:
- Fixed positioning with z-index 1000
- Fade-in animation on open
- Hover effects with left padding shift
- Danger items (delete) in red
- Dot indicators on hover

**Animation**:
```css
@keyframes contextMenuFadeIn {
  from: opacity 0, scale 0.95
  to: opacity 1, scale 1
}
```

### 3. HolidayFilterBar

**Features**:
- Gradient background
- Active state with blue gradient
- Badge counters for each filter type
- Smooth hover transitions
- Gradient overlay on hover

**Button States**:
- Default: White background, gray border
- Hover: Light gray background, lifted shadow
- Active: Blue gradient background, white text

### 4. MonthNavigator

**Features**:
- Centered layout with navigation buttons
- Today button with blue gradient
- Directional hover effects (prev/next buttons)
- Month display with shadow

**Button Behaviors**:
- Prev button: Shifts left on hover
- Next button: Shifts right on hover
- Today button: Lifts up on hover
- Disabled state: Grayed out, no interactions

### 5. Holidays Page

**Features**:
- Gradient background (top to bottom)
- Page header with emoji icon
- Loading spinner animation
- Fade-in animation for calendar
- Border separator under header

## Responsive Design

### Breakpoints

#### Tablet (≤768px)
- Reduced padding and font sizes
- Smaller calendar cells (80px min-height)
- Adjusted button sizes
- Smaller emoji indicators

#### Mobile (≤480px)
- Minimal padding (4-8px)
- Smallest calendar cells (60px min-height)
- Single-line holiday descriptions
- Full-width filter buttons
- Stacked navigation layout
- Disabled transform effects for performance

### Mobile Optimizations
- Removed hover transforms on mobile
- Simplified animations
- Touch-friendly button sizes
- Vertical layout for filters
- Reduced visual complexity

## Accessibility

### Color Contrast
- All text meets WCAG AA standards
- Clear visual distinction between states
- Multiple indicators (color + border + icon)

### Interactive Elements
- Minimum 40px touch targets
- Clear focus states
- Keyboard navigation support
- Screen reader friendly

### Visual Feedback
- Hover states on all clickable elements
- Active states for pressed buttons
- Loading indicators for async operations
- Toast notifications for actions

## Animation Guidelines

### Timing
- Fast transitions: 0.15s (context menu)
- Standard transitions: 0.2s (buttons, hover)
- Slow transitions: 0.3s (page load)

### Easing
- `ease-out`: For appearing elements
- `ease`: For state changes
- `linear`: For continuous animations (spinner)

### Performance
- Use `transform` instead of position changes
- Use `opacity` for fade effects
- Disable complex animations on mobile
- Use `will-change` sparingly

## Best Practices

### CSS Organization
1. Component base styles
2. State modifiers (.today, .holiday, etc.)
3. Responsive breakpoints
4. Animations and keyframes

### Naming Conventions
- BEM-like structure: `.component-element-modifier`
- Semantic class names
- Avoid overly specific selectors

### Browser Support
- Modern browsers (Chrome, Firefox, Safari, Edge)
- CSS Grid and Flexbox
- CSS Custom Properties (variables)
- CSS Animations

## Future Enhancements

### Potential Improvements
- Dark mode support
- Custom color themes
- Print stylesheet
- High contrast mode
- Reduced motion support

### Performance
- CSS containment for calendar cells
- Virtual scrolling for large date ranges
- Lazy loading for off-screen elements

## Testing Checklist

- [ ] Calendar renders correctly on all screen sizes
- [ ] Colors are distinct and accessible
- [ ] Hover effects work smoothly
- [ ] Animations don't cause jank
- [ ] Touch targets are adequate on mobile
- [ ] Context menu positions correctly
- [ ] Filter buttons show active state
- [ ] Today indicator is visible
- [ ] Holiday colors are correct
- [ ] Responsive breakpoints work

## Maintenance Notes

When updating styles:
1. Test on all breakpoints
2. Verify color contrast
3. Check animation performance
4. Update this documentation
5. Test on real devices
