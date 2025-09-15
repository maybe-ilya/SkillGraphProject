using SGP.Core;
using SGP.Core.Graphs;
using SGP.Core.Skills;
using SGP.Graphs;

namespace SGP.Skills
{
    public sealed class SkillGraphFactory : IFactory<IGraph<ISkillData>, string>
    {
        private readonly ISkillGraphSetupProvider _skillGraphSetupProvider;
        private readonly IGraphTopologyProvider _graphTopologyProvider;

        public SkillGraphFactory(
            ISkillGraphSetupProvider skillGraphSetupProvider,
            IGraphTopologyProvider graphTopologyProvider)
        {
            _skillGraphSetupProvider = skillGraphSetupProvider;
            _graphTopologyProvider = graphTopologyProvider;
        }

        public IGraph<ISkillData> Create(string graphName)
        {
            var setup = _skillGraphSetupProvider.GetSkillGraphSetup(graphName);
            var topology = _graphTopologyProvider.GetGraphTopology(graphName);

            var result = new Graph<ISkillData>();

            foreach (var skillSetupData in setup.SetupData)
            {
                result.AddNode(new SkillData(
                    skillSetupData.Id,
                    skillSetupData.Cost,
                    skillSetupData.Id == topology.RootNodeId ? SkillLearnState.Learned : SkillLearnState.NotLearned));
            }

            result.RootNodeId = topology.RootNodeId;

            foreach (var edge in topology.Edges)
            {
                result.ConnectNodes(edge);
            }

            return result;
        }
    }
}