using System;
using System.Collections.Generic;
using SGP.Core;
using SGP.Core.Skills;
using UnityEngine;

namespace SGP.Skills
{
    [CreateAssetMenu(menuName = ProjectConstants.CREATE_ASSET_ROOT_PATH + nameof(SkillGraphSetupAsset))]
    public sealed class SkillGraphSetupAsset : ScriptableObject, ISkillGraphSetup
    {
        [SerializeField]
        private SkillSetupData[] _setupData = Array.Empty<SkillSetupData>();

        public IReadOnlyList<SkillSetupData> SetupData => _setupData;
    }
}