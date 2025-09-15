namespace SGP.UI.SkillsGraph
{
    public interface ISkillGraphViewPrefabProvider
    {
        BaseSkillGraphView GetGraphViewPrefab(string graphName);
    }
}