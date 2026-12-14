# Architecture decisions — 2.0.1

## Conversion safety
The converter is deliberately conservative. It changes a token only when the classifier positively identifies it as Uzbek. Unknown and ambiguous tokens remain untouched. A full Uzbek lexical resource and reviewed multilingual exception lists are required before enabling aggressive background conversion.

## Modules
1. Core conversion engine: deterministic orthographic rules and change records.
2. Language recognition: pluggable classifier, local lexicons, confidence threshold, protected spans.
3. Windows integration: keyboard hook, active-layout detection, clipboard monitoring, undo and preview UI.
4. Documents: package-level OOXML edits, preserving unrelated XML parts; LibreOffice/Office export adapters.
5. Presentation: WPF shell, themes, mascot animations, settings and clipboard history.
6. Packaging: signed installer, per-user startup option, clean uninstall.

## Important limitations of milestone 1
- The current lexicon is a small test seed, not a production language database.
- No global keyboard hook or clipboard watcher is implemented yet.
- The file picker is a UI placeholder; no document is modified.
- PDF export and Office/LibreOffice automation are not implemented yet.
- The current desktop shell is a functional scaffold, not the final visual design.
