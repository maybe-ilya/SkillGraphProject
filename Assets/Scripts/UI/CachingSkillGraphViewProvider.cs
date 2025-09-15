using System.Collections.Generic;
using SGP.Core;
using SGP.Core.UI;

namespace SGP.UI
{
    public sealed class CachingSkillGraphViewProvider : ISkillGraphViewProvider
    {
        private readonly IFactory<ISkillGraphView, string> _skillGraphViewFactory;
        private readonly Dictionary<string, ISkillGraphView> _cachedSkillGraphViews = new();

        public CachingSkillGraphViewProvider(IFactory<ISkillGraphView, string> skillGraphViewFactory)
        {
            _skillGraphViewFactory = skillGraphViewFactory;
        }

        public ISkillGraphView GetSkillGraphView(string graphName)
        {
            if (!_cachedSkillGraphViews.TryGetValue(graphName, out var skillGraphView))
            {
                _cachedSkillGraphViews[graphName] = skillGraphView = _skillGraphViewFactory.Create(graphName);
            }

            return skillGraphView;
        }
    }
}