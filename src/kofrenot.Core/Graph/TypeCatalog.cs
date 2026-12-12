using Kofrenot.Core.Fields;

namespace Kofrenot.Core.Graph;

/// <summary>
/// The node and link types offered by the creation screen: the built-in ones (<see cref="BuiltIn"/>),
/// or a vault's, with the user's link types and aliases (<see cref="KnowledgeGraph.Types"/>).
/// </summary>
public sealed class TypeCatalog
{
    public TypeCatalog(IReadOnlyList<NodeType> nodeTypes, IReadOnlyList<LinkType> linkTypes)
    {
        NodeTypes = nodeTypes;
        LinkTypes = linkTypes;
    }

    /// <summary>The type of a new node, unless another one is chosen.</summary>
    public static NodeType Generic { get; } = new("generic", "Generic");

    public static LinkType RelatesTo { get; } = new("relates-to", ["relates to", "related to"]);

    public static LinkType Contains { get; } = new("contains", ["contains"], ["contained by"]);

    public static LinkType IsA { get; } = new("is-a", ["is a", "is an"], ["has instance"]);

    /// <summary>A node with content: Markdown text, edited in its details.</summary>
    public static NodeType Note { get; } = new("note", "Note", [new FieldDefinition("body", "Body", FieldKind.Markdown)]);

    /// <summary>A node with a grid of typed columns, edited in its details (<see cref="Sheets.Sheet"/>).</summary>
    public static NodeType Sheet { get; } = new("sheet", "Sheet", [new FieldDefinition("grid", "Grid", FieldKind.Sheet)]);

    /// <summary>A node with a file of any size, imported and exported from its details.</summary>
    public static NodeType Dataset { get; } = new("dataset", "Dataset", [new FieldDefinition("file", "File", FieldKind.File)]);

    /// <summary>A way to look at the graph: a tree or a list (<see cref="ViewDefinition"/>).</summary>
    public static NodeType View { get; } = new("view", "View", [new FieldDefinition("definition", "Definition", FieldKind.View)]);

    /// <summary>How records of a file are imported as nodes (<see cref="MappingDefinition"/>): made in Imports, never chosen for a node.</summary>
    public static NodeType Mapping { get; } = new("mapping", "Mapping");

    public static TypeCatalog BuiltIn { get; } = new([Generic, Note, Sheet, Dataset, View, Mapping], [RelatesTo, Contains, IsA]);

    public IReadOnlyList<NodeType> NodeTypes { get; }

    public IReadOnlyList<LinkType> LinkTypes { get; }

    /// <summary>The node types a node can be given (the creation screen, Add type…): all but <see cref="Mapping"/>.</summary>
    public IReadOnlyList<NodeType> Chosen => NodeTypes.Where(type => type != Mapping).ToList();

    /// <summary>Every link type, each way it reads: what the creation screen offers.</summary>
    public IReadOnlyList<LinkVerb> Verbs => LinkTypes.SelectMany(type => type.Verbs).ToList();

    /// <summary>The node type with this id, or null when this version does not know it.</summary>
    public NodeType? FindNodeType(string id) => NodeTypes.FirstOrDefault(type => type.Id == id);

    /// <summary>The link type with this id, or null when this version does not know it.</summary>
    public LinkType? FindLinkType(string id) => LinkTypes.FirstOrDefault(type => type.Id == id);

    /// <summary>The name of a node type, or its id when this version does not know it.</summary>
    public string NodeTypeName(string id) => FindNodeType(id)?.Name ?? id;

    /// <summary>
    /// How a link reads from one of its nodes: "contains" from its <see cref="Link.From"/> node,
    /// "contained by" from its <see cref="Link.To"/> node. Its type's id when this version does not know it.
    /// </summary>
    public string LinkName(Link link, Guid seenFrom) => VerbOf(link, seenFrom)?.Name ?? link.Type;

    /// <summary>The way a link reads from one of its nodes; null when this version does not know its type.</summary>
    public LinkVerb? VerbOf(Link link, Guid seenFrom) =>
        FindLinkType(link.Type) is { } type ? new LinkVerb(type, IsReverse: !type.IsSymmetric && seenFrom != link.From) : null;
}
