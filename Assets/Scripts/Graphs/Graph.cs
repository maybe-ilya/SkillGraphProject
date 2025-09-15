using System.Collections;
using System.Collections.Generic;
using SGP.Core.Graphs;

namespace SGP.Graphs
{
    public sealed class Graph<TNode> : IGraph<TNode> where TNode : class
    {
        private readonly Dictionary<int, TNode> _nodes = new();
        private readonly Dictionary<int, HashSet<int>> _adjacencyMatrix = new();
        private int _rootNodeId = -1;
        private int _lastCreatedNodeId = -1;

        public int Count => _nodes.Count;

        public int RootNodeId
        {
            get => _rootNodeId;
            set => _rootNodeId = value;
        }

        public TNode RootNode => GetNode(_rootNodeId);

        public int AddNode(TNode node)
        {
            var resultId = ++_lastCreatedNodeId;
            _nodes.Add(resultId, node);
            return resultId;
        }

        public bool RemoveNode(int id)
        {
            if (!_nodes.Remove(id))
            {
                return false;
            }

            if (_adjacencyMatrix.TryGetValue(id, out var adjacentNodeIds))
            {
                foreach (var adjacentNodeId in adjacentNodeIds)
                {
                    RemoveLinkBetweenNodes(adjacentNodeId, id);
                }

                _adjacencyMatrix.Remove(id);
            }

            return true;
        }

        public bool ContainsNodeWithId(int id)
            => _nodes.ContainsKey(id);

        public TNode GetNode(int id)
            => _nodes.GetValueOrDefault(id);

        public bool ConnectNodes(int lhsId, int rhsId)
        {
            if (!ContainsNodeWithId(lhsId) || !ContainsNodeWithId(rhsId))
            {
                return false;
            }

            AddLinkBetweenNodes(lhsId, rhsId);
            AddLinkBetweenNodes(rhsId, lhsId);

            return true;
        }

        public bool DisconnectNode(int lhsId, int rhsId)
        {
            if (!ContainsNodeWithId(lhsId) || !ContainsNodeWithId(rhsId))
            {
                return false;
            }

            RemoveLinkBetweenNodes(lhsId, rhsId);
            RemoveLinkBetweenNodes(rhsId, lhsId);

            return true;
        }

        public bool ConnectNodes(GraphEdge edgeData)
            => ConnectNodes(edgeData.FirstNodeId, edgeData.SecondNodeId);

        public bool DisconnectNode(GraphEdge edgeData)
            => DisconnectNode(edgeData.FirstNodeId, edgeData.SecondNodeId);

        public IReadOnlyCollection<int> GetAdjacentNodesIds(int id)
            => _adjacencyMatrix.GetValueOrDefault(id);

        private void AddLinkBetweenNodes(int lhsId, int rhsId)
        {
            if (!_adjacencyMatrix.TryGetValue(lhsId, out var adjacentNodeIds))
            {
                _adjacencyMatrix[lhsId] = adjacentNodeIds = new HashSet<int>();
            }

            adjacentNodeIds.Add(rhsId);
        }

        private void RemoveLinkBetweenNodes(int lhsId, int rhsId)
        {
            if (!_adjacencyMatrix.TryGetValue(lhsId, out var adjacentNodeIds))
            {
                return;
            }

            adjacentNodeIds.Remove(rhsId);
        }

        public IEnumerator<(int, TNode)> GetEnumerator()
        {
            foreach (var (skillId, skillData) in _nodes)
            {
                yield return (skillId, skillData);
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            foreach (var (skillId, skillData) in _nodes)
            {
                yield return (skillId, skillData);
            }
        }
    }
}