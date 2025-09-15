using System;
using System.Collections.Generic;

namespace SGP.Core.Graphs
{
    [Serializable]
    public struct GraphEdge
    {
        public int FirstNodeId;
        public int SecondNodeId;
    }

    public interface IGraph<TNode> : IEnumerable<(int, TNode)> where TNode : class
    {
        int Count { get; }

        int RootNodeId { get; set; }
        TNode RootNode { get; }

        int AddNode(TNode node);
        bool RemoveNode(int id);

        bool ContainsNodeWithId(int id);
        TNode GetNode(int id);

        bool ConnectNodes(int lhsId, int rhsId);
        bool DisconnectNode(int lhsId, int rhsId);
        bool ConnectNodes(GraphEdge edgeData);
        bool DisconnectNode(GraphEdge edgeData);

        IReadOnlyCollection<int> GetAdjacentNodesIds(int id);
    }
}