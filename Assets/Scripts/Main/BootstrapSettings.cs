using System;
using SGP.Core;
using SGP.UI.SkillsHandler;
using UnityEngine;

namespace SGP.Main
{
    [CreateAssetMenu(menuName = ProjectConstants.CREATE_ASSET_ROOT_PATH + nameof(BootstrapSettings))]
    public sealed class BootstrapSettings : ScriptableObject
    {
        [Header("Dependencies")]
        [SerializeField]
        private SkillGraphDatabase _skillGraphDatabase;

        [SerializeField]
        private GameObject _uiCanvasPrefab;

        [SerializeField]
        private SkillsHandlerWindow _skillsHandlerWindowPrefab;

        [Header("Properties")]
        [SkillGraphName]
        [SerializeField]
        private string[] _skillGraphNames = Array.Empty<string>();

        [SerializeField]
        [Min(-1)]
        private int _defaultSkillGraphIndex = -1;

        [SerializeField]
        [Min(1)]
        private int _presenterSkillPointsDelta = 1;

        public SkillGraphDatabase SkillGraphDatabase
            => _skillGraphDatabase;

        public GameObject UICanvasPrefab
            => _uiCanvasPrefab;

        public SkillsHandlerWindow SkillsHandlerWindowPrefab
            => _skillsHandlerWindowPrefab;

        public string[] SkillGraphNames
            => _skillGraphNames;

        public string DefaultGraphName
            => _defaultSkillGraphIndex >= 0 ? _skillGraphNames[_defaultSkillGraphIndex] : string.Empty;

        public int PresenterSkillPointsDelta => _presenterSkillPointsDelta;
    }
}