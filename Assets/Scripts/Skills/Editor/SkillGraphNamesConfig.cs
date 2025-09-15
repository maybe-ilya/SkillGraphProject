using System;
using SGP.Editor;
using UnityEngine;

namespace SGP.Skills.Editor
{
    [GameConfig(
        savePath: "ProjectSettings/SkillGraphNamesConfig.asset",
        settingsPath: "Project/SGP/Skill Graph Names Config")]
    public sealed class SkillGraphNamesConfig : GameConfig
    {
        [SerializeField]
        private string[] _defaultGraphNames = Array.Empty<string>();

        public string[] DefaultGraphNames => _defaultGraphNames;
    }
}