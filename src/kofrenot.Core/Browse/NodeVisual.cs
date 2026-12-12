using Kofrenot.Core.Datasets;
using Kofrenot.Core.Graph;

namespace Kofrenot.Core.Browse;

/// <summary>The icon of a node: by its type, for a dataset by its file's category, for a view by how it shows (a flat one as a list).</summary>
public enum NodeIcon
{
    Generic,
    Note,
    Sheet,
    File,
    Image,
    Text,
    Code,
    DataObject,
    Audio,
    Video,
    Archive,
    Pdf,
    View,
    List,
    Import,
}

/// <summary>
/// How a node is pictured in the rows (search, links, views) and a dataset's details: its icon,
/// and the version whose thumbnail replaces it once read (<see cref="Thumbnail"/>; the icon stays
/// while it is missing): an image dataset's latest, else its first image field's (in the order of
/// its fields), with the node's colour (<see cref="Color"/>). A node of a type of the user's has
/// that type's icon (<see cref="TypeIcon"/>, one of <see cref="TypeIcons"/>), and its colour unless
/// the node has one.
/// </summary>
public sealed record NodeVisual(NodeIcon Icon, Guid? Thumbnail = null, NodeColor Color = NodeColor.None, string? TypeIcon = null)
{
    public static NodeVisual Of(KnowledgeGraph graph, Node node)
    {
        var versions = node.Type == TypeCatalog.Dataset.Id ? graph.DatasetVersionsOf(node.Id) : [];
        var color = graph.ColorOf(node.Id);
        if (versions.Count == 0)
        {
            var type = graph.NodeTypes.Find(node.Type)?.Type;
            var ofType = type is null ? OfType(node.Type) : Of(type);
            return ofType with
            {
                Icon = IsFlatView(graph, node) ? NodeIcon.List : ofType.Icon,
                Thumbnail = ImageFieldOf(graph, node),
                Color = color == NodeColor.None ? ofType.Color : color,
            };
        }

        var file = versions[^1].File;
        return new NodeVisual(IconOf(DatasetType.Of(file).Category), DatasetType.HasThumbnail(file) ? versions[^1].Id : ImageFieldOf(graph, node), color);
    }

    // A view whose latest definition lists nodes: every one of a type, or those a query finds.
    private static bool IsFlatView(KnowledgeGraph graph, Node node) =>
        node.Type == TypeCatalog.View.Id && graph.ViewVersionsOf(node.Id) is [.., { Definition: FlatDefinition or QueryDefinition }];

    // The fields are ordered only for a node with an image: most have none, and every row asks.
    private static Guid? ImageFieldOf(KnowledgeGraph graph, Node node) =>
        graph.FieldsOf(node.Id).Any(field => field.Shown.Image is not null)
            ? NodeFields.Of(graph, node.Id).Select(field => field.Image?.Image?.Id).FirstOrDefault(image => image is not null)
            : null;

    /// <summary>A node type as it is chosen (the creation screen, Add type…): its icon, and for a type of the user's its own icon and colour.</summary>
    public static NodeVisual Of(NodeType type) => OfType(type.Id) with { TypeIcon = TypeIcons.Find(type.Icon), Color = type.Color };

    /// <summary>The icon of a node type alone, by its id (a node without file).</summary>
    public static NodeVisual OfType(string typeId) => new(typeId switch
    {
        _ when typeId == TypeCatalog.Note.Id => NodeIcon.Note,
        _ when typeId == TypeCatalog.Sheet.Id => NodeIcon.Sheet,
        _ when typeId == TypeCatalog.Dataset.Id => NodeIcon.File,
        _ when typeId == TypeCatalog.View.Id => NodeIcon.View,
        _ when typeId == TypeCatalog.Mapping.Id => NodeIcon.Import,
        _ => NodeIcon.Generic,
    });

    private static NodeIcon IconOf(DatasetCategory category) => category switch
    {
        DatasetCategory.Image => NodeIcon.Image,
        DatasetCategory.Text => NodeIcon.Text,
        DatasetCategory.Code => NodeIcon.Code,
        DatasetCategory.Data => NodeIcon.DataObject,
        DatasetCategory.Audio => NodeIcon.Audio,
        DatasetCategory.Video => NodeIcon.Video,
        DatasetCategory.Archive => NodeIcon.Archive,
        DatasetCategory.Pdf => NodeIcon.Pdf,
        _ => NodeIcon.File,
    };
}
