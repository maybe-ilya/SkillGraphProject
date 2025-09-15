using System.Collections.Generic;

namespace SGP.Core.Skills
{
    public interface ISkillGraphSetup
    {
        IReadOnlyList<SkillSetupData> SetupData { get; }
    }
}