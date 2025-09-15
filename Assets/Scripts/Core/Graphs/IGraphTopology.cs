using System.Collections.Generic;

namespace SGP.Core.Graphs
{
    public interface IGraphTopology
    {
        int RootNodeId { get; }
        IReadOnlyCollection<GraphEdge> Edges { get; }
    }
}