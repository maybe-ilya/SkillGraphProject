using System.Collections.Generic;
using SGP.Core;
using SGP.Core.Graphs;
using SGP.Core.Skills;

namespace SGP.Skills
{
    public sealed class CachingSkillGraphProvider : ISkillGraphProvider
    {
        private readonly IFactory<IGraph<ISkillData>, string> _graphFactory;
        private readonly Dictionary<string, IGraph<ISkillData>> _cachedSkillGraphs;

        public CachingSkillGraphProvider(IFactory<IGraph<ISkillData>, string> graphFactory)
        {
            _graphFactory = graphFactory;
            _cachedSkillGraphs = new Dictionary<string, IGraph<ISkillData>>();
        }

        public IGraph<ISkillData> GetSkillGraph(string graphName)
        {
            if (!_cachedSkillGraphs.TryGetValue(graphName, out var graph))
            {
                _cachedSkillGraphs[graphName] = graph = _graphFactory.Create(graphName);
            }

            return graph;
        }
    }
}