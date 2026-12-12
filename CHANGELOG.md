# Changelog

All notable changes to kofrenot are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). Versions follow kofrenot's own `MAJOR.MINOR` scheme ([docs/GOAL.md](docs/GOAL.md#versioning)), not Semantic Versioning. Planned versions: [ROADMAP.md](ROADMAP.md).

It covers kofrenot on Windows and on Android; versions before 0.9 ran on Windows only. From 0.10, each entry is under the app it changes: **Windows**, **Android**, or **Both**.

## [Unreleased]

## [0.18] - 2026-12-12

*Sheets: typed grids that text is imported into, and an Android app much closer to Windows.*

> ⚠ **Vault format 13** (for sheets). Consequences:
> - Each vault asks once, when it opens, to be upgraded; until you agree, this kofrenot does not use it.
> - Once upgraded, **kofrenot 0.17 and 0.16 still open and change it, on Windows and Android**: they show a sheet as a node of an unknown type, without its grid. **kofrenot 0.15 opens it read only; 0.14 and older no longer open it.** Update kofrenot on all your devices, and ask the members of a shared vault to update theirs, before upgrading.
> - There is no way back.

### Added
- **Windows**
  - **Sheets**: a new node type holding a grid of typed columns (text, number, date, checkbox, web address), edited in its details, each save a new version, with history and conflicts as notes; a web address opened from its cell ([README](README.md#sheets)).
  - **Text imported into a sheet**, from the clipboard (**Ctrl+V** on the grid) or a CSV, TSV or text file, after a preview: separator and column names guessed and changeable, each column sent to the sheet's column of its name, a new one or nowhere, the kind of each new column, the values that do not fit marked ([README](README.md#sheets)).
- **Android**
  - **Sheets** shown as a table, read only; a tap opens a web address ([README](README.md#sheets)).
  - **Several proposals** while typing, as on Windows: up to 5 listed under the search box, the one **Enter** accepts in bold (also in grey after the text); a tap accepts any ([README](README.md#on-android)).
  - **+ Link** beside a node's *Links*: a box typed after the node's name, as the Link box on Windows (`relates to Frank Herbert`, `written by Frank Herbert, Date 1965`), with labels, proposals and what **Enter** does under it; **Enter** shows the link's creation screen, a link there typed again updated with its qualifiers ([README](README.md#on-android)).
  - **Image viewer**: a tap on an image's thumbnail (a dataset's, or an image field's) shows it on the whole screen, downloaded first when not here; pinch or double tap to zoom, a finger to move it, **⋮** opens or shares it ([README](README.md#on-android)).
  - **Settings > Node types and Link types**: the open vault's types, read only, built-in ones first: a node type with its fields, a link type with its reverse, aliases and qualifiers; they are changed on Windows ([README](README.md#on-android)).
  - **Cards** for list views, as on Windows: **▦** on a list's bar shows its nodes in columns (two on most phones), each as tall as its content: a note's lines, or its unchecked items and how many are checked, a file's kind and size or its thumbnail, in the node's colour, the pinned ones first, then as arranged on Windows; a card's preview is read once it comes into view. Kept per view on the phone ([README](README.md#on-android)).
  - **The home fits the screen**, as on Windows: as many recent nodes as its height holds (no longer the 10 newest), in columns when it is wide: one on a phone held upright, two turned, three on a tablet; every pinned node still shows ([README](README.md#on-android)).
  - **Tabs reordered**: **⋮** of a view tab > *Move left* or *Move right*, as a tab dragged on Windows; Home stays first, the order is kept on the phone ([README](README.md#on-android)).
  - **Swipe between tabs**: a finger swiped left across the list goes to the next tab, right to the previous one, in the strip's order. The list follows the finger and, past a third of the screen or flicked, fades out as the next one slides and fades in; otherwise it slides back, and springs back where there is no tab. A query view's table scrolled sideways swipes once at its edge ([README](README.md#windows-and-android)).
  - **Switch vault from ☰**: *Switch to …* each other vault on the phone, under *Sync now*, with its sync dot, its pass phrase asked when not remembered ([README](README.md#on-android)).
  - **Query views as a table**, as on Windows: Name and the view's columns under a header that stays, each column as wide as its content (up to 200 dp), scrolled sideways when wider than the screen; a tap on a header sorts by it, again the other way, kept per view on the phone ([README](README.md#views)).

### Changed
- **Android**
  - **The vaults are in Settings > Vault**, under the open vault: a tap opens one, ✕ removes it from the phone, *Add from the server* adds another. **☰** on the home keeps the open vault, *Sync now*, the other vaults (to switch to one), *Vaults* (that topic) and *Settings* ([README](README.md#on-android)).
  - **Denser lists and node page**: node rows 40 dp high with smaller pictures, a tree indented less with a larger chevron to expand or collapse, field rows 32 dp high with their actions (map, link, open) on the line of their label, and narrower top bar icons, leaving the trail room for its first screens.

### Fixed
- **Android**
  - **What you type stays in sight** in the search box: its text scrolls with the caret, and its labels scroll within half the box, their last one in sight, instead of hiding the text.
  - **A long trail shows its last screen**: the trail at the top of a node's page scrolls to its right end, the node shown in sight.

## [0.17] - 2026-11-09

*Imports and query views: records from JSON files and other vaults added as nodes, queries shown as tables.*

> ⚠ **Vault format 12** (for mappings, which import a file's records as nodes, and query views). Consequences:
> - Each vault asks once, when it opens, to be upgraded; until you agree, this kofrenot does not use it.
> - Once upgraded, **kofrenot 0.16 still opens and changes it, on Windows and Android**: it shows a mapping as a node, without its definition, and a query view with no definition. **kofrenot 0.15 opens it read only; 0.14 and older no longer open it.** Update kofrenot on all your devices, and ask the members of a shared vault to update theirs, before upgrading.
> - There is no way back to format 11 ([Format](docs/ARCHITECTURE.md#format)).

### Added
- **Both**
  - **Server vaults shown by name** when added from the server: opening a server vault keeps its name in your account's data, sealed for your account's identity (the server sees neither the names nor their length), so another device lists it by name, after the account's pass phrase when it is not remembered there. A vault not opened since this version shows by its id until it is. kofrenot 0.16 and older ignore the names, but drop them when they change the account's pass phrase: each comes back at its vault's next opening ([README](README.md#vaults)).
  - **Queries through qualifiers**: qualifiers after a query's node keep only the links whose values match, as when searching links: `?book: read by Alice, Date 2026`, `?read by, Date 2026-01..2026-06` (through any node), `?read by Alice, Format` (any value); the qualifier's name is proposed after the **,** ([README](README.md#input-box)).
  - **Query views**: a view shows what a query with a link phrase finds (`?book: read by Alice, Date 2026`), by name, each row with **columns**: the nodes its links of a phrase lead to (*Dune* · *written by* *Frank Herbert*), a field of its node (*Published*), or a qualifier of the link found (*Date*). Its node is kept by id, so a rename changes nothing it finds. Windows shows a table, its columns resizable and sorted by a click on their header (kept per view on this computer), with Edit, Rename and Delete; Android lists its rows, the columns on a second line ([README](README.md#views)).
- **Windows**
  - **Save as a view…** at the right of the line under a query in the input box: the creation screen for a query view, its query filled; a query and its columns are chosen in a view's definition too, with proposals ([README](README.md#views)).
  - **Import from JSON**: **Imports**, beside Settings, lists the vault's mappings; each imports a `.json` file's records (an array of objects) as nodes of one of your types. A mapping names a node by the first of its name keys a record has (`title_fr`, else `title`), reads keys (`publisher.name` in nested objects) into fields, and links each name of a key to a node of another type, found by name or added (`authors` → *Person*, *written by*). Run again, it finds each record's node by its match field (an ISBN), else by its names, compared with the nodes' names and other-name fields (*Original title*): a book first imported in English is found and renamed in French. Nothing is written before the preview: new, updated (only what differs, never clearing a value nor removing a link), to check (same name, another ISBN: **Update**, **Add as new** or **Skip**), unchanged, not imported (no name, ambiguous, twice in the file), each new or updated one to untick, the values that do not fit listed. A sample file suggests the rules by name and shows its first records as they would be imported. A mapping is a node, synced, versioned and shared like a view ([README](README.md#imports)).
  - **Copy link types from another vault**: Settings > Link types > **Copy from…** lists another vault's link types, your own and the built-in ones given qualifiers, each ticked with its aliases and what copying does. They keep their ids, so a type copied again is updated, not added twice; an alias already here, or read by another link type here, is not added. The other vault is only read ([README](README.md#node-types-and-fields)).
  - **Import from another vault**: Imports > **From a vault…** runs a query on another of your vaults (`?Book:`, with completion), with each node's subtree by a link type if ticked, and imports what it finds through the import preview. A node keeps its id, so imported again it is updated (only what differs; a changed note or file as a new version), not added twice; one of the same name here is used as it is when nothing differs, else to check. Its types, colour, fields, images, latest note or file and links come with it; the node and link types missing here are copied; a link whose other node is not here is left out and counted. A mapping comes with its definition and the types it names; views are not imported. The other vault is only read; a server vault's notes, files and images not on this computer are downloaded on import; no new vault format ([README](README.md#imports)).
  - **Select all** and **Deselect all** in Settings > Node types and Link types > **Copy from…**: tick or untick every type copying would write ([README](README.md#node-types-and-fields)).

### Changed
- **Both**
  - **More colours**: red, orange and brown join the palette, now in rainbow order (red, orange, yellow, green, teal, blue, purple, pink, brown, grey). kofrenot 0.16 and older show a node given one of them with no colour.
- **Windows**
  - **An image field's buttons are icons**, kept together beside its thumbnail: choose a file, take an image dataset, paste, and apart, remove; each says what it does in its tooltip ([README](README.md#node-types-and-fields)).

### Fixed
- **Both**
  - **A longer link type is still proposed** once a shorter one is typed in full: `read` proposes *read by*, no longer nothing.
- **Windows**
  - kofrenot no longer crashes when Settings is closed while a vault is being moved to the server (or another server action finishes): its message opens over the main window.
  - **An image field's buttons no longer overlap** the next column of a node's fields: they wrap under the image when the column is narrow.

## [0.16] - 2026-11-07

*Qualifiers: links that hold fields of their own, typed, searched and queried as sentences.*

> ⚠ **Vault format 11** (for qualifiers, links added beside others, and phone number fields). Consequences:
> - Each vault asks once, when it opens, to be upgraded; until you agree, this kofrenot does not use it.
> - Once upgraded, **kofrenot 0.15 opens it read only, on Windows and Android**: it shows the links without their qualifiers, a phone number as plain text, and changes nothing. **kofrenot 0.14 and older no longer open it.** Update kofrenot on all your devices, and ask the members of a shared vault to update theirs, before upgrading.
> - There is no way back to format 10 ([Format](docs/ARCHITECTURE.md#format)).

### Added
- **Both**
  - **Qualifiers**: a link holds fields of its own, the context it needs: *Dune written by Frank Herbert · 1965*. Typed after the link in the input box (Windows) or the search box (Android): `Dune written by Frank Herbert, Date 1965, Source isfdb.org`, the qualifier's name proposed in grey after the **,** and made a label, as a link type is; a **,** not followed by a qualifier's name stays in the name (*Herbert, Frank*). The creation screen shows them to fill (Windows). The sentence again updates the link: a qualifier added, changed (*Date: 1965 → 1966*) or taken out (`, Date` with no value), all said before **Update**; read either way (*Frank Herbert wrote Dune, Date 1966*). A link's first qualifier shows after its other node, in its row and beside its name in a graph ([README](README.md#input-box)).
  - **Qualifiers edited as fields**: the chevron at the right of a link's row unfolds them (Windows), a tap on a link with qualifiers opens its sheet (Android): fill one, add one of the link's own, take one out (asked first), resolve a value set on two devices, list their history and restore one. A click on a line of a graph opens its link so (Windows) ([README](README.md#node-details)).
  - **Search links by their qualifiers**, offline, as a sentence: `written by, Date 1965` finds the links of that type with that value, `Frank Herbert wrote, Date 1960..1970` his books in that range, `, Source isfdb` any link with that value; each opens the node it leads to ([README](README.md#input-box)).
  - **Vague dates**: a date field takes only a month (`1965-08`, `08/1965`, *August 1965*) or a year (`1965`) when the day is not known, for a node's fields and a link's qualifiers; its calendar opens on its first day, and on Android the calendar sheet has *Type it: a month or a year…* ([README](README.md#node-types-and-fields)).
  - **Ranges** for dates and numbers, in a link's qualifiers and a node's fields: `Born 1900..1950`, `Date 1965-08..`, `Pages ..300` ([README](README.md#node-types-and-fields)).
  - **Queries** in the input box (Windows) or the search box (Android), starting with `?`, offline, adding nothing: `?person:` lists the nodes of a type (`?person: Frank` those matching), `?contained by Kitchen` the nodes linked so to a node, `?changed: this week`, `?added: 2025-08` or `?opened: today` the nodes by when, newest first, each with when; a type in front narrows the others (`?book: written by Frank Herbert`). Each word is proposed in grey as you type, and `?` alone lists every way to start one ([README](README.md#input-box)).
  - **Phone number fields**: a new kind of field, typed as people write it (`+33 6 12 34 56 78`, `(555) 123-4567`; `tel:` dropped). It calls the number: **↗** opens the app Windows uses for calls, a phone icon opens the phone's dialer, its number filled in ([README](README.md#node-types-and-fields)).
  - **25 more node type icons** (44 in all): doctor, genders, birthday cake, gift, bookmark, tool, chart, card, package, cook, pills, dog, flower, tree, car, bike, motorbike, phone, device, chat, cloud, bug. Chosen in Settings > Node types (Windows), shown on both; an older kofrenot shows no icon for them ([README](README.md#node-types-and-fields)).
- **Windows**
  - **A link type's qualifiers**, in Settings > **Link types** > **Qualifiers**: a list of fields, as a node type's, for any link type, the built-in ones included (their names kept); one taken out stays on its links, with its value, as their own (asked first) ([README](README.md#node-types-and-fields)).
  - **Several links of a type between two nodes**: with qualifiers typed for nodes linked already, the input box lists their links (*married to Bob · 1995*, *married to Bob · 2015*) and **+ a new link**; **Up/Down** or a click chooses which one is updated, or adds another beside them ([README](README.md#input-box)).
  - **A tree sorted by a qualifier** of its links: *Sorted by* in its definition, its children by that value (books by date), those without one after, by name ([README](README.md#views)).
  - **The vault hidden or locked with Windows**: when Windows locks or goes to sleep, the open vault is hidden (by default: covered, the window hidden) or locked, its pass phrase asked again even when remembered, as set in Settings > General ([README](README.md#vaults)).
  - **Several proposals to choose from** while typing, in the input box and the Link box: up to 5, listed from the text, the one selected on its line where the grey one was; **Up/Down** select another, **Tab**, **Enter** or a click accepts it, **Esc** hides them ([README](README.md#input-box)).
  - **The vault covered, or locked, after a while without input**: covered after 5 minutes by default, locked after a time you choose (never by default), in Settings > General ([README](README.md#vaults)).

### Changed
- **Both**
  - **A link changed to another type or way keeps its qualifiers**, those of its old type as its own.
  - **A new node's name can be changed on the creation screen**, also when it was typed in the input box (Windows) or the search box (Android); a link's names still cannot ([README](README.md#input-box)).
  - **More icons**: data files (json, xml, yaml, ini, toml) have their own, no longer code's; a flat view shows a list; a value set on two devices is marked with an alert, and **Restore** in a history with its own icon; a vault on the server with a cloud (the vaults on Windows, those to add from the server on Android), and **☰** > *Vaults…* on Android with a vault.
- **Windows**
  - **The creation screen's node types scroll**: their list is about 7 rows high, the name at the top beside it, so the screen no longer grows past the window.
  - **The home fits the window**: with the input box empty, as many recent nodes as the window's height holds (10 before), in two or three columns when it is wide, **Left/Right** selecting the row beside; every pinned node is still listed; their latest activity (*changed 5 min ago*) dimmer ([README](README.md#input-box)).
  - **A note takes the room of its details**: its links under it only as tall as their rows (a third of the height before, even for one link), up to a third of the window, then scrolling; the grip above **Links** drags that height, kept for every note ([README](README.md#notes)).
  - **Add type… shows each type's icon**, in its colour, as the creation screen does.
  - **Settings' lists scroll on their own**: the files in **About**, the node types and a type's **Fields**, the key bindings, the link types, a vault's details under the list of vaults and the server exchanges in **Logging** take the room the window leaves them, so the controls above and below stay in view.
  - **Denser image choice**: an image field's list of images has smaller thumbnails and rows, about twice as many in view; a pasted image's preview is centered.
- **Android**
  - **Notes as on Windows**: always editable, no more **Edit** and **Cancel**; saved when you leave them (another screen, Back, the app in the background) or by the save icon, the status saying *Saved.* or *Not saved*, after how many items are done. A task list shows its open items first, **Add item** after them, the checked ones collapsed under *n checked* until tapped; **✕** shows on the item typed in, and **Backspace** in an empty item removes it. A conflict's versions are dated, to keep one or merge them by hand. Notes are no longer shown rendered: their Markdown is edited as text ([README](README.md#on-android)).
  - **Tabs as on Windows**: only those that fit whole are shown, the selected one always in sight; **▾** lists the others, then *Open a view…*.
  - **Denser node details**: a field's row is 40 dp high, no longer 52.

### Fixed
- **Windows**
  - **An image opens on the main window's monitor**: where it was left when that is there, else centered on the main window, no longer on the primary monitor.
  - **Long field names are no longer cut** in node details: their column grows to the longest one, up to a limit, the full name in its tooltip.
- **Android**
  - **The last tab is no longer cut** at the screen's edge.
  - **Add item adds at the end of the items not checked**, no longer among them when checked items come first in the note.

## [0.15] - 2026-11-05

*Compatibility levels: a vault changed by a newer kofrenot opens read only, instead of staying closed.*

### Added
- **Both**
  - **A vault changed by a newer kofrenot opens read only**, when that newer version says it may: you see and search it, with what this version does not know left out, and change nothing until you update (*Read only* in the title bar on Windows, a click opening the releases; a banner on Android). A vault it may not read still stays closed, as before. This is what lets the next vault format (qualifiers, [ROADMAP](ROADMAP.md#later)) be read by this version ([Format](docs/ARCHITECTURE.md#format)).

## [0.14] - 2026-11-04

*Graph views and the clipboard: family trees and relations drawn, files and images pasted, nodes and cards put in place by dragging.*

> ⚠ **Vault format 10** (for graph views and the places of their nodes). Consequences:
> - Each vault asks once, when it opens, to be upgraded; until you agree, this kofrenot does not use it.
> - Once upgraded, **kofrenot 0.13 and older no longer open it, on Windows and Android**: update kofrenot on all your devices, and ask the members of a shared vault to update theirs, before upgrading.
> - There is no way back to format 9 ([Format](docs/ARCHITECTURE.md#format)).

### Added
- **Windows**
  - **Graph views**: a view can show a graph from a node, for a family tree, an org chart or the relations around a node. It follows the link types you choose, each with its role (*down*: the other node a rank below, *up*: above, *beside*: on the same rank, *free*), up to 10 steps away, keeps only the node types you check (any by default), and its cards show the fields you name (*Born, Died*). Laid out in ranks or as a network; drag a card to move it, kept in the vault for every device (the newest move wins), *Reset layout* gives them back to the layout (asked first). The wheel zooms, a right-drag pans, *Fit* (**Home**) shows it whole, a double-click or **Enter** opens a node. At most 500 nodes are drawn. Android says it is shown on Windows ([README](README.md#views)).
  - **Graph views, easier to read and to change**: each link type in its colour, with a legend; arrows on links with a direction no rank shows; straight lines from border to border, never across a card; a link's name on hover, or on every line with *Link names* (kept per view on the device). A minimap goes anywhere in a large graph, and the view's search (**Ctrl+F**) finds a node in it. Drag the handle of the card selected (on its edge nearest to the mouse) onto another to link them, the link shown before you let go, right-click a card for *New node* linked to it, the background for *New node…* with no link, kept where you clicked (a node placed in a graph stays in it, linked or not, until *Reset layout*), right-click a line to remove its link (asked first) ([README](README.md#views)).
  - **Move several cards at once in a graph**: drag the background to select the cards in a box (**Ctrl** adds them), **Ctrl+click** adds or takes out one, **Ctrl+A** selects them all, **Esc** none; dragging one moves them all, kept as one placement. A right-drag now pans ([README](README.md#views)).
  - **Paste from the Windows clipboard**: files and folders copied in Explorer, or an image (a screenshot, a browser's *Copy image*, named *Pasted image* with the date and time to the second), as new datasets beside **Drop files**, under a tree's node or in a graph (right-click), as a dataset's new version, or as an image field's image. A **Paste** button or menu item shows only while the clipboard holds what it takes, and each paste shows its preview, the image included, before anything is added; Ctrl+V stays a tree's own ([README](README.md#datasets)).
- **Both**
  - **Import destination**: files dropped on *Drop files* (Windows), added with **＋** or shared from another app, text shared included (Android), go under a node of a tree view you choose, linked by its link type, instead of being left with no link: the last one chosen in a vault is offered first (kept on the device), another one is picked by browsing a tree view, or none. A file whose dataset is already under that node becomes its new version, as on a drop on a tree ([README](README.md#datasets)).
  - **Unlinked nodes**: the nodes no link leads to, the newest first, at most 100 with a filter, to put them into a tree: on Windows **Unlinked** on a tree's bar shows them beside it, dragged (several at once) onto a node; on Android **⋮** of a tree tab > *Unlinked nodes…*, a tap moving one under the node reached ([README](README.md#views)).
- **Windows**
  - **Delete a node outside a tree**: the trash can in its details' header (**Ctrl+Del**), **Del** or the right-click menu in a list, or a right-click on a search result deletes the node alone, with its links, asked first as on Android; the details show the node before it. A tree still deletes a subtree ([README](README.md#node-details)).
  - **Drop folders**: folders dropped on a tree node or on *Drop files* are imported whole, as a hierarchy: each folder becomes a node, its files datasets under it, sub-folders included; the preview shows them indented. Dropped again on the same node, they update what is there instead of adding it twice: a file becomes its dataset's new version (asked first), a folder's content is merged into its node ([README](README.md#views)).
  - **Select several nodes and drag them out**: Ctrl+click and Shift+click select several nodes in a tree or a list; dragged to a folder, datasets become their files and nodes with nodes under them folders, the tree kept. One node of a tree, dragged out of the window, does the same. Notes, empty nodes and files not downloaded are left out, and said so ([README](README.md#views)).
  - **Reorder tabs**: drag a view's tab before or after another; the order is kept on this device, *Home* stays first ([README](README.md#views)).
  - **Arrange cards**: in a list shown as cards, drag a card onto another to take its place; the order is kept in the vault, for every device (the newest wins). Pinned nodes come first, with a pin ([README](README.md#views)).
  - **Labels and proposals in the Link box** of a node's details, as in the input box, the box taking the place of **+ Link** on the links' header: the link type and the other node become labels, **Tab** or **Right** accepts the proposal in grey (a link type first, then a node), **Backspace** unlabels ([README](README.md#node-details)).
  - **Remove a link**: its broken-link button in the details (on the row hovered or selected) or **Remove link…** in its right-click menu, asked first; the nodes stay ([README](README.md#node-details)).

### Changed
- **Windows**
  - **Checked items collapsed in a task list**: at its bottom, under their count (*▸ 3 checked*), a click shows them, to save room ([README](README.md#notes)).
  - **Cards as tall as their content**, in columns, instead of one size ([README](README.md#views)).
  - **Fields of a node's details in columns**, as many as the window's width holds, to use its room; their buttons as large as the details' own, and an image removed by a trash can ([README](README.md#node-details)).
- **Both**
  - **New icons, the same on Windows and Android**: one set of 72, for nodes, node types and actions, drawn by kofrenot instead of Windows' Segoe Fluent glyphs and the phone's text characters. A pinned node, or one kept offline, shows its icon filled in the accent; a link is removed with its own icon (a broken link) ([Architecture](docs/ARCHITECTURE.md#datasets)).
  - **The first tab is named Home**, not Search: its tab, the first item of a node's breadcrumb on Windows, and its line in the tab sheet on Android, with a house icon.
  - **Removing a link says when a node is left with no link**, so only the search finds it then ([README](README.md#windows-and-android)).
- **Android**
  - **Files added together keep their extension when their names would be the same** (`report.pdf`, `report.docx`), as dropped files do on Windows, instead of becoming homonyms.

### Fixed
- **Windows**
  - **The node under a drag flashed** in a tree, as the pointer crossed its name and its icon: it stays highlighted until the pointer leaves it.
  - **A double-click on a tree's arrow opened the node**: it now only expands or collapses it.
  - **A node with many fields hid its links**: the details could not scroll past its fields. They now scroll in their own area, leaving room for the links or the note below.
  - **Too many tabs covered Paste and Drop files**: the tabs that do not fit are left out, listed by **▾** beside **+**, the selected one always shown ([README](README.md#views)).
  - **Tall rows in a list view**: they are as compact as a tree's.
  - **Small icons on buttons**: the details' header, the title bar, toolbars and rows use larger icons, the same size for the same kind of button.
  - **A name being typed in a node's details was lost** when another tab was shown, the window hidden or the vault switched, and cancelled by the breadcrumb; once a linked node was opened, it could even rename that one. It is now saved whenever the details are left, as the fields and the note are; one that cannot be saved (empty, a link phrase) asks whether to discard it ([README](README.md#node-details)).
  - **The logo was blurred** on the privacy screen and in the title bar: it is drawn from the icon's frame that fits its size and the screen's scaling.
  - **Dragging a dataset out of a tree closed the Explorer window dropped on** (Explorer crashed). Its file is now exported when the pointer leaves kofrenot's window, then deleted; a move inside kofrenot decrypts nothing ([Architecture](docs/ARCHITECTURE.md#datasets)).
- **Android**
  - **A vault that could not be opened went back to the list without a word.** A vault of a newer format now says to install the latest kofrenot, and one that needs an upgrade says to open it once on Windows first ([README](README.md#windows-and-android)).

## [0.13] - 2026-11-01

*Android navigation and layouts: edge to edge, top bar and sheets, one back stack; image fields; web search.*

> ⚠ **Vault format 9** (for the email and postal address fields). Consequences:
> - Each vault asks once, when it opens, to be upgraded; until you agree, this kofrenot does not use it.
> - Once upgraded, **kofrenot 0.12 and older no longer open it, on Windows and Android**: update kofrenot on all your devices, and ask the members of a shared vault to update theirs, before upgrading.
> - There is no way back to format 8 ([Format](docs/ARCHITECTURE.md#format)).

### Added
- **Both**
  - **Email and postal address fields**: two new kinds of field. An email opens a new mail to it, a postal address its place on Google Maps (**↗** on Windows; a mail or a map icon on Android), as a web address opens its page. An email typed in a web address field is refused, saying where it goes, no longer turned into `https://…` ([README](README.md#node-types-and-fields)).
  - **An image field is the node's picture**: a node with an image field set shows its thumbnail in every list (search, links, views, cards), as an image dataset does; the first in the order of its fields ([README](README.md#node-types-and-fields)).
  - **An image field from a dataset**: **From a dataset…** (beside **Choose…** on Windows, in the field's sheet on Android) takes an image dataset of the vault, found by its name and shown with its thumbnail; its file is not copied, and a newer version of the dataset leaves the field as it was ([README](README.md#node-types-and-fields)).
  - **Search a node's name on the web**: a globe (in the details header on Windows, in the top bar on Android) opens a web search of its name, the only time it leaves the device: on Windows in the default browser, with the engine of Settings > General (Google by default, DuckDuckGo or Bing); on Android with the phone's own search app, else in the browser ([README](README.md#windows-and-android)).
- **Android**
  - **A shared image as a field's image**: an image shared from another app (a browser's *Share image*) can be the image of a node's image field instead of a dataset: of the node shown, offered first, or of another found by its name; its page then shows it ([README](README.md#on-android)).
  - **Every tab in a sheet**: **▾**, always at the right of the tabs (they keep within the screen's width), lists them all, to reach one among dozens, then *Open a view…*; the selected tab stays in sight ([README](README.md#on-android)).
  - **× clears the search box**: its labels and text at once, shown while there are some ([README](README.md#windows-and-android)).
  - **Set an image field on the phone**: a tap on it chooses an image with the phone's picker, takes a photo, or removes it (asked first), as **Choose…** and **×** do on Windows ([README](README.md#on-android)).
  - **Import a new version of a dataset's file**: **Import…** on its page saves a file picked on the phone as its new version, as on Windows; the same file as the latest is not imported again; an empty dataset gets its first file this way ([README](README.md#on-android)).
  - **Share a dataset's file**: **Share…** beside *Open* and *Export…* sends it through Android's share sheet: a message, a mail, a cloud ([README](README.md#on-android)).
  - **An image dataset shows its thumbnail** on its page, as its header does on Windows.
  - **Add a node from ＋**: **＋** > *Add a node…* opens the creation screen with the name to type, on any tab, as a view's *New* on Windows: in a list view, of its type; in a tree view, under its root ([README](README.md#on-android)).

### Changed
- **Both**
  - **A calendar for dates**: a date field has a calendar beside its box on Windows (typing still works), and opens one on Android instead of asking to type it ([README](README.md#node-types-and-fields)).
  - **A new icon**: a purple K of linked nodes, on Windows (the app, its tray, its windows, the installer) and on Android, where it is an adaptive icon: the K on a dark purple background, cut to the launcher's shape.
- **Android**
  - **Touch targets of 48 dp**: every button, row, tab, field and link is at least 48 dp high, as Android asks; spacing, type sizes and colours are shared tokens (`App.axaml`) ([ANDROID-CONCEPT.md](docs/ANDROID-CONCEPT.md#layout)).
  - **Edge to edge**: the app draws behind the status and navigation bars, as Android enforces from API 35, its screens kept clear of them and of the keyboard; the field typed in scrolls into view. Back previews the screen before (predictive back) ([ANDROID-CONCEPT.md](docs/ANDROID-CONCEPT.md#layout)).
  - **Screens slide**: in from the right going forward, from the left going back.
  - **Material layout**: each screen has a top bar with **←** (the same as Back) and **⋮**, drawn icons instead of text glyphs; menus are bottom sheets: a node's actions, a field's options, a link's removal (long press), the views to open as a tab; **＋** is a floating button at the bottom right of the home ([README](README.md#on-android)).
  - **Lighter home**: the search box is in the top bar, after **☰** (as a drawer: the open vault and where its sync stands, *Sync now*, the other vaults, *Vaults…* and *Settings*); the dot on **☰** shows the sync ([README](README.md#on-android)).
  - **One back stack**: a link on a node's page opens that node as a screen of its own, so Back and **←** go back through them one by one, the trail at the top naming them as chips, as the breadcrumb on Windows (a tap goes back to that screen, or home; a note left unsaved on a screen closed is asked about first); a link to a node already among them is greyed and not opened again, as on Windows; a note being edited stays as it was until you come back to it. One node added from another app's share opens over the home, as a deep link would ([ANDROID-CONCEPT.md](docs/ANDROID-CONCEPT.md#layout)).
  - **A field of its own of any kind**: **⋮** > *Add field…* asks its kind after its name, as on Windows: text, number, date, web address or checkbox, no longer text only ([README](README.md#on-android)).
  - **History on a screen of its own**: **⋮** > *History…* on a node's page lists its versions, each with **Restore**, instead of a section at the bottom of the page; a reader's **⋮** has it too ([README](README.md#on-android)).
  - **Settings as a list of topics**, as Android's own settings: General, Vault, Server, Appearance, Logging and About, each with where it stands; a tap opens the topic on a screen of its own, instead of every setting on one page ([README](README.md#on-android)).
  - **Thumbnails in the lists**, as on Windows: an image dataset, or a node with an image field set, shows its thumbnail instead of its icon in the search, the pinned and recent nodes, the views and a node's links; read off the screen's thread and kept in memory ([README](README.md#on-android)).
  - **No node type under the names**: a row is its icon (or thumbnail) and its name, as on Windows; a second line only says what the icon does not: a recent node's activity, the field a search matched, how a link reads.
  - **Named as on Windows**: a dataset's *Open with…* is now **Open**, and *Save as…* **Export…**; an image field's *Open with…* is **Open**.
  - **Closing a view tab** is in its bar under the tabs, **⋮** > *Close view*, no longer a **×** beside it; the bar shows how many rows the view has.
  - **A node's page**: *Keep offline* is an icon of its top bar (in the accent while kept) and a choice of **⋮**; a tap on the name renames it, as on Windows; a field's action is an icon right of its value (open, mail, map), its label on the line of its value; every choice of a sheet has its icon; a file's actions (**Open**, **Export…**, **Share…**, **Import…**) and a note's **Edit** have theirs, a file's in one row when they fit.

### Fixed
- **Windows**
  - **Settings > Node types**: closing Settings with a type being changed or added asks before discarding it; **Save** and **Cancel** sit by the form's title, so a long list of fields no longer hides them; a choice's empty box shows how to type its options (*Options: Novel, Short story*).
  - **Add field…** asks before discarding a field half added when you go elsewhere, and no longer stays open on another node.
  - **Tab** stops on an image field's **Choose…** and **×**, on a checkbox and on a choice, so **Space** uses them; a box reached with **Tab** has its caret at the end of its value.
  - **What is wrong with a value** shows right under its field, no longer below all the fields.
- **Android**
  - **Deleting a node** no longer says *Something went wrong* (a null reference): the page of a node deleted, here or on another device, goes back to the screen before.
  - **Search box text** lines up with its labels and with the name proposed after it, no longer higher.
  - **The name proposed** in grey is the size and font of the text typed, no longer smaller.

## [0.12] - 2026-10-30

*History: versions restored; the phone adds and changes nodes, links, fields and members.*

### Added
- **Both**
  - **History**: a node's versions, newest first: its text, file or view definition, its names, colours and field values, each with when and what it held, read offline. On Windows, the clock beside the pin lists them and **Restore** writes one again as the current version, after a confirmation; restoring a version of a conflict resolves it, and nothing is lost: the others stay in the history. On Android, the node's page lists them under *History*, each with **Restore** ([README](README.md#node-details)).
  - **Exchanges with the server**: Settings > Logging counts this device's requests, failures and bytes up and down, per day for 30 days and per kind (changes, notes, files, thumbnails, sync, account), to analyse a slow sync; **Copy** gives them as text. Numbers only, kept on the device ([README](README.md#your-data)).
- **Android**
  - **Theme on the phone**: Settings > Appearance chooses light, dark, or *Follow Android* (the default, as before), as on Windows; applied at once ([README](README.md#on-android)).
  - **Members on the phone**: Settings > **Members…** shares the open vault with an account (by email, its fingerprint shown), makes a member a reader or a writer, or leaves a vault shared with you; removing a member stays on Windows ([README](README.md#on-android)).
  - **Add nodes and links on the phone**: the search box reads `Dune relates to Frank Herbert` as the input box on Windows does; a tap on what it adds shows a creation screen (the link's type, each new node's type, a note's text) before anything is added; once added, the search box is cleared and its nodes come first among the recent ones, as on Windows ([README](README.md#on-android)).
  - **Labels and proposals in the search box**, as in the input box on Windows: a node or link type recognized becomes a label (a new node outlined, the link type in the accent), and the rest of a name is proposed in grey right after the text; **Enter** or a tap on it accepts it (with none, **Enter** shows the creation screen), a tap on the last label or **Backspace** turns it back into text ([README](README.md#on-android)).
  - **Privacy screen setting**: Settings > General > *Keep kofrenot out of screenshots and the recent apps list*, on by default as before; unticked, screenshots can be taken ([README](README.md#on-android)).
  - **Fields and types on the phone**: a tap on a field fills it (a text, a checkbox, an option); **⋯** adds a field of its own, adds a type or takes one out; a name, colour or value set on two devices offers each to keep ([README](README.md#on-android)).
  - **Change a node on the phone**: **⋯** on its page renames it, gives it a colour, pins or unpins it, or deletes it with its links, asked first; a long press on a link removes it ([README](README.md#on-android)).
  - **Take a photo or record a video** under **＋**: the phone's camera app takes it, the same preview as for files names it after when it was taken, then it becomes a dataset. It is written into kofrenot's own files, not the gallery, with no camera permission asked, and deleted once added or cancelled ([README](README.md#on-android)).

### Changed
- **Android**
  - **The phone changes the vault's nodes**, no longer only notes and files: what defines a vault (your node types, link types and aliases, its name, its keys, a member removed) stays with kofrenot on Windows, and is refused in Core ([ANDROID-CONCEPT.md](docs/ANDROID-CONCEPT.md#what-the-phone-changes)).
  - **Compact lists**: the rows of the home, of views and of a node's links keep their two lines (name, then type) with less empty space around them, so more fit on the screen; a row is still easy to tap.
  - **Smaller APK**: `build\android.cmd` builds for arm64 phones only; `build\android.cmd emulator` adds x64, for an emulator on a PC, as `kofrenot-android-<version>-emulator.apk` ([README](README.md#development)). It always builds from clean, so a build after a failed one no longer gives an app that crashes at start.
  - **Settings grouped by topic**, under the names of the Windows Settings tabs: Vault (the open vault, **Members…**, its remembered pass phrase), Server (the account, sign out), Logging and About ([README](README.md#on-android)).

## [0.11] - 2026-10-28

*Composition: node types made of fields, several per node; fields of a node's own.*

> ⚠ **Vault format 8** (for node types and fields). Consequences:
> - Each vault asks once, when it opens, to be upgraded; until you agree, this kofrenot does not use it.
> - Once upgraded, **kofrenot 0.10 and older no longer open it, on Windows and Android**: update kofrenot on all your devices, and ask the members of a shared vault to update theirs, before upgrading.
> - There is no way back to format 7 ([Format](docs/ARCHITECTURE.md#format)).

### Added
- **Both**
  - **Fields**: a node type is a list of fields of a kind (text, number, date, address, checkbox, choice); a node shows the fields of its types in its details, empty until filled. A note's text, a dataset's file and a view's definition are the fields of the built-in types ([README](README.md#node-types-and-fields)).
  - **Several types per node**: each brings its fields; types added on two devices are both kept. A node is a note, a dataset or a view at most. A node copied in a tree keeps its types, its colour and its field values, an image's file written again as a dataset's.
  - **Image fields**: a field of a type can hold an image (a *Person*'s portrait), stored encrypted as a dataset's file, its thumbnail synced; Windows sets, shows and removes it, Android shows its thumbnail and opens it.
  - **Values searched offline**: the input box (on the phone, the home) also finds a node by its fields' values, after the nodes found by name, with the field that matched.
  - **Build date in About**: Settings > About and the log show the date and time of the build's commit beside its hash, in local time: `0.11-dev (a23478d, 2026-10-27 14:05)`.
- **Windows**
  - **Your node types** in Settings > Node types: a name, an icon, a colour and fields. A field added shows empty on its nodes; one taken out, or a type removed, leaves its values on them as their own fields.
  - **Fill fields** in a node's details, a value changed saved on leaving them, as a note; **Add field…** gives it a field of its own, with a tab per type (a note's text, a dataset's file or a view in its own) and *Its own* when a node has several; two fields of the same name are shown apart (*Born (Person)*, *Born (own)*) and merged on demand, keeping one value; a value set on two devices offers each to keep.
  - **Add type…** and **×** in a node's details add a type to a node and take one out.
  - **Copy node types from another vault**: Settings > Node types > **Copy from…** lists another vault's node types, each ticked, with what copying does; they keep their ids, so a type copied again is updated, not added twice. The other vault is only read ([README](README.md#node-types-and-fields)).
- **Android**
  - A node's page shows its types and fields; your node types' icons show in the lists.

### Changed
- **Both**
  - A node's type changed on two devices before they synced is no longer a conflict: it has both types.
- **Windows**
  - A node's type is no longer chosen in a list: types are added and taken out (**Add type…**, **×**).
- **Android**
  - Settings > About says what the phone changes: notes and files are added there.

## [0.10] - 2026-10-27

*Offline pins, file drops; notes and files added on Android.*

### Added
- **Android**
  - **Add files from the phone**: **＋** picks one or several files; a preview lists them, with their number and total size, then each becomes a dataset named after its file, uploaded at the next sync. Images get their thumbnail on the phone ([README](README.md#on-android)).
  - **Share to kofrenot** from another app: files become datasets, text or a link a new note named after its first line, after a preview naming the open vault; a share made before a vault is open waits for it ([README](README.md#on-android)).
  - **Edit notes on the phone**: a tap on a checkbox checks its item; **Edit** changes the note: a task list as its items (checkbox, text, Enter adds one), as on Windows, other notes as Markdown text; **Save** keeps it as a new version; leaving it with changes not saved asks before discarding them. A note edited on two devices before they synced shows both versions, to keep one ([README](README.md#on-android)).
- **Both**
  - **Recent includes the nodes changed on any device**: the recent nodes of the empty input box (on the phone, the home) are the 10 newest opened on this device or changed on any device in the last 7 days, each once, after the pinned ones, with its latest activity (*changed 5 min ago*, *opened yesterday*): a change made on one device is at hand on the others. Only the time a node is opened is added, on this device; nothing more is stored or synced ([README](README.md#input-box)).
  - **Keep offline**: in a server vault, a node kept offline has its content (a note's text, a dataset's file) downloaded ahead and kept, so it opens without the server. Each device chooses its own, on Windows (beside the pin) and on the phone (on the node's page); nothing is written to the vault ([README](README.md#input-box)).
- **Windows**
  - **Drop files**: a small zone beside the tabs takes one or several files dropped from elsewhere, each added as a dataset named after its file. A preview first lists them, with their number and total size, the names already taken and what is skipped; nothing is added before **Add** ([README](README.md#datasets)).
  - **Several files dropped on a tree** node: the same preview, then a dataset each under that node; one file still opens the creation screen.
  - **Privacy screen**: when the window is hidden or minimized, the open vault is covered before it goes, so neither the window shown again nor the taskbar preview shows it; **Show** uncovers it, without a pass phrase, unlike the padlock. On by default, in Settings > General. An image window open then closes ([README](README.md#vaults)).
  - **Open a dataset in its app**: **Open** in a dataset's details (Ctrl+O, or a double-click on a file that is not an image) opens its file with the app Windows associates with it, as *Open with…* does on Android. The file is decrypted into a copy deleted at kofrenot's next start ([README](README.md#datasets)).

### Changed
- **Android**
  - **Syncs both ways**: kofrenot for Android uploads what it saves (notes, files), at the next sync, or once back online; the sync status counts what waits (*· 2 to upload*). It still makes no other change: nodes, links, pins, the vault itself, members and keys stay with kofrenot on Windows ([ANDROID-CONCEPT.md](docs/ANDROID-CONCEPT.md#content-only-safely)). The *Read only* banner shows only for a vault shared with you to read.
- **Both**
  - **Versions under development end in `-dev`** (`0.10-dev`), shown so in the main window, Settings > About and on Android, so a build between releases is not taken for one; the update check offers the release to it ([Versioning](docs/GOAL.md#versioning)).
  - **Release files named by platform**: `kofrenot-windows-setup-<version>.exe`, `kofrenot-windows-portable-<version>.zip` and `kofrenot-android-<version>.apk` ([README](README.md#install)).
  - **Skipped change files read again sooner**: a change file skipped because it was locked or still being copied is read again 2, 5, 10 and 30 seconds later, not only at the next sync or when the window is shown ([Robust and secure](docs/GOAL.md#robust-and-secure)).

## [0.9] - 2026-10-26

*Android: server vaults read and searched offline on the phone.*

### Added
- **Android**
  - **kofrenot for Android**, read only: your server vaults, own and shared, read and searched on the phone, also offline; it syncs downloads only and never writes to a vault. What it does: [features](README.md#windows-and-android); how to install and use it: [README](README.md#on-android). Android 8.0 or later, an APK on the releases.
- **Windows**
  - **Start with Windows** ([README](README.md#install)): a setup task, ticked by default, and a box in Settings > General. At sign-in kofrenot starts in the notification area (`kofrenot.exe --hidden`) and opens the vault only when its window is first shown. No administrator rights; uninstalling removes it.

## [0.8] - 2026-10-25

*Notes as in Keep; content on demand; session in Core for Android.*

### Added
- **Notes and views**
  - **Task lists** in notes, as in Google Keep: **Checkboxes** on a note's toolbar shows its lines as items with a checkbox, checked items crossed out and listed below the others; Enter adds an item, Backspace in an empty one removes it, a grip or Alt+Up/Down moves it. Clicked again, the items become lines of text. A note whose lines are all items opens as a list, and its status says how many are done. Stored as Markdown task lines (`- [ ] text`), so the vault format does not change.
  - **Colours**: any node can be given a colour with the palette button of its details (yellow, green, blue, pink, purple, teal, grey, or none), shown as a dot on its icon in every list and as the background of a note's text. Synced with the vault; chosen differently on two devices before they synced, both are shown, to keep one.
  - **Cards**: **Cards** on a list view's bar shows its nodes as cards, as in Google Keep, each in its colour with a preview: a note's first lines or unchecked items, an image's thumbnail, a file's kind and size, what a view shows. A note is read only when its card comes into view. Kept per view on this computer.
  - **Rename a view** in its edit dialog (**⚙** on its tab, or *Edit…* in its details): a *Name* box above what it shows, checked as a rename.
- **Server vaults**
  - **Content on demand** for server vaults: a sync downloads the nodes, links and thumbnails, and a note's text or a dataset's file only the first time it is shown, exported or copied, then keeps it. A thumbnail missing on this computer is downloaded when shown. *Downloading…* shows meanwhile; offline or signed out, content not downloaded yet says so, and is asked for again after the next sync. Content already on this computer stays. The vault format does not change.
- **Datasets**
  - **WebP images**: shown in the image window and given a thumbnail when imported, as png and jpg are, through the codec Windows 11 comes with. A webp imported before keeps its icon.

### Changed
- **Nodes and datasets**
  - **Any type for any node**: the type combo of a node's details offers every type, not only for a generic node. A confirmation says what the change hides (a note's text, a dataset's file, what a view shows): nothing is deleted, and giving the type back shows it again.
  - **Sharper thumbnails**: an image imported from now on gets a thumbnail at least 256 px on its shorter side (512 at most on the longer), saved as JPEG (PNG when it has transparency), instead of 128 px on its longer side; a card shows it filling its frame, cropped around its centre instead of its top. Thumbnails made before stay as they are.
- **Main window and Settings**
  - **Vault in the title bar**: the vault box (or the vault's name), the lock, *Read only*, the sync status and Settings are in the main window's title bar, beside its minimize, maximize and close buttons; the tabs have the row below to themselves, so they no longer move when another vault is chosen.
  - **Settings opens on the tab shown last**, also after a restart, instead of General; a click on the sync status still opens Server.
  - **New link type at the top** of Settings > Link types, above the list of link types, which scrolls on its own: it stays in view however many link types there are.
- **Vault**
  - **Vault format 7**, for colours: kofrenot asks before upgrading a vault when it opens it; kofrenot 0.7 then asks to be updated to open it.
- **App**
  - **The session is in kofrenot.Core**: signing in, syncing, opening, unlocking and sharing vaults no longer depend on Windows, so the coming Android client shares them ([ANDROID-CONCEPT.md](docs/ANDROID-CONCEPT.md#architecture)). Nothing changes for the user.

### Fixed
- **Datasets**
  - **Importing a file into a dataset no longer crashes kofrenot** now and then, as it could since 0.3 when a small file was dropped or chosen: its progress was shown from a background thread.
- **Main window**
  - **The main window no longer moves when a tab is selected**: kofrenot pulled it back inside one monitor at each tab, as if the screen scaling had changed.

## [0.7] - 2026-10-24

*Sharing: identities, recovery key, vaults shared with other users.*

### Added
- **Sharing**
  - **Share a server vault** (its owner): Settings > Vault > *Members* > *Share...*, with another account on the server found by its email, as a reader or a writer, once the fingerprint of their key is compared with them (theirs: Settings > Server, *Your key*). In *Vault from the server…* it is marked *shared with you*, as reader or writer; they open it with their own pass phrase; a reader cannot change it, and sees *Read only* in the window's title and header. The members are listed with their fingerprint, the owner's included, for them to compare too. Only the owner changes the vault's keys and its members: what it did not sign is ignored, so a writer cannot let anyone else in, nor drop anyone.
  - **Change a member's role**: *Members* > *Change role...* makes a writer a reader, or a reader a writer, after a confirmation; no new key.
  - **Remove a member, or leave**: the owner removes a member (*Members* > *Remove...*); a member leaves (*Leave...*). The vault's key then changes: what is written from now on is unreadable to them, what they had stays theirs. The owner's kofrenot changes it when it removes them, or at its next opening after they left; the server then refuses files sealed with the old key, which the other devices seal again on their own.
- **Keys and pass phrases**
  - **Recovery key**: shown once when a vault is created or upgraded, it opens the vault when its pass phrase is lost (*Lost it? Use the recovery key* when unlocking); a folder vault then asks a new pass phrase.
  - **Change the pass phrase** of a folder vault: Settings > Vault > *Pass phrase* > *Change...*, the vault open. The recovery key and the remembered pass phrase stay valid.
  - **Server account's pass phrase**: one pass phrase, and one recovery key, open all your server vaults. Chosen when offered after signing in, in Settings > Server > *Pass phrase* > *Choose...*, or with your first new server vault (or when an older one moves to it); changed there too (*Change...*). Kept, sealed, in your account on the server, and copied on each computer so server vaults open offline.
  - **Show what you type** in a pass phrase or password box: hold its eye button; released, it is masked again.
- **Server**
  - **Change the server password**: Settings > Server > *Password* > *Change...*, the current one asked again. Your other devices are signed out.
  - **Server too old**: Settings > Server says when the server runs a version older than 0.2; your server vaults still sync, but cannot move to the account's pass phrase until it is upgraded.
- **Link types and input box**
  - **Your own link types**: Settings > Link types > *New link type*, with a name (*wrote*) and how it reads the other way (*written by*), or the same both ways (*knows*). Listed with the built-in ones, marked *yours*; typed in the input box, proposed and labelled like the built-in ones, offered on the creation screen, in *Change link type* and for trees; aliases can be added to them. ✎ renames one in place, keeping the way it reads; × removes one, after asking, once no link has it. Stored in the vault (format 6), so every device has them; renames made on two devices are flagged.
  - **Input box labels and proposals**: the first node and the link type become labels once the link type is recognized, a new node in green with a `+`, homonyms counted; Enter turns the rest into labels before the creation screen; Backspace turns the last label back into text. The rest of a node's name or of a link type is proposed in grey while typing; **Tab** or **→** accepts it, and Tab switches the side of a link only when nothing is proposed.
- **App**
  - **Another set of data**: `kofrenot.exe --data <folder>` keeps the settings, vaults list, remembered pass phrases and server account in that folder, to use another account or test data.

### Changed
- **Keys and pass phrases**
  - **Vault format 6**: a vault's key is wrapped for an identity (a key pair) that the pass phrase and the recovery key unlock, kept in the vault's `keys/` folder; every file says which key epoch sealed it. An existing vault is upgraded without rewriting a file: its pass phrase is asked again, then its recovery key shown. kofrenot 0.6 and older no longer open an upgraded vault.
  - **Server vaults** open with your server account's pass phrase. A vault from 0.6, or moved from a folder, opens once more with its own, then moves to the account's: its own pass phrase then opens only its older files. Needs a Kofre server from 0.2.
- **Server**
  - **Sync status in the header**: a server vault shows where its sync stands next to the lock, a dot coloured green (synced), grey, amber (offline) or red (sign in, failed), with the files waiting to be uploaded; its tooltip says more, a click syncs now or opens Settings > Server. It is no longer in the footer. A server stopped behind its proxy now counts as offline, not as a failed sync.
- **Link types**
  - **Removing an alias asks first**, as every other removal does.
  - **Aliases are added in place**: *Add alias* at the end of a way's line in Settings > Link types, instead of the *New alias of* form.
- **Dialogs**
  - **The button Enter presses** is drawn in the accent color in every dialog (*Next*, *OK*, *Save*, *Find* then *Share*, ...), so it is clear before pressing.

## [0.6] - 2026-10-21

*Server: own vaults stored on a web server, synced across devices.*

### Added
- **Server**
  - **Kofre server** support: a server, in its own repository ([kofreserver](https://github.com/dyze/kofreserver)), keeps the files of server vaults, encrypted as they are, for accounts its admin approves.
  - **Account** in Settings > Server: sign up, sign in (kept across restarts, the password is not), sign out.
- **Vaults**
  - **Server vaults**: *New vault on the server* and *Vault from the server…* in Settings > Vault > *Add...*. kofrenot syncs them across your devices itself: every 30 seconds, soon after a change, and when the window is shown. Kept whole on each computer, they work offline; what is added offline is uploaded at the next sync.
  - **Move to server…**: a folder vault goes to the server as it is, with its name, hotkey and remembered pass phrase; its folder is left as it was.
  - **Delete from server…**: the vault's name and your password asked; it goes to the server's trash, for every device.
  - **Sync status** in the main window's footer and in Settings > Vault: synced, offline, sign in to sync, files waiting to be uploaded.
  - **Name asked on creation**, for a folder vault (its folder's name offered) as for a server vault, so every device shows it at once.

## [0.5] - 2026-10-20

*Vaults: several vaults, a hot key per vault; change types, link nodes.*

### Added
- **Settings**
  - **Key bindings** tab: every shortcut, by area, with the global hotkeys.
- **Vaults**
  - **Several vaults**: add as many as you like in Settings > Vault (*Add...*), order them (*Up*, *Down*), and *Remove* one from the list (its folder is not touched; its remembered pass phrase is forgotten on this computer). One is open at a time, and they never mix.
  - **Vault box** at the top left of the main window, with two vaults or more: switches to the vault chosen, asking its pass phrase unless remembered; cancelled, the previous vault comes back. The last vault chosen opens at start. A vault whose folder cannot be reached is marked *unavailable*.
  - **Vault name**: *Rename* in Settings > Vault. Stored, encrypted, in the vault, so every computer shows it; a locked vault shows the last name seen on this computer. Named differently on two computers before they synced, both names are shown: renaming keeps one.
  - **Hotkey per vault** (optional, Settings > Vault): shows the main window on that vault, switching to it; pressed again while it is in front, it hides it.
  - **Ctrl+1 to Ctrl+9** switch to the vault at that place in the list; the window's title is the vault's name.
  - **Lock** (padlock next to the vault box, or Ctrl+L): the vault stays locked, also when you come back to it and after a restart, until Unlock, which always asks its pass phrase.
- **Node details**
  - **Type combo**: a generic node becomes a note, a dataset or a view, after a warning (it cannot be undone). Changed differently on two computers before they synced, both types are shown, to keep one.
  - **+ Link** (Ctrl+K): links the node to another one, typed as in the input box after its name (`contains Chapter 1`).
  - **Change link type**: right-click a link to change its type or its direction.
- **Views**
  - **Drag a dataset out** of a tree to a folder; its file is exported only when it leaves kofrenot.
  - **Drop a file** on a node of a tree: a new dataset with that file, named after it, under that node.

### Changed
- **Vault**
  - **Vault format 5**, for the vault's name and type changes. kofrenot 0.4 does not open a vault written by this version, and offers the update; this version asks before upgrading a vault of format 4 or older.
  - **Settings > Vault** lists the vaults, instead of one vault folder. The vault folder of 0.4 becomes the first vault of the list.
  - A vault opened before whose folder is missing (a file share offline) is said to be out of reach, instead of offering to create a new vault there.

## [0.4] - 2026-10-19

*Views: flat and tree views over the graph, shown as tabs.*

### Added
- **Views**
  - **Views**: a node type showing the vault another way: a tree from a node, through a link type (*contains* by default), or a list of the nodes of a type. Chosen on its creation step; kept in the vault, so every device has it, and it works offline. In a tree, a node with several parents shows under each, and a cycle is cut. Enter or a double-click opens a node's details; Back returns to the view. A tree keeps the nodes expanded on this computer, between starts too.
  - **Tabs** at the top of the main window: *Search* first, then the views open on this computer, kept between starts. **+** opens a view, or creates one (**New view…**: its name typed on the creation screen, its type fixed), **×** closes its tab; a new view opens in a tab. **Ctrl+Tab** and **Ctrl+Shift+Tab** select the next and the previous tab, as in Settings.
  - **Edit a view**: change what a view shows from its details (**Edit…**) or **⚙** on its tab, when selected. Each change is a new version; edits made on two computers before they synced are resolved by saving.
  - **Find in a view**: a search box over a view goes to the nodes whose name matches, in the whole tree, without hiding the others; Enter (or ↓) goes to the next one, Shift+Enter to the previous, Ctrl+F gets to it.
  - **Details in a view**: a toggle on the bar shows the type, size and last change of each node in columns, as in a file explorer; kept per view on this computer. A node's details also show its last change (*Modified*).
- **Nodes in a view**, from the bar over a view and its right-click menu
  - **New**: adds a node, its name typed on the creation screen: in a tree, under the node selected, linked the tree's way; in a list, of the list's type. It goes first among the recent nodes, as does a view made with **New view…**.
  - **Edit**: opens the node selected in its details, as Enter does.
  - **Rename** (or F2): edits the name of the node selected in place; Enter or a click elsewhere saves it, Esc cancels. As everywhere a name is set, an empty name is refused.
  - **Tree operations**: in a tree view, copy (Ctrl+C), cut (Ctrl+X) and paste (Ctrl+V) a node under another one, or delete it (Del); or drag a node onto another to move it (Ctrl held: copy it). A node cut is dimmed until pasted (Esc cancels). A copy takes the whole subtree as new nodes; a move keeps the node's other parents; a deletion takes the whole subtree. A copy and a deletion show first what they will do.
- **Vault**
  - **Vault upgrade asked first**: a vault written by an older kofrenot is used only once its upgrade is agreed, since the older kofrenot no longer opens it after a change. *Not now* leaves it unused and untouched; *Upgrade and open…* in the main window asks again. Asked once per vault on each computer.
- **App**
  - **Build commit** in Settings > About and the startup log line: `0.4 (4e9c313)`, with `-dirty` for a build with uncommitted changes. The main window still shows the version alone.
  - **Replace a running copy**: starting kofrenot while another build of it runs (another version, commit or uncommitted changes, or another exe) names both, and offers to close the running one and start this one. A copy of 0.3 or older cannot be asked to close: the message says to quit it from the tray.

### Changed
- **Node details**
  - **Rename by clicking the name** in a node's details (or F2); leaving it saves, as Enter does. The ✎ button is gone.
- **Vault**
  - **Vault format 4**, to remove nodes and links, and for views. kofrenot 0.3 does not open a vault written by this version, and offers the update. Vaults of formats 1 to 3 are read as they are.
- **App**
  - **Quit is refused** while a note has unsaved changes or a file is being imported, from the tray or when another copy asks: the window shows why.

## [0.3] - 2026-10-18

*Datasets: files stored in the vault, read on demand.*

### Added
- **Datasets**: a node type holding one file of any kind and size, encrypted in the vault. Chosen on its creation step (or dropped there), then imported again from its details (**Import…**, Ctrl+I, or a file dropped on it) and exported (**Export…**, Ctrl+E, or dragged out). Each import is a new version; files imported on two computers before they synced show a conflict, to keep one version. The file's name, size and date are shown offline; the file itself is read only when viewed or exported. An import shows its progress in percent.
- **Dataset type and viewer**: a dataset's type is its file's extension (*PNG file*, *JSON file*, ...). Texts (txt, md, csv, json, xml, html, yaml, code, ...) are shown in its details, images (png, jpg, gif, bmp, tif, ico) in their own resizable window (**View image**, or a double-click on the file), fitted then zoomed with the mouse wheel or +/- (0 fits again) and moved by dragging, decrypted in memory only: nothing decrypted is written to disk. A long text shows its beginning, and can wrap its lines; other types are exported to be opened.
- **Vault size** in Settings > Vault: its size on disk and its number of files, next to its nodes and links.
- **Thumbnails and icons**: every node shows an icon in the search results, the links and a dataset's details, by its type and for a dataset by its file's kind (image, text, code, audio, video, archive, PDF). An image dataset shows a thumbnail instead, made once at import and stored encrypted in the vault.

### Changed
- **Rows** in the search and the links: highlighted across their width when hovered, the selected one marked by a bar. A click selects a row, a double-click opens its details.
- **Dataset details**: the file next to the node's properties, its buttons under it, the links across the width below.
- **Creation screen**: a new node's type is chosen in a list on the right, each type with its icon, instead of a combo.
- **Vault format 3.** kofrenot 0.2 does not open a vault written by this version, and offers the update. Vaults of formats 1 and 2 are read as they are.

## [0.2] - 2026-10-18

*Notes: link types, notes with content, pinned and recent nodes.*

### Added
- **Directed link types** with a reverse: *contains* / *contained by*, *is a* (alias *is an*) / *has instance*. A link can be typed either way and reads from the node it is seen from.
- **Link type aliases** in Settings > Link types: your own phrases for a link type, either way, stored in the vault.
- **Pinned nodes**: pin a node from its details; pinned nodes are listed while the input box is empty. Stored in the vault.
- **Recent nodes**: the last 10 nodes opened, added or linked on this computer are listed after the pinned ones while the input box is empty.
- **Another copy running**: starting a copy of kofrenot while another one runs (another exe or version) now says so, naming both, instead of silently showing the other.
- **Main window position** (Settings > General): centered on the mouse's monitor (default), at the mouse, or where you left it, as in coursee.
- **Notes**: a node type with Markdown content, edited in its details with a toolbar (bold, italic, heading, list, link) and saved as a new version each time. Edits made on two computers before they synced are shown as a conflict, to keep one version or merge them by hand.

### Changed
- **Creation screen in steps**: one step per new node (its type, and for a note its content), then the link. Nothing is added before the last step; Esc cancels everything.
- The same text has the same size in every window (one type scale: node name, window title, content, secondary text, status, footer).
- **Vault format 2.** kofrenot 0.1 does not open a vault written by this version, and offers the update. Vaults of format 1 are read as they are.
- The local snapshot keeps the changes themselves (snapshot format 3): every change is read again once after the update.

## [0.1] - 2026-10-17

*Application shell; nodes and links typed in one box, stored in an encrypted folder.*

### Added
- **Application shell**, taken from coursee: a main window that hides on close, a tray icon (Show, Settings, Log window, Quit), and a single running copy.
- **Settings**: Appearance (light, dark or follow Windows), Logging (debug logging, log window) and About (version, links, changelog, files), with a search box.
- **Logging**: local rolling file (3 x 1 MB) and a live log window.
- **Window positions** remembered per monitor, and the log window's column widths.
- **Vault**: a folder of encrypted files, chosen in Settings > Vault (*Explore to* opens it). An empty folder becomes a new vault, protected by a pass phrase asked twice; *Remember pass phrase* keeps its key in Windows, *Forget* removes it.
- **Vault format**: a vault and each of its change files carry a format number. A vault written by a newer kofrenot is not opened (or is closed when such a change arrives), and the main window offers to get the latest kofrenot.
- **Nodes and links**: nodes of type *generic* (name, creation date), joined by *relates to* links (alias: *related to*). Several apps can use the same vault at once; changes made elsewhere are read without a restart.
- **Input box** in the main window: `Dune` adds a node, `Dune relates to Frank Herbert` a link and the nodes it needs. While typing, the matching nodes and the links of an exact match are listed, and a preview says what Enter adds. Case and accents are ignored. Homonyms are marked `¹`, `²`, and Up/Down picks one (Tab: the other side of a link).
- **Creation screen**: Enter in the input box shows what will be added before adding it: the type of each new node (*Generic* by default) and the link type, both chosen from the built-in types, and what exists already (a name already used, with its nodes and their types; for a link, whether each side is new). Enter adds, Esc cancels.
- **Node details**: select a node found (or one of its links) with Up/Down, then Enter (or its › button) shows its properties and links instead of the search. From link to link, up to 4 levels, with a breadcrumb to go back; Esc goes back one level.
- **Renaming** a node in its details (F2 or ✎). A rename never overwrites: it lists the names it replaces, so a node renamed on two devices before they synced shows a conflict, with each name offered to keep.
- **Hotkey** Ctrl+Alt+K shows kofrenot from anywhere, changeable in Settings > General. Esc clears the input box, then hides the window.
- **Local snapshot**: each computer keeps the loaded vault in an encrypted cache, so it opens fast.
- **Update check** once a day against GitHub releases, switchable in About.
- **Installer and portable zip** (`build\installer.cmd`), self-contained.

[Unreleased]: https://github.com/dyze/kofrenot/compare/0.18...HEAD
[0.18]: https://github.com/dyze/kofrenot/compare/0.17...0.18
[0.17]: https://github.com/dyze/kofrenot/compare/0.16...0.17
[0.16]: https://github.com/dyze/kofrenot/compare/0.15...0.16
[0.15]: https://github.com/dyze/kofrenot/compare/0.14...0.15
[0.14]: https://github.com/dyze/kofrenot/compare/0.13...0.14
[0.13]: https://github.com/dyze/kofrenot/compare/0.12...0.13
[0.12]: https://github.com/dyze/kofrenot/compare/0.11...0.12
[0.11]: https://github.com/dyze/kofrenot/compare/0.10...0.11
[0.10]: https://github.com/dyze/kofrenot/compare/0.9...0.10
[0.9]: https://github.com/dyze/kofrenot/compare/0.8...0.9
[0.8]: https://github.com/dyze/kofrenot/compare/0.7...0.8
[0.7]: https://github.com/dyze/kofrenot/compare/0.6...0.7
[0.6]: https://github.com/dyze/kofrenot/compare/0.5...0.6
[0.5]: https://github.com/dyze/kofrenot/compare/0.4...0.5
[0.4]: https://github.com/dyze/kofrenot/compare/0.3...0.4
[0.3]: https://github.com/dyze/kofrenot/compare/0.2...0.3
[0.2]: https://github.com/dyze/kofrenot/compare/0.1...0.2
[0.1]: https://github.com/dyze/kofrenot/releases/tag/0.1
