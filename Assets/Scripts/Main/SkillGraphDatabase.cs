using System;
using System.Collections.Generic;
using SGP.Core;
using SGP.Core.Graphs;
using SGP.Core.Skills;
using SGP.Graphs;
using SGP.Skills;
using SGP.UI.SkillsGraph;
using UnityEngine;

namespace SGP.Main
{
    [CreateAssetMenu(menuName = ProjectConstants.CREATE_ASSET_ROOT_PATH + nameof(SkillGraphDatabase))]
    public sealed class SkillGraphDatabase :
        ScriptableObject,
        IGraphTopologyProvider,
        ISkillGraphSetupProvider,
        ISkillGraphViewPrefabProvider
    {
        [Serializable]
        private sealed class Entry
        {
            [SerializeField]
            [SkillGraphName]
            public string GraphName;

            [SerializeField]
            public GraphTopologyAsset TopologyAsset;

            [SerializeField]
            public SkillGraphSetupAsset SkillSetupAsset;

            [SerializeField]
            public BaseSkillGraphView GraphViewPrefab;
        }

        [SerializeField]
        private Entry[] _entries = Array.Empty<Entry>();

        private Dictionary<string, Entry> _entriesByGraphName;

        public IGraphTopology GetGraphTopology(string graphName)
        {
            InitEntriesByGraphNamesIfNeeded();
            return _entriesByGraphName[graphName].TopologyAsset;
        }

        public ISkillGraphSetup GetSkillGraphSetup(string graphName)
        {
            InitEntriesByGraphNamesIfNeeded();
            return _entriesByGraphName[graphName].SkillSetupAsset;
        }

        public BaseSkillGraphView GetGraphViewPrefab(string graphName)
        {
            InitEntriesByGraphNamesIfNeeded();
            return _entriesByGraphName[graphName].GraphViewPrefab;
        }

        private void InitEntriesByGraphNamesIfNeeded()
        {
            if (_entriesByGraphName is not null)
            {
                return;
            }

            _entriesByGraphName = new Dictionary<string, Entry>(_entries.Length);
            foreach (var entry in _entries)
            {
                _entriesByGraphName.Add(entry.GraphName, entry);
            }
        }
    }
}