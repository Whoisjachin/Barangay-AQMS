# Dashboard Visual Layout Guide

## Expected Dashboard Appearance

```
┌─────────────────────────────────────────────────────────────────────────────┐
│  Barangay AQMS — Cedulawan  [Menu]                    [Cedulawan] [Logout]  │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                               │
│  DASHBOARD (page title set by NavigationHandler)                             │
│                                                                               │
│  ┌──────────────────────────┐  ┌──────────────────────────┐                 │
│  │ TOTAL RESIDENTS          │  │ PENDING APPOINTMENTS     │                 │
│  │                          │  │                          │                 │
│  │         1,247            │  │            23            │                 │
│  │                          │  │                          │                 │
│  │       (Blue Accent)      │  │      (Teal Accent)       │                 │
│  └──────────────────────────┘  └──────────────────────────┘                 │
│                                                                               │
│  ┌──────────────────────────┐  ┌──────────────────────────┐                 │
│  │ QUEUE TODAY              │  │ COMPLETED TODAY          │                 │
│  │                          │  │                          │                 │
│  │           156            │  │           89             │                 │
│  │                          │  │                          │                 │
│  │      (Gold Accent)       │  │      (Teal Accent)       │                 │
│  └──────────────────────────┘  └──────────────────────────┘                 │
│                                                                               │
│  RECENT ACTIVITY                                                             │
│  ┌────────────────────────────────────────────────────────────────────────┐ │
│  │ Activity Type │ Description                        │ Time             │ │
│  ├───────────────┼───────────────────────────────────┼──────────────────┤ │
│  │ Residents     │ Total residents: 1,247            │ 02:30 PM         │ │
│  ├───────────────┼───────────────────────────────────┼──────────────────┤ │
│  │ Appointments  │ 23 pending appointments           │ 02:25 PM         │ │
│  ├───────────────┼───────────────────────────────────┼──────────────────┤ │
│  │ Queue         │ 156 served today                  │ 02:20 PM         │ │
│  ├───────────────┼───────────────────────────────────┼──────────────────┤ │
│  │ Transactions  │ 89 released today                 │ 02:15 PM         │ │
│  └────────────────────────────────────────────────────────────────────────┘ │
│                                                                               │
│  (Scrollable area - more recent activity below)                              │
│                                                                               │
└─────────────────────────────────────────────────────────────────────────────┘
```

## Layout Proportions

```
Screen Width: 1200px (typical resolution)
Screen Height: 900px

Sidebar: 260px wide (collapsed: 70px)
Content Area: 940px wide

Top Header: 60px
Sidebar Navigation: 40px

Available Dashboard Space: 940px × 800px

Dashboard Distribution:
├─ Stat Cards: 200px height
│  ├─ Top padding: 20px
│  ├─ 2 rows × 80px each: 160px
│  └─ Row spacing: 20px
│
├─ Activity Header: 50px
│
└─ Recent Activity Grid: 550px (fills remaining space)
   └─ Scrollable area for additional rows
```

## Color Reference

### Stat Cards

| Card                  | Color        | Hex Code | RGB Value      |
|:---------------------|:------------|:---------|:--------------|
| Total Residents       | Blue        | #3498DB  | (52, 152, 219) |
| Pending Appointments  | Teal        | #2DD4BF  | (45, 212, 191)|
| Queue Today          | Gold        | #EAB308  | (234, 179, 8) |
| Completed Today      | Teal        | #2DD4BF  | (45, 212, 191)|

### Theme Colors

| Element              | Color        | Hex Code | Usage          |
|:---------------------|:------------|:---------|:--------------|
| Background           | Light Gray  | #F8FAFD  | Dashboard bg   |
| Card Background      | White       | #FFFFFF  | Card & panel bg|
| Primary Text         | Navy        | #1B293B  | Headers, titles|
| Secondary Text       | Gray        | #64748B  | Subtitles      |
| Grid Header          | Light Gray  | #F8FAFD  | DataGrid header|
| Grid Rows (Alt)      | Off-white   | #FAFAFC  | DataGrid rows  |
| Selection            | Light Blue  | #C8DCF0  | Selected rows  |
| Borders              | Light Gray  | #E0E7FF  | Dividers       |

## Card Components

### Stat Card (Each: ~330px × 160px)

```
┌─────────────────────────────┐
│ TOTAL RESIDENTS             │ ← Title: 9px gray
│                             │
│        1,247                │ ← Value: 36px bold blue
│                             │
│                             │ ← Space
└─────────────────────────────┘
```

### Recent Activity DataGridView

```
┌──────────────┬──────────────────────────────────┬────────────────┐
│Activity Type │Description                       │Time            │
├──────────────┼──────────────────────────────────┼────────────────┤
│ Residents    │ Total residents: 1,247           │ 02:30 PM       │ ← 35px tall
├──────────────┼──────────────────────────────────┼────────────────┤
│ Appointments │ 23 pending appointments          │ 02:25 PM       │ ← Row alternates
├──────────────┼──────────────────────────────────┼────────────────┤
│ Queue        │ 156 served today                 │ 02:20 PM       │ ← Slightly gray bg
└──────────────┴──────────────────────────────────┴────────────────┘
  Fixed 120px    Auto-fill remaining space        Fixed 150px
```

## Spacing Measurements

```
External Padding
├─ Top: 20px
├─ Left: 20px
├─ Right: 20px
└─ Bottom: 20px (+ scroll area)

Card Grid Spacing
├─ Horizontal gap between columns: 10px
└─ Vertical gap between rows: 10px

Card Internal Padding
├─ Content padding: 16px
└─ Element spacing: varies

DataGridView Row Height: 35px
DataGridView Header Height: ~30px
```

## Responsive Breakpoints

| Screen Width | Layout |
|:-----------|:-------|
| < 800px    | Single column (cards stack vertically) |
| 800-1200px | 2x2 grid (current) |
| > 1200px   | 2x2 grid (cards don't exceed 400px) |

## Performance Metrics

- **Initial Load**: < 500ms
- **Auto-Refresh**: Every 60 seconds
- **Scroll Performance**: 60 FPS
- **Memory Usage**: ~15-20MB
- **Update Time**: < 100ms

## Browser/OS Support

- Windows 10/11: ✅ Full support
- .NET 9 Framework: ✅ Required
- Visual Styles: ✅ Required
- Font: Segoe UI (fallback: Arial)
- DPI Scaling: ✅ AutoScaleDpi enabled

---

**Dashboard Layout v3.0 | Design Complete | Ready for Deployment**
