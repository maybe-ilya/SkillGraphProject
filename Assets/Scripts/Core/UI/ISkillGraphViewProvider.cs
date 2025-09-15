namespace SGP.Core.UI
{
    public interface ISkillGraphViewProvider
    {
        ISkillGraphView GetSkillGraphView(string graphName);
    }
}