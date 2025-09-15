using System;
using System.Collections.Generic;
using SGP.Core.Graphs;
using SGP.Core.Skills;
using SGP.UI.SkillsGraph;
using UnityEngine;

#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
#endif

namespace SGP.UI.Impl
{
    public sealed class SkillGraphView : BaseSkillGraphView
    {
        [Serializable]
        private sealed class NodeEntry
        {
            [SerializeField]
            public int NodeId;

            [SerializeField]
            public BaseSkillGraphNode Node;
        }

        [SerializeField]
        private SkillGraphNodeLink _linkPrefab;

        [SerializeField]
        private Transform _linkRoot;

        [SerializeField]
        private NodeEntry[] _nodeEntries = Array.Empty<NodeEntry>();

        private readonly Dictionary<int, BaseSkillGraphNode> _nodesById = new();
        private readonly List<SkillGraphNodeLink> _spawnedLinks = new();

        public override void Setup(IGraphTopology graphTopology)
        {
            InitNodesByIdsMap(graphTopology);
            DestroySpawnedLinks();
            SpawnNewLinks(graphTopology);
        }

        public override void SelectSkill(int skillId)
            => _nodesById[skillId].SetIsSelected(true);

        public override void UnselectSkill(int skillId)
            => _nodesById[skillId].SetIsSelected(false);

        public override void ClearSelection()
        {
            foreach (var (_, node) in _nodesById)
            {
                node.SetIsSelected(false);
            }
        }

        public override void LearnSkill(int skillId)
            => _nodesById[skillId].SetIsLearned(true);

        public override void ForgetSkill(int skillId)
            => _nodesById[skillId].SetIsLearned(false);

        public override void UpdateView(IReadOnlyList<SkillInfo> skillsInfo)
        {
            foreach (var skillInfo in skillsInfo)
            {
                var node = _nodesById[skillInfo.Id];
                node.SetIsLearned(skillInfo.IsLearned);
            }
        }

        protected override void OnShow()
        {
            base.OnShow();
            foreach (var (_, node) in _nodesById)
            {
                node.NodeClicked += OnSkillNodeClicked;
                node.Show();
            }
        }

        protected override void OnHide()
        {
            base.OnHide();
            foreach (var (_, node) in _nodesById)
            {
                node.NodeClicked -= OnSkillNodeClicked;
                node.Hide();
            }
        }

        private void OnSkillNodeClicked(BaseSkillGraphNode skillNode)
            => SkillClickObserver?.OnSkillNodeClick(skillNode.SkillNodeId);

        private void InitNodesByIdsMap(IGraphTopology graphTopology)
        {
            foreach (var nodeEntry in _nodeEntries)
            {
                var nodeId = nodeEntry.NodeId;
                var node = nodeEntry.Node;

                node.SetNodeId(nodeId);
                node.SetIsMainSkill(nodeId == graphTopology.RootNodeId);

                _nodesById[nodeId] = node;
            }
        }

        private void DestroySpawnedLinks()
        {
            foreach (var link in _spawnedLinks)
            {
                Destroy(link.gameObject);
            }

            _spawnedLinks.Clear();
        }

        private void SpawnNewLinks(IGraphTopology graphTopology)
        {
            foreach (var edge in graphTopology.Edges)
            {
                var newLink = Instantiate(_linkPrefab, _linkRoot);
                newLink.SetNodes(_nodesById[edge.FirstNodeId], _nodesById[edge.SecondNodeId]);
                _spawnedLinks.Add(newLink);
            }
        }

#if UNITY_EDITOR
        [ContextMenu("Gather Nested Nodes")]
        private void GatherNestedNodes()
        {
            _nodeEntries = GetComponentsInChildren<BaseSkillGraphNode>()
                .Select((node, index) => new NodeEntry
                {
                    NodeId = index,
                    Node = node
                }).ToArray();

            EditorUtility.SetDirty(this);
        }
#endif
    }
}