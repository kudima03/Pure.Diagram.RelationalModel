using Pure.Diagram.RelationalModel.Abstractions;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;

namespace Pure.Diagram.RelationalModel;

public sealed record DiagramSeriesRelationalModel : IDiagramSeriesRelationalModel
{
    public DiagramSeriesRelationalModel(
        IGuid id,
        IGuid diagramId,
        IString label,
        IString source,
        IString color
    )
    {
        Id = id;
        DiagramId = diagramId;
        Label = label;
        Source = source;
        Color = color;
    }

    public IGuid Id { get; }

    public IGuid DiagramId { get; }

    public IString Label { get; }

    public IString Source { get; }

    public IString Color { get; }
}
