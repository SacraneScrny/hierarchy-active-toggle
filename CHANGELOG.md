# Changelog

## [1.2.1] - 2026-12-10
### Changed
- UI Toolkit toggle: base opacity 0.45, full opacity on hover; tab-sized gap (16px) between name and checkbox (all backends).

## [1.2.0] - 2026-12-10
### Changed
- Checkbox position: now right after the GameObject name (follows indent + name length) instead of the far-left edge. New Hierarchy uses `LeftCustomContainer`, legacy IMGUI draws after measured label width. Applies to all Unity versions.

## [1.1.1] - 2026-12-10
### Fixed
- Unity 6.6 (6000.6) support: `CS0117: 'HoverTracker' does not contain a definition for 'UpdateLegacyHover'` — legacy hover tracking is now available in all builds, since 6000.6 subscribes to both the UI Toolkit backend and the legacy `hierarchyWindowItemByEntityIdOnGUI` backend.

## [1.1.0] - 2026-11-22
### Added
- `Alt+A` hotkey (rebindable via Edit > Shortcuts): toggles the GameObject under the cursor in the Hierarchy window, or the selected GameObject when the mouse is elsewhere.
- Code split by responsibility: `ActiveStateService`, `HoverTracker`, `HierarchyActiveCheckboxes`, `ToggleActiveHotkey`.

## [1.0.0] - 2026-11-22

### Added
- Per-row `ActiveSelf` checkbox at the left edge of the Hierarchy window.
- New UI Toolkit Hierarchy backend (Unity 6000.6+): `Toggle` inserted at row index 0, click propagation stopped (no rename on double-click), state refresh on `hierarchyChanged` / `undoRedoPerformed`.
- Legacy IMGUI Hierarchy backends: `EntityId` (Unity 6000.5+) and `instanceID` (older Unity).
- UPM packaging: `package.json`, Editor asmdef, namespaced code (`Sackrany.HierarchyActiveToggle`).
