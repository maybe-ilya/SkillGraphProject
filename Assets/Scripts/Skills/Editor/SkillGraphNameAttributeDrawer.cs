using System;
using SGP.Core;
using SGP.Editor;
using UnityEditor;
using UnityEngine;

namespace SGP.Skills.Editor
{
    [CustomPropertyDrawer(typeof(SkillGraphNameAttribute))]
    public sealed class SkillGraphNameAttributeDrawer : PropertyDrawer
    {
        private static SkillGraphNamesConfig Config
            => GameConfigLocator.Get<SkillGraphNamesConfig>();

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.String)
            {
                EditorGUI.LabelField(position, $"Not supported property type {property.propertyType}");
                return;
            }

            var displayedOptions = Config.DefaultGraphNames;
            var selectedIndex = Array.IndexOf(displayedOptions, property.stringValue);

            using var changeScope = new EditorGUI.ChangeCheckScope();
            selectedIndex = EditorGUI.Popup(position, label.text, selectedIndex, displayedOptions);

            if (!changeScope.changed)
            {
                return;
            }

            property.stringValue = displayedOptions[selectedIndex];
        }
    }
}