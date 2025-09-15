using SGP.Core.Graphs;

namespace SGP.Core.Skills
{
    public interface ISkillGraphProvider
    {
        IGraph<ISkillData> GetSkillGraph(string graphName);
    }
}