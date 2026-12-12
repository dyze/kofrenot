using Kofrenot.Core.Fields;

namespace Kofrenot.Core.Graph;

/// <summary>
/// One change of the vault, stored as one file named by <see cref="Id"/>. <see cref="At"/>
/// orders the changes when they are applied.
/// </summary>
public abstract record Change(Guid Id, DateTimeOffset At);

public sealed record NodeAdded(Guid Id, DateTimeOffset At, Node Node) : Change(Id, At);

public sealed record LinkAdded(Guid Id, DateTimeOffset At, Link Link) : Change(Id, At);

/// <summary>
/// Gives <see cref="Node"/> a new name. <see cref="Replaces"/> are the names it was given over: the
/// renames, or the node's id for its name as added. Two renames that replace the same name,
/// neither knowing the other (two devices before syncing), make a name conflict.
/// </summary>
public sealed record NodeRenamed(Guid Id, DateTimeOffset At, Guid Node, string Name, IReadOnlyList<Guid> Replaces) : Change(Id, At);

/// <summary>
/// Gives <see cref="Node"/> another type (<see cref="Type"/>, a node type id). <see cref="Replaces"/>
/// are the types it was given over: the retypes, or the node's id for its type as added. Two
/// retypes that replace the same type, neither knowing the other, make a type conflict.
/// </summary>
public sealed record NodeRetyped(Guid Id, DateTimeOffset At, Guid Node, string Type, IReadOnlyList<Guid> Replaces) : Change(Id, At), IReplacing;

/// <summary>
/// Adds <see cref="Type"/> (a node type id) to the types of <see cref="Node"/>: added on two devices,
/// both are kept, with no conflict. Taken out by a <see cref="NodeTypeRemoved"/>.
/// </summary>
public sealed record NodeTypeAdded(Guid Id, DateTimeOffset At, Guid Node, string Type) : Change(Id, At);

/// <summary>
/// Takes types out of the types of <see cref="Node"/>: <see cref="Removes"/> are the changes that
/// gave them, a <see cref="NodeTypeAdded"/>, a <see cref="NodeRetyped"/>, or the node's id for the
/// type it was added with. A type added again later has a new id: it stays.
/// </summary>
public sealed record NodeTypeRemoved(Guid Id, DateTimeOffset At, Guid Node, IReadOnlyList<Guid> Removes) : Change(Id, At);

/// <summary>
/// Names a node type of the user's (<see cref="NodeType"/> is its id) with its icon, its colour (a
/// <see cref="NodeColor"/>'s name, or none) and its fields. The first one (no <see cref="Replaces"/>)
/// adds the type; later ones change it over the definitions they replace. Two replacing the same
/// one, neither knowing the other, make a conflict. Removed, with all its definitions, by a
/// <see cref="ChangesRemoved"/>.
/// </summary>
public sealed record NodeTypeDefined(
    Guid Id,
    DateTimeOffset At,
    string NodeType,
    string Name,
    string? Icon,
    string? Color,
    IReadOnlyList<FieldDefinition> Fields,
    IReadOnlyList<Guid> Replaces) : Change(Id, At), IReplacing;

/// <summary>
/// A value of a field of <see cref="Holder"/>, a node or a link (a qualifier), or none when
/// <see cref="Value"/> and <see cref="File"/> are null. <see cref="Owner"/> is the node or link type
/// the field belongs to, or <see cref="Own"/> for a field of the holder's own; <see cref="Field"/> is the field's id. Its <see cref="Name"/> and
/// <see cref="Kind"/> are written with it, so a value whose field left its type still shows. An
/// <see cref="FieldKind.Image"/>'s value is its <see cref="File"/>: its content and thumbnail are
/// kept as a dataset version's, named by this change's id, or by <see cref="Content"/>, the change
/// whose file it keeps (one of a conflict kept) (<see cref="Image"/>). <see cref="Replaces"/>
/// are the values of the same field it was written over (none for the first): two replacing the
/// same one, neither knowing the other, make a conflict.
/// </summary>
public sealed record FieldSet(
    Guid Id,
    DateTimeOffset At,
    FieldHolder Holder,
    string Owner,
    string Field,
    string Name,
    FieldKind Kind,
    string? Value,
    IReadOnlyList<Guid> Replaces,
    DatasetFile? File = null,
    Guid? Content = null) : Change(Id, At), INodeVersion
{
    /// <summary>The <see cref="Owner"/> of a field of the holder's own.</summary>
    public const string Own = "own";

    Guid INodeVersion.Node => Holder.Id;

    /// <summary>
    /// An image's file as the dataset version it is stored as (never written as one): what reads,
    /// downloads, shows and exports it. Null without a file.
    /// </summary>
    public DatasetEdited? Image => File is { } file ? new DatasetEdited(Content ?? Id, At, Holder.Id, file, []) : null;
}

/// <summary>
/// Names the vault itself, encrypted like any change, so every device shows the same name.
/// <see cref="Replaces"/> are the names it was given over (none for the first). Two names
/// replacing the same one, neither knowing the other (two devices before syncing), make a conflict.
/// </summary>
public sealed record VaultNamed(Guid Id, DateTimeOffset At, string Name, IReadOnlyList<Guid> Replaces) : Change(Id, At), IReplacing;

/// <summary>
/// Adds <see cref="Phrase"/> as an alias of a link type (<see cref="LinkType"/> is its id), read
/// one way: forward, or reverse when <see cref="IsReverse"/>. Removed by a <see cref="ChangesRemoved"/>.
/// </summary>
public sealed record AliasAdded(Guid Id, DateTimeOffset At, string LinkType, bool IsReverse, string Phrase) : Change(Id, At);

/// <summary>
/// Names a link type of the user's (<see cref="LinkType"/> is its id), read forward as
/// <see cref="Name"/> and reverse as <see cref="ReverseName"/>, or the same both ways when it has
/// none, with the fields of its links (<see cref="Fields"/>: their qualifiers). The first one (no
/// <see cref="Replaces"/>) adds the type; later ones change it over the definitions they replace.
/// Two replacing the same one, neither knowing the other, make a conflict. Removed, with all its
/// definitions, by a <see cref="ChangesRemoved"/>. A definition of a built-in type's id gives it
/// fields only: its names stay the built-in ones.
/// </summary>
public sealed record LinkTypeDefined(
    Guid Id,
    DateTimeOffset At,
    string LinkType,
    string Name,
    string? ReverseName,
    IReadOnlyList<FieldDefinition> Fields,
    IReadOnlyList<Guid> Replaces) : Change(Id, At), IReplacing;

/// <summary>
/// Removes earlier changes that can be removed (nodes, links, aliases, link types, pins, placements), by id. Files are never deleted:
/// a removal is a change of its own, and what is added again later has a new id.
/// </summary>
public sealed record ChangesRemoved(Guid Id, DateTimeOffset At, IReadOnlyList<Guid> Removes) : Change(Id, At);

/// <summary>Pins <see cref="Node"/>: it is listed while the input box is empty. Unpinned by a <see cref="ChangesRemoved"/>.</summary>
public sealed record NodePinned(Guid Id, DateTimeOffset At, Guid Node) : Change(Id, At);

/// <summary>
/// A new version of the content of <see cref="Node"/>: a note's text, a sheet's grid or a dataset's file, kept in a
/// file of its own named by <see cref="Change.Id"/> and read only when needed; a view's or a mapping's
/// definition, small, kept in the change. <see cref="Replaces"/>
/// are the versions it was written over (none for the first). Two versions replacing the same one,
/// neither knowing the other (two devices before syncing), make a conflict.
/// </summary>
public abstract record ContentEdited(Guid Id, DateTimeOffset At, Guid Node, IReadOnlyList<Guid> Replaces) : Change(Id, At), INodeVersion;

/// <summary>A new version of a note's Markdown text.</summary>
public sealed record NoteEdited(Guid Id, DateTimeOffset At, Guid Node, IReadOnlyList<Guid> Replaces)
    : ContentEdited(Id, At, Node, Replaces);

/// <summary>A new version of a sheet's grid, kept in a file of its own as a note's text is (since format 13).</summary>
public sealed record SheetEdited(Guid Id, DateTimeOffset At, Guid Node, IReadOnlyList<Guid> Replaces)
    : ContentEdited(Id, At, Node, Replaces);

/// <summary>A new version of a dataset's file; <see cref="File"/> describes it, so it is known without reading it.</summary>
public sealed record DatasetEdited(Guid Id, DateTimeOffset At, Guid Node, DatasetFile File, IReadOnlyList<Guid> Replaces)
    : ContentEdited(Id, At, Node, Replaces);

/// <summary>A new version of a view's definition, held by the change: a view works offline.</summary>
public sealed record ViewEdited(Guid Id, DateTimeOffset At, Guid Node, ViewDefinition Definition, IReadOnlyList<Guid> Replaces)
    : ContentEdited(Id, At, Node, Replaces);

/// <summary>A new version of a mapping's definition (how it imports records), held by the change, as a view's (since format 12).</summary>
public sealed record MappingEdited(Guid Id, DateTimeOffset At, Guid Node, MappingDefinition Definition, IReadOnlyList<Guid> Replaces)
    : ContentEdited(Id, At, Node, Replaces);

/// <summary>
/// Records a member of a shared vault, encrypted like any change, so every member's device knows
/// who shares it and their keys. Signed by the vault's owner: a record it did not sign is ignored
/// (<c>VaultSharing.Members</c>). A later one for the same account replaces it (a role changed).
/// </summary>
public sealed record MemberAdded(Guid Id, DateTimeOffset At, VaultMember Member, byte[] Signature) : Change(Id, At);

/// <summary>Takes a member out of a shared vault's records, signed by its owner as <see cref="MemberAdded"/>.</summary>
public sealed record MemberRemoved(Guid Id, DateTimeOffset At, Guid Account, byte[] Signature) : Change(Id, At);

/// <summary>
/// Gives <see cref="Node"/> a colour (<see cref="Color"/>, a <see cref="NodeColor"/>'s name), or none
/// when null. <see cref="Replaces"/> are the colours it was given over (none for the first). Two
/// colours replacing the same one, neither knowing the other, make a conflict.
/// </summary>
public sealed record NodeColored(Guid Id, DateTimeOffset At, Guid Node, string? Color, IReadOnlyList<Guid> Replaces) : Change(Id, At), INodeVersion;

/// <summary>
/// Where nodes were moved by hand in the graph view <see cref="View"/>: each node's position, in the
/// view's units. For each node the newest placement wins (<see cref="Change.At"/>, then the id), with
/// no conflict: a position matters less than a name. Taken back, so the layout places them again,
/// by a <see cref="ChangesRemoved"/>.
/// </summary>
public sealed record NodesPlaced(Guid Id, DateTimeOffset At, Guid View, IReadOnlyList<NodePosition> Positions) : Change(Id, At)
{
    // By value, positions included.
    public bool Equals(NodesPlaced? other) =>
        other is not null && (Id, At, View) == (other.Id, other.At, other.View) && Positions.SequenceEqual(other.Positions);

    public override int GetHashCode() => HashCode.Combine(Id, At, View, Positions.Count);
}

/// <summary>A node's position in a graph view: the centre of its card.</summary>
public sealed record NodePosition(Guid Node, double X, double Y);
