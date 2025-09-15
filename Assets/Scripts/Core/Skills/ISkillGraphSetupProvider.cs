namespace SGP.Core.Skills
{
    public interface ISkillGraphSetupProvider
    {
        ISkillGraphSetup GetSkillGraphSetup(string graphName);
    }
}