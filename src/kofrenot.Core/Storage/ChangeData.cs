using System.Diagnostics.CodeAnalysis;
using Kofrenot.Core.Fields;
using Kofrenot.Core.Graph;

namespace Kofrenot.Core.Storage;

/// <summary>
/// A change as JSON, in a change file (<see cref="ChangeCodec"/>) or in the snapshot
/// (<see cref="SnapshotStore"/>): its format, its operation, and the part that operation uses.
/// <see cref="OldestReader"/> and <see cref="OldestWriter"/> are the oldest formats that may read it and write
/// to its vault (<see cref="VaultFormat"/>); its format when null.
/// </summary>
internal sealed partial record ChangeData(
    int Format,
    string Op,
    DateTimeOffset At,
    Node? Node = null,
    ChangeData.LinkData? Link = null,
    ChangeData.RenameData? Rename = null,
    ChangeData.AliasData? Alias = null,
    ChangeData.PinData? Pin = null,
    ChangeData.NoteData? Note = null,
    ChangeData.DatasetData? Dataset = null,
    ChangeData.ViewData? View = null,
    List<Guid>? Removes = null,
    ChangeData.VaultNameData? Vault = null,
    ChangeData.RetypeData? Retype = null,
    ChangeData.MemberData? Member = null,
    ChangeData.MemberRemovalData? MemberRemoval = null,
    ChangeData.LinkTypeData? LinkType = null,
    ChangeData.ColorData? Color = null,
    ChangeData.NodeTypeData? NodeType = null,
    ChangeData.AddTypeData? AddType = null,
    ChangeData.RemoveTypeData? RemoveType = null,
    ChangeData.FieldData? Field = null,
    ChangeData.PlaceData? Place = null,
    ChangeData.MappingData? Mapping = null,
    ChangeData.NoteData? Sheet = null,
    int? OldestReader = null,
    int? OldestWriter = null)
{
    private const string NodeAddedOp = "addNode";
    private const string LinkAddedOp = "addLink";
    private const string NodeRenamedOp = "renameNode";
    private const string AliasAddedOp = "addAlias";
    private const string RemoveOp = "remove";
    private const string NodePinnedOp = "pinNode";
    private const string NoteEditedOp = "editNote";
    private const string SheetEditedOp = "editSheet";
    private const string DatasetEditedOp = "editDataset";
    private const string ViewEditedOp = "editView";
    private const string MappingEditedOp = "editMapping";
    private const string VaultNamedOp = "nameVault";
    private const string NodeRetypedOp = "retypeNode";
    private const string MemberAddedOp = "addMember";
    private const string MemberRemovedOp = "removeMember";
    private const string LinkTypeDefinedOp = "defineLinkType";
    private const string NodeColoredOp = "colorNode";
    private const string NodeTypeDefinedOp = "defineNodeType";
    private const string NodeTypeAddedOp = "addNodeType";
    private const string NodeTypeRemovedOp = "removeNodeType";
    private const string FieldSetOp = "setField";
    private const string NodesPlacedOp = "placeNodes";

    /// <summary>The change as written by this kofrenot: in <see cref="VaultFormat.Current"/>, with its levels.</summary>
    public static ChangeData From(Change change) =>
        Of(change) with { OldestReader = VaultFormat.OldestReader, OldestWriter = VaultFormat.OldestWriter };

    private static ChangeData Of(Change change) => change switch
    {
        NodeAdded added => new(VaultFormat.Current, NodeAddedOp, added.At, Node: added.Node),
        LinkAdded added => new(VaultFormat.Current, LinkAddedOp, added.At, Link: LinkData.Of(added.Link)),
        NodeRenamed renamed => new(VaultFormat.Current, NodeRenamedOp, renamed.At, Rename: new RenameData(renamed.Node, renamed.Name, [.. renamed.Replaces])),
        AliasAdded alias => new(VaultFormat.Current, AliasAddedOp, alias.At, Alias: new AliasData(alias.LinkType, alias.IsReverse, alias.Phrase)),
        ChangesRemoved removal => new(VaultFormat.Current, RemoveOp, removal.At, Removes: [.. removal.Removes]),
        NodePinned pin => new(VaultFormat.Current, NodePinnedOp, pin.At, Pin: new PinData(pin.Node)),
        NoteEdited note => new(VaultFormat.Current, NoteEditedOp, note.At, Note: new NoteData(note.Node, [.. note.Replaces])),
        SheetEdited sheet => new(VaultFormat.Current, SheetEditedOp, sheet.At, Sheet: new NoteData(sheet.Node, [.. sheet.Replaces])),
        DatasetEdited dataset => new(VaultFormat.Current, DatasetEditedOp, dataset.At, Dataset: new DatasetData(dataset.Node, FileData.From(dataset.File), [.. dataset.Replaces])),
        ViewEdited view => new(VaultFormat.Current, ViewEditedOp, view.At, View: ViewData.From(view)),
        MappingEdited mapping => new(VaultFormat.Current, MappingEditedOp, mapping.At, Mapping: MappingData.From(mapping)),
        VaultNamed name => new(VaultFormat.Current, VaultNamedOp, name.At, Vault: new VaultNameData(name.Name, [.. name.Replaces])),
        NodeRetyped retype => new(VaultFormat.Current, NodeRetypedOp, retype.At, Retype: new RetypeData(retype.Node, retype.Type, [.. retype.Replaces])),
        MemberAdded added => new(VaultFormat.Current, MemberAddedOp, added.At, Member: MemberData.From(added)),
        MemberRemoved removed => new(VaultFormat.Current, MemberRemovedOp, removed.At, MemberRemoval: new MemberRemovalData(removed.Account, removed.Signature)),
        LinkTypeDefined defined => new(VaultFormat.Current, LinkTypeDefinedOp, defined.At, LinkType: LinkTypeData.From(defined)),
        NodeColored color => new(VaultFormat.Current, NodeColoredOp, color.At, Color: new ColorData(color.Node, color.Color, [.. color.Replaces])),
        NodeTypeDefined defined => new(VaultFormat.Current, NodeTypeDefinedOp, defined.At, NodeType: NodeTypeData.From(defined)),
        NodeTypeAdded added => new(VaultFormat.Current, NodeTypeAddedOp, added.At, AddType: new AddTypeData(added.Node, added.Type)),
        NodeTypeRemoved removed => new(VaultFormat.Current, NodeTypeRemovedOp, removed.At, RemoveType: new RemoveTypeData(removed.Node, [.. removed.Removes])),
        FieldSet field => new(VaultFormat.Current, FieldSetOp, field.At, Field: FieldData.From(field)),
        NodesPlaced placed => new(VaultFormat.Current, NodesPlacedOp, placed.At, Place: PlaceData.From(placed)),
        _ => throw new ArgumentOutOfRangeException(nameof(change), change.GetType().Name, "Unknown change"),
    };

    /// <summary>The oldest format that may write to the vault of this change.</summary>
    public int OldestWriterOrFormat => OldestWriter ?? Format;

    /// <summary>
    /// The change; null when written by a newer kofrenot in a way this one does not know (an
    /// operation, or what it applies to), so skipped. In a newer change, or in the snapshot
    /// (<paramref name="unknownKinds"/>), a field of a kind this version does not know is kept as
    /// <see cref="FieldKind.Unknown"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">Not valid, or an unknown or incomplete change of a format this kofrenot writes.</exception>
    /// <exception cref="NewerVaultFormatException">Written by a newer kofrenot, which this one may not read.</exception>
    public Change? ToChange(Guid id, bool unknownKinds = false)
    {
        if (Format < 1 || !VaultFormat.IsLevel(OldestReader, Format) || !VaultFormat.IsLevel(OldestWriter, Format))
        {
            throw new InvalidDataException($"Change format {Format} (oldest reader {OldestReader}, oldest writer {OldestWriter}) is not valid");
        }

        VaultFormat.EnsureSupported(Format, OldestReader);
        var newer = Format > VaultFormat.Current;
        return Decode(id, unknownKinds || newer) ?? (newer ? null : throw new InvalidDataException($"Unknown or incomplete change '{Op}'"));
    }

    private Change? Decode(Guid id, bool unknownKinds) =>
        Op switch
        {
            NodeAddedOp when IsComplete(Node) => new NodeAdded(id, At, Node),
            LinkAddedOp when Link?.ToLink() is { } link => new LinkAdded(id, At, link),
            NodeRenamedOp when IsComplete(Rename) => new NodeRenamed(id, At, Rename.Node, Rename.Name!, Rename.Replaces!),
            AliasAddedOp when IsComplete(Alias) => new AliasAdded(id, At, Alias.LinkType!, Alias.Reverse, Alias.Phrase!),
            RemoveOp when Removes is { Count: > 0 } => new ChangesRemoved(id, At, Removes),
            NodePinnedOp when Pin is not null && Pin.Node != Guid.Empty => new NodePinned(id, At, Pin.Node),
            NoteEditedOp when Note is { Replaces: not null } && Note.Node != Guid.Empty => new NoteEdited(id, At, Note.Node, Note.Replaces),
            SheetEditedOp when Sheet is { Replaces: not null } && Sheet.Node != Guid.Empty => new SheetEdited(id, At, Sheet.Node, Sheet.Replaces),
            DatasetEditedOp when Dataset is { File: { } file, Replaces: { } replaces } && Dataset.Node != Guid.Empty && IsComplete(file)
                => new DatasetEdited(id, At, Dataset.Node, file.ToFile(), replaces),
            ViewEditedOp when View is { Replaces: { } replaces } && View.Node != Guid.Empty && View.ToDefinition() is { } definition
                => new ViewEdited(id, At, View.Node, definition, replaces),
            MappingEditedOp when Mapping?.ToChange(id, At) is { } mapping => mapping,
            VaultNamedOp when Vault is { Name: { } name, Replaces: { } replaces } && !string.IsNullOrWhiteSpace(name)
                => new VaultNamed(id, At, name, replaces),
            NodeRetypedOp when Retype is { Type: { Length: > 0 } type, Replaces: { Count: > 0 } replaces } && Retype.Node != Guid.Empty
                => new NodeRetyped(id, At, Retype.Node, type, replaces),
            MemberAddedOp when Member?.ToMember() is { } member && Member.Signature is { Length: > 0 } signature => new MemberAdded(id, At, member, signature),
            MemberRemovedOp when MemberRemoval is { Signature: { Length: > 0 } signature } && MemberRemoval.Account != Guid.Empty
                => new MemberRemoved(id, At, MemberRemoval.Account, signature),
            LinkTypeDefinedOp when LinkType?.ToChange(id, At, unknownKinds) is { } defined => defined,
            NodeColoredOp when Color is { Replaces: { } replaces } && Color.Node != Guid.Empty && Color.Color is null or { Length: > 0 }
                => new NodeColored(id, At, Color.Node, Color.Color, replaces),
            NodeTypeDefinedOp when NodeType?.ToChange(id, At, unknownKinds) is { } defined => defined,
            NodeTypeAddedOp when AddType is { Type: { Length: > 0 } type } && AddType.Node != Guid.Empty => new NodeTypeAdded(id, At, AddType.Node, type),
            NodeTypeRemovedOp when RemoveType is { Removes: { Count: > 0 } removes } && RemoveType.Node != Guid.Empty
                => new NodeTypeRemoved(id, At, RemoveType.Node, removes),
            FieldSetOp when Field?.ToChange(id, At, unknownKinds) is { } field => field,
            NodesPlacedOp when Place?.ToChange(id, At) is { } placed => placed,
            _ => null,
        };

    // JSON can leave out any field, whatever the types say.
    private static bool IsComplete([NotNullWhen(true)] Node? node) =>
        node is not null && node.Id != Guid.Empty && !string.IsNullOrEmpty(node.Type) && !string.IsNullOrWhiteSpace(node.Name);


    private static bool IsComplete([NotNullWhen(true)] RenameData? rename) =>
        rename is { Name: not null, Replaces.Count: > 0 } && rename.Node != Guid.Empty && !string.IsNullOrWhiteSpace(rename.Name);

    private static bool IsComplete([NotNullWhen(true)] AliasData? alias) =>
        alias is not null && !string.IsNullOrEmpty(alias.LinkType) && !string.IsNullOrWhiteSpace(alias.Phrase);

    private static bool IsComplete(FileData file) =>
        file is { Name: not null, Sha256: not null }
        && !string.IsNullOrWhiteSpace(file.Name)
        && file.Size >= 0
        && file.Sha256.Length == 64 && file.Sha256.All(char.IsAsciiHexDigitLower);

    /// <summary>
    /// <c>"link": { "id": "…", "type": "contains", "from": "…", "to": "…", "created": "…" }</c>; <c>"separate": true</c>
    /// for a link added beside others of its type between the same nodes, not a copy of them (since format 11).
    /// </summary>
    internal sealed record LinkData(Guid Id, string? Type, Guid From, Guid To, DateTimeOffset Created, bool? Separate = null)
    {
        public static LinkData Of(Link link) => new(link.Id, link.Type, link.From, link.To, link.Created, link.IsSeparate ? true : null);

        /// <summary>The link, or null when incomplete.</summary>
        public Link? ToLink() =>
            Id != Guid.Empty && !string.IsNullOrEmpty(Type) && From != Guid.Empty && To != Guid.Empty
                ? new Link(Id, Type, From, To, Created, Separate == true)
                : null;
    }

    /// <summary><c>"rename": { "node": "…", "name": "…", "replaces": ["…"] }</c></summary>
    internal sealed record RenameData(Guid Node, string? Name, List<Guid>? Replaces);

    /// <summary><c>"alias": { "linkType": "contains", "reverse": true, "phrase": "is in" }</c></summary>
    internal sealed record AliasData(string? LinkType, bool Reverse, string? Phrase);

    /// <summary><c>"pin": { "node": "…" }</c></summary>
    internal sealed record PinData(Guid Node);

    /// <summary><c>"note": { "node": "…", "replaces": ["…"] }</c> (a sheet's: <c>"sheet"</c>); the content is in the file named by the change id.</summary>
    internal sealed record NoteData(Guid Node, List<Guid>? Replaces);

    /// <summary>
    /// <c>"dataset": { "node": "…", "file": { "name": "…", "size": 1, "sha256": "…" }, "replaces": ["…"] }</c>;
    /// the file's content is in the file named by the change id.
    /// </summary>
    internal sealed record DatasetData(Guid Node, FileData? File, List<Guid>? Replaces);

    /// <summary>
    /// <c>"view": { "node": "…", "display": "tree", "query": { "root": "…", "linkType": "contains" }, "replaces": ["…"] }</c>,
    /// a tree's <c>"order": { "field": "…" }</c> when its children are sorted by a qualifier (since format 11),
    /// or <c>"display": "flat", "query": { "nodeType": "note" }</c>, or <c>"display": "graph"</c> (<see cref="GraphQueryData"/>),
    /// or <c>"display": "query"</c> (<see cref="QueryViewData"/>, since format 12).
    /// </summary>
    internal sealed record ViewData(Guid Node, string? Display, QueryData? Query, List<Guid>? Replaces, OrderData? Order = null)
    {
        private const string Tree = "tree";
        private const string Flat = "flat";
        private const string Graph = "graph";
        private const string QueryDisplay = "query";

        public static ViewData From(ViewEdited view) => view.Definition switch
        {
            TreeDefinition tree => new(view.Node, Tree, new QueryData(tree.Root, tree.LinkType), [.. view.Replaces], tree.Order is { } order ? new OrderData(order) : null),
            FlatDefinition flat => new(view.Node, Flat, new QueryData(NodeType: flat.NodeType), [.. view.Replaces]),
            GraphDefinition graph => new(view.Node, Graph, GraphQueryData.From(graph), [.. view.Replaces]),
            QueryDefinition query => new(view.Node, QueryDisplay, QueryViewData.From(query), [.. view.Replaces]),
            _ => throw new ArgumentOutOfRangeException(nameof(view), view.Definition.GetType().Name, "Unknown view definition"),
        };

        /// <summary>The definition, or null when incomplete.</summary>
        public ViewDefinition? ToDefinition() => (Display, Query) switch
        {
            (Tree, { Root: { } root, LinkType: { } linkType }) when root != Guid.Empty && linkType.Length > 0 && Order is null or { Field.Length: > 0 }
                => new TreeDefinition(root, linkType, Order?.Field),
            (Flat, { NodeType: { } nodeType }) when nodeType.Length > 0 => new FlatDefinition(nodeType),
            (Graph, { } query) => GraphQueryData.ToDefinition(query),
            (QueryDisplay, { } query) => QueryViewData.ToDefinition(query),
            _ => null,
        };
    }

    /// <summary>
    /// A graph's query: <c>{ "root": "…", "depth": 3, "layout": "layered", "links": [{ "type": "parent-of", "role": "down" }],
    /// "nodeTypes": ["…"], "fields": ["Born"] }</c>; no node type for any.
    /// </summary>
    internal static class GraphQueryData
    {
        public static QueryData From(GraphDefinition graph) => new(
            graph.Root,
            Depth: graph.Depth,
            Layout: graph.Layout.ToString().ToLowerInvariant(),
            Links: [.. graph.Links.Select(link => new GraphLinkData(link.LinkType, link.Role.ToString().ToLowerInvariant()))],
            NodeTypes: [.. graph.NodeTypes],
            Fields: [.. graph.Fields]);

        /// <summary>The definition, or null when incomplete: no root, a depth out of range, no link, or a link incomplete.</summary>
        public static GraphDefinition? ToDefinition(QueryData query)
        {
            if (query is not { Root: { } root, Depth: { } depth, Links: { Count: > 0 } links } || root == Guid.Empty
                || depth is < GraphDefinition.MinDepth or > GraphDefinition.MaxDepth
                || !TryParse(query.Layout, out GraphLayoutKind layout)
                || (query.NodeTypes ?? []).Any(string.IsNullOrEmpty) || (query.Fields ?? []).Any(string.IsNullOrWhiteSpace))
            {
                return null;
            }

            var parsed = links.Select(link => link is { Type: { Length: > 0 } type } && TryParse(link.Role, out GraphRole role) ? new GraphLink(type, role) : null).ToList();
            return parsed.Any(link => link is null) ? null : new GraphDefinition(root, depth, layout, parsed!, query.NodeTypes ?? [], query.Fields ?? []);
        }

        private static bool TryParse<T>(string? text, out T value)
            where T : struct, Enum =>
            Enum.TryParse(text, ignoreCase: true, out value) && Enum.IsDefined(value) && !char.IsDigit(text![0]);
    }

    /// <summary>
    /// A query view's query: <c>{ "nodeType": "book", "linkType": "read", "reverse": true, "node": "…",
    /// "qualifiers": [{ "field": "date", "value": "2026" }], "columns": [{ "type": "wrote", "reverse": true }, { "qualifier": "date" }] }</c>;
    /// no node type for any, no node for any.
    /// </summary>
    internal static class QueryViewData
    {
        public static QueryData From(QueryDefinition query) => new(
            LinkType: query.LinkType,
            NodeType: query.NodeType,
            Reverse: query.Reverse,
            Node: query.Node,
            Qualifiers: [.. query.Qualifiers.Select(qualifier => new QualifierData(qualifier.Field, qualifier.Value))],
            Columns: [.. query.Columns.Select(DataOf)]);

        /// <summary>The definition, or null when incomplete: no link type, or a qualifier or a column incomplete.</summary>
        public static QueryDefinition? ToDefinition(QueryData query)
        {
            var columns = (query.Columns ?? []).Select(ColumnOf).ToList();
            if (query is not { LinkType.Length: > 0 } || query.NodeType is { Length: 0 } || query.Node == Guid.Empty
                || (query.Qualifiers ?? []).Any(qualifier => qualifier is not { Field.Length: > 0, Value: not null })
                || columns.Any(column => column is null))
            {
                return null;
            }

            return new QueryDefinition(
                query.NodeType,
                query.LinkType,
                query.Reverse ?? false,
                query.Node,
                [.. (query.Qualifiers ?? []).Select(qualifier => new QualifierFilter(qualifier!.Field!, qualifier.Value!))],
                [.. columns.OfType<ViewColumn>()]);
        }

        private static ColumnData DataOf(ViewColumn column) => column switch
        {
            LinkColumn link => new ColumnData(Type: link.LinkType, Reverse: link.Reverse),
            FieldColumn field => new ColumnData(Owner: field.Owner, Field: field.Field),
            QualifierColumn qualifier => new ColumnData(Qualifier: qualifier.Field),
            _ => throw new ArgumentOutOfRangeException(nameof(column)),
        };

        // A column of one kind only, complete; null otherwise.
        private static ViewColumn? ColumnOf(ColumnData? column) => column switch
        {
            { Type.Length: > 0, Owner: null, Field: null, Qualifier: null } => new LinkColumn(column.Type, column.Reverse ?? false),
            { Owner.Length: > 0, Field.Length: > 0, Type: null, Qualifier: null } => new FieldColumn(column.Owner, column.Field),
            { Qualifier.Length: > 0, Type: null, Owner: null, Field: null } => new QualifierColumn(column.Qualifier),
            _ => null,
        };
    }

    /// <summary><c>{ "field": "date", "value": "2026" }</c>: a qualifier a query view's links must match.</summary>
    internal sealed record QualifierData(string? Field, string? Value);

    /// <summary>
    /// A query view's column, of one kind: the nodes linked, <c>{ "type": "wrote", "reverse": true }</c>; a field of the node,
    /// <c>{ "owner": "book", "field": "published" }</c>; a qualifier of the link found, <c>{ "qualifier": "date" }</c>.
    /// </summary>
    internal sealed record ColumnData(string? Type = null, bool? Reverse = null, string? Owner = null, string? Field = null, string? Qualifier = null);

    /// <summary><c>"order": { "field": "…" }</c>: the qualifier a tree's children are sorted by.</summary>
    internal sealed record OrderData(string? Field);

    /// <summary><c>{ "type": "parent-of", "role": "down" }</c>: <c>down</c>, <c>up</c>, <c>beside</c> or <c>free</c>.</summary>
    internal sealed record GraphLinkData(string? Type, string? Role);

    /// <summary><c>"place": { "view": "…", "positions": [{ "node": "…", "x": 120, "y": -40 }] }</c></summary>
    internal sealed record PlaceData(Guid View, List<PositionData?>? Positions)
    {
        public static PlaceData From(NodesPlaced placed) =>
            new(placed.View, [.. placed.Positions.Select(position => new PositionData(position.Node, position.X, position.Y))]);

        /// <summary>The change, or null when incomplete: no view, no position, or a position with no node.</summary>
        public NodesPlaced? ToChange(Guid id, DateTimeOffset at) =>
            View != Guid.Empty && Positions is { Count: > 0 } positions && positions.All(position => position is not null && position.Node != Guid.Empty)
                ? new NodesPlaced(id, at, View, [.. positions.Select(position => new NodePosition(position!.Node, position.X, position.Y))])
                : null;
    }

    /// <summary><c>{ "node": "…", "x": 120, "y": -40 }</c></summary>
    internal sealed record PositionData(Guid Node, double X, double Y);

    /// <summary><c>"retype": { "node": "…", "type": "note", "replaces": ["…"] }</c></summary>
    internal sealed record RetypeData(Guid Node, string? Type, List<Guid>? Replaces);

    /// <summary><c>"color": { "node": "…", "color": "yellow", "replaces": [] }</c>; a null colour takes it away.</summary>
    internal sealed record ColorData(Guid Node, string? Color, List<Guid>? Replaces);

    /// <summary>
    /// <c>"linkType": { "id": "…", "name": "wrote", "reverse": "written by", "fields": [{ "id": "…", "name": "Date", "kind": "date" }], "replaces": [] }</c>;
    /// no reverse when symmetric, no fields before format 11.
    /// </summary>
    internal sealed record LinkTypeData(string? Id, string? Name, string? Reverse, List<Guid>? Replaces, List<FieldDefinitionData>? Fields = null)
    {
        public static LinkTypeData From(LinkTypeDefined defined) =>
            new(defined.LinkType, defined.Name, defined.ReverseName, [.. defined.Replaces], [.. defined.Fields.Select(FieldDefinitionData.From)]);

        /// <summary>The change, or null when incomplete: a field incomplete, or two fields with one id.</summary>
        public LinkTypeDefined? ToChange(Guid id, DateTimeOffset at, bool unknownKinds) =>
            Id is { Length: > 0 } && !string.IsNullOrWhiteSpace(Name) && Replaces is not null && Reverse is null or { Length: > 0 }
            && FieldDefinitionData.ToDefinitions(Fields ?? [], unknownKinds) is { } fields
                ? new LinkTypeDefined(id, at, Id, Name, Reverse, fields, Replaces)
                : null;
    }

    /// <summary>
    /// <c>"nodeType": { "id": "…", "name": "Person", "icon": "Contact", "color": "blue", "fields": [{ "id": "…", "name": "Born", "kind": "date" }],
    /// "replaces": [] }</c>; a choice's field has its <c>"choices"</c>.
    /// </summary>
    internal sealed record NodeTypeData(string? Id, string? Name, string? Icon, string? Color, List<FieldDefinitionData>? Fields, List<Guid>? Replaces)
    {
        public static NodeTypeData From(NodeTypeDefined defined) =>
            new(defined.NodeType, defined.Name, defined.Icon, defined.Color, [.. defined.Fields.Select(FieldDefinitionData.From)], [.. defined.Replaces]);

        /// <summary>The change, or null when incomplete: a field incomplete, or two fields with one id.</summary>
        public NodeTypeDefined? ToChange(Guid id, DateTimeOffset at, bool unknownKinds)
        {
            if (Id is not { Length: > 0 } || string.IsNullOrWhiteSpace(Name) || Fields is null || Replaces is null
                || Icon is { Length: 0 } || Color is { Length: 0 })
            {
                return null;
            }

            return FieldDefinitionData.ToDefinitions(Fields, unknownKinds) is { } fields
                ? new NodeTypeDefined(id, at, Id, Name, Icon, Color, fields, Replaces)
                : null;
        }
    }

    /// <summary><c>{ "id": "…", "name": "Format", "kind": "choice", "choices": ["Novel", "Short story"] }</c></summary>
    internal sealed record FieldDefinitionData(string? Id, string? Name, string? Kind, List<string>? Choices = null)
    {
        public static FieldDefinitionData From(FieldDefinition field) =>
            new(field.Id, field.Name, FieldKinds.NameOf(field.Kind), field.Kind == FieldKind.Choice ? [.. field.Choices] : null);

        /// <summary>The fields of a type, or null when one is incomplete, or two have one id.</summary>
        public static List<FieldDefinition>? ToDefinitions(IReadOnlyList<FieldDefinitionData?> fields, bool unknownKinds)
        {
            var definitions = fields.Select(field => field?.ToDefinition(unknownKinds)).OfType<FieldDefinition>().ToList();
            return definitions.Count < fields.Count || definitions.DistinctBy(field => field.Id).Count() < definitions.Count ? null : definitions;
        }

        /// <summary>The field, or null when incomplete. A kind this version does not know is kept as <see cref="FieldKind.Unknown"/> when <paramref name="unknownKinds"/>.</summary>
        public FieldDefinition? ToDefinition(bool unknownKinds) =>
            Id is { Length: > 0 } && !string.IsNullOrWhiteSpace(Name) && FieldKinds.Parse(Kind, unknownKinds) is { } kind
            && kind switch
            {
                FieldKind.Choice => Choices is not null && Choices.All(choice => !string.IsNullOrWhiteSpace(choice)),
                FieldKind.Unknown => true,
                _ => Choices is null,
            }
                ? new FieldDefinition(Id, Name, kind, kind == FieldKind.Choice ? Choices! : [])
                : null;
    }

    /// <summary><c>"addType": { "node": "…", "type": "…" }</c></summary>
    internal sealed record AddTypeData(Guid Node, string? Type);

    /// <summary><c>"removeType": { "node": "…", "removes": ["…"] }</c></summary>
    internal sealed record RemoveTypeData(Guid Node, List<Guid>? Removes);

    /// <summary>
    /// <c>"field": { "node": "…", "owner": "&lt;type id&gt;", "id": "…", "name": "Born", "kind": "date", "value": "1920-10-08", "replaces": [] }</c>;
    /// <c>"link"</c> instead of <c>"node"</c> for a link's (a qualifier), exactly one of the two;
    /// <c>"owner": "own"</c> for a field of the holder's own, no value to clear it. An image has a
    /// <c>"file": { "name": "…", "size": 1, "sha256": "…" }</c> instead of a value, and the
    /// <c>"content"</c> change whose file it keeps when not its own.
    /// </summary>
    internal sealed record FieldData(Guid? Node, string? Owner, string? Id, string? Name, string? Kind, string? Value, List<Guid>? Replaces, FileData? File = null, Guid? Content = null, Guid? Link = null)
    {
        public static FieldData From(FieldSet field) => new(
            field.Holder.IsLink ? null : field.Holder.Id,
            field.Owner,
            field.Field,
            field.Name,
            FieldKinds.NameOf(field.Kind),
            field.Value,
            [.. field.Replaces],
            field.File is { } file ? FileData.From(file) : null,
            field.Content,
            field.Holder.IsLink ? field.Holder.Id : null);

        /// <summary>
        /// The change, or null when incomplete (no node or link, or both), or with a value its kind does not write. A kind this
        /// version does not know is kept as <see cref="FieldKind.Unknown"/> when <paramref name="unknownKinds"/>, its value as text only.
        /// </summary>
        public FieldSet? ToChange(Guid id, DateTimeOffset at, bool unknownKinds)
        {
            if (HolderOf(Node, Link) is not { } holder || Owner is not { Length: > 0 } || Id is not { Length: > 0 } || string.IsNullOrWhiteSpace(Name)
                || FieldKinds.Parse(Kind, unknownKinds) is not { } kind || Replaces is null)
            {
                return null;
            }

            if (kind == FieldKind.Unknown)
            {
                return new FieldSet(id, at, holder, Owner, Id, Name, kind, Value is { Length: > 0 } ? Value : null, Replaces);
            }

            return HasValueOf(kind) ? new FieldSet(id, at, holder, Owner, Id, Name, kind, Value, Replaces, File?.ToFile(), Content) : null;
        }

        private static FieldHolder? HolderOf(Guid? node, Guid? link) => (node, link) switch
        {
            ({ } id, null) when id != Guid.Empty => FieldHolder.OfNode(id),
            (null, { } id) when id != Guid.Empty => FieldHolder.OfLink(id),
            _ => (FieldHolder?)null,
        };

        // An image has a file or none (its content only with a file), the other kinds a value they write or none.
        private bool HasValueOf(FieldKind kind) => kind == FieldKind.Image
            ? Value is null && (File is null ? Content is null : IsComplete(File) && Content != Guid.Empty)
            : File is null && Content is null && (Value is null || FieldValue.IsValid(kind, Value));
    }

    /// <summary><c>"vault": { "name": "Personal", "replaces": ["…"] }</c></summary>
    internal sealed record VaultNameData(string? Name, List<Guid>? Replaces);

    /// <summary><c>"memberRemoval": { "account": "…", "signature": "…" }</c></summary>
    internal sealed record MemberRemovalData(Guid Account, byte[]? Signature);

    /// <summary><c>"member": { "account": "…", "identity": "…", "publicKey": "…", "email": "…", "role": "writer", "signingKey": "…", "signature": "…" }</c></summary>
    internal sealed record MemberData(Guid Account, Guid Identity, byte[]? PublicKey, string? Email, string? Role, byte[]? SigningKey = null, byte[]? Signature = null)
    {
        public static MemberData From(MemberAdded added) =>
            new(added.Member.Account, added.Member.Identity, added.Member.PublicKey, added.Member.Email, added.Member.Role.ToString().ToLowerInvariant(), added.Member.SigningKey, added.Signature);

        /// <summary>The member, or null when incomplete.</summary>
        public VaultMember? ToMember() =>
            Account != Guid.Empty && Identity != Guid.Empty && PublicKey is { Length: > 0 } && !string.IsNullOrWhiteSpace(Email)
            && Enum.TryParse<MemberRole>(Role, ignoreCase: true, out var role) && Enum.IsDefined(role)
                ? new VaultMember(Account, Identity, PublicKey, Email, role, SigningKey)
                : null;
    }

    /// <summary><c>"query": { "root": "…", "linkType": "contains" }</c> or <c>"query": { "nodeType": "note" }</c>, or a graph's (<see cref="GraphQueryData"/>).</summary>
    internal sealed record QueryData(
        Guid? Root = null,
        string? LinkType = null,
        string? NodeType = null,
        int? Depth = null,
        string? Layout = null,
        List<GraphLinkData>? Links = null,
        List<string>? NodeTypes = null,
        List<string>? Fields = null,
        bool? Reverse = null,
        Guid? Node = null,
        List<QualifierData?>? Qualifiers = null,
        List<ColumnData?>? Columns = null);

    /// <summary><c>"file": { "name": "survey.csv", "size": 52430, "sha256": "9f86…08" }</c></summary>
    internal sealed record FileData(string? Name, long Size, string? Sha256)
    {
        public static FileData From(DatasetFile file) => new(file.Name, file.Size, file.Sha256);

        public DatasetFile ToFile() => new(Name!, Size, Sha256!);
    }
}
