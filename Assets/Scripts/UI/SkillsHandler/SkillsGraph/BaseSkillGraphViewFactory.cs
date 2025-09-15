using SGP.Core;
using SGP.Core.Graphs;
using SGP.Core.UI;

namespace SGP.UI.SkillsGraph
{
    public sealed class BaseSkillGraphViewFactory : IFactory<ISkillGraphView, string>
    {
        private readonly ISkillGraphViewPrefabProvider _skillGraphViewPrefabProvider;
        private readonly IGraphTopologyProvider _graphTopologyProvider;

        public BaseSkillGraphViewFactory(
            ISkillGraphViewPrefabProvider skillGraphViewPrefabProvider,
            IGraphTopologyProvider graphTopologyProvider)
        {
            _skillGraphViewPrefabProvider = skillGraphViewPrefabProvider;
            _graphTopologyProvider = graphTopologyProvider;
        }

        public ISkillGraphView Create(string graphName)
        {
            var prefab = _skillGraphViewPrefabProvider.GetGraphViewPrefab(graphName);
            var instance = UnityEngine.Object.Instantiate(prefab);

            var topology = _graphTopologyProvider.GetGraphTopology(graphName);
            instance.Setup(topology);

            return instance;
        }
    }
}