using System;
using System.Collections.Generic;
using SGP.Core;
using SGP.Core.Graphs;
using UnityEngine;

namespace SGP.Graphs
{
    [CreateAssetMenu(menuName = ProjectConstants.CREATE_ASSET_ROOT_PATH + nameof(GraphTopologyAsset))]
    public sealed class GraphTopologyAsset : ScriptableObject, IGraphTopology
    {
        [SerializeField]
        private int _rootNodeId;

        [SerializeField]
        private GraphEdge[] _edges = Array.Empty<GraphEdge>();

        public int RootNodeId => _rootNodeId;

        public IReadOnlyCollection<GraphEdge> Edges => _edges;
    }
}