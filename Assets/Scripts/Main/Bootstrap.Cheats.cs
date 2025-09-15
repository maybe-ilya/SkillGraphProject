using System;
using System.Text;
using IngameDebugConsole;
using JetBrains.Annotations;
using UnityEngine;

namespace SGP.Main
{
    public static partial class Bootstrap
    {
        [UsedImplicitly, ConsoleMethod(
             "SetGraphByIndex",
             "Set skill graph for Skill Handler Presenter by index of graph name in BootstrapSettings.SkillGraphNames",
             "Graph Name Index")]
        public static void SetSkillHandlerGraphByIndex(int graphNameIndex)
        {
            if (_skillsHandlerPresenter is null)
            {
                Debug.LogError("Skill Handler presenter is null");
                return;
            }

            if (_settings == null)
            {
                Debug.LogError("Settings is null");
                return;
            }

            var graphNames = _settings.SkillGraphNames;
            if (graphNameIndex < 0 || graphNameIndex >= graphNames.Length)
            {
                Debug.LogError($"Invalid graph index {graphNameIndex}, expected between 0 and {graphNames.Length - 1}");
                return;
            }

            _skillsHandlerPresenter.SetGraph(graphNames[graphNameIndex]);
        }

        [UsedImplicitly, ConsoleMethod(
             "SetGraphByName",
             "Set skill graph for Skill Handler Presenter by name in BootstrapSettings.SkillGraphNames",
             "Graph Name")]
        public static void SetSkillHandlerGraphByName(string graphName)
        {
            if (_skillsHandlerPresenter is null)
            {
                Debug.LogError("Skill Handler presenter is null");
                return;
            }

            if (_settings == null)
            {
                Debug.LogError("Settings is null");
                return;
            }

            if (string.IsNullOrWhiteSpace(graphName))
            {
                Debug.LogError("Empty graph name");
                return;
            }

            if (Array.IndexOf(_settings.SkillGraphNames, graphName) < 0)
            {
                var messageBuilder = new StringBuilder();
                messageBuilder.Append($"Invalid graph name {graphName}, expected one of:");

                bool isFirst = true;
                foreach (var supportedGraphName in _settings.SkillGraphNames)
                {
                    if (!isFirst)
                    {
                        messageBuilder.Append(",");
                    }

                    messageBuilder.Append($" {supportedGraphName}");

                    isFirst = false;
                }

                Debug.LogError(messageBuilder.ToString());
                return;
            }

            _skillsHandlerPresenter.SetGraph(graphName);
        }
    }
}