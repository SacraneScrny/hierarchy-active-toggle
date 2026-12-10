# Hierarchy Active Toggle

Per-row `ActiveSelf` checkboxes right after the GameObject name in the Hierarchy window.
Click a checkbox to invert the GameObject's active state (with Undo support).

## Hotkey

`Alt+A` toggles the GameObject under the cursor in the Hierarchy window
(regardless of selection), or the selected GameObject when the mouse is elsewhere.
Rebindable via Edit > Shortcuts > Hierarchy Active Toggle.

## Compatibility

| Unity version | Hierarchy | Backend |
|---|---|---|
| 6000.6+ (Unity 6.6+) | New (UI Toolkit, default) | `Unity.Hierarchy` `BindViewItem` + `Toggle` in `LeftCustomContainer` (right after name) |
| 6000.5+ (incl. 6000.6 legacy opt-in) | Legacy | `hierarchyWindowItemByEntityIdOnGUI` |
| 2021.3 – 6000.4 | Legacy | `hierarchyWindowItemOnGUI` (`instanceID`) |

No configuration needed — the right backend is picked at compile time.

## Install

**From git:** Package Manager → `+` → Add package from git URL:

```
https://github.com/SacraneScrny/hierarchy-active-toggle.git
```

**Embedded:** copy this folder into your project's `Packages/` directory.

## Notes

- New Hierarchy: clicks on the checkbox don't propagate to the row, so double-clicking a checkbox never triggers rename mode and never changes selection.
- Checkbox state refreshes when `activeSelf` is changed elsewhere (Inspector, Undo, code).
- Minimum Unity version: 2021.3.

## License

MIT © sackrany. See [LICENSE.md](LICENSE.md).
