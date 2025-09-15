using SGP.Core.UI;
using SGP.Skills;
using SGP.UI;
using SGP.UI.SkillsGraph;
using SGP.UI.SkillsHandler;
using UnityEngine;
using UObject = UnityEngine.Object;

namespace SGP.Main
{
    public static partial class Bootstrap
    {
        private const string BOOTSTRAP_SETTINGS_ASSET_BAME = nameof(BootstrapSettings);
        private static ISkillsHandlerPresenter _skillsHandlerPresenter;
        private static BootstrapSettings _settings;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void BootstrapGame()
        {
            RetrieveDependencies();
            PrepareAndShowSkillGraph();
        }

        private static void RetrieveDependencies()
        {
            Debug.Log("Retrieving dependencies");
            _settings = Resources.Load<BootstrapSettings>(BOOTSTRAP_SETTINGS_ASSET_BAME);
        }

        private static void PrepareAndShowSkillGraph()
        {
            Debug.Log("Preparing to show Skill Graph");
            var skillGraphDatabase = _settings.SkillGraphDatabase;

            var skillGraphFactory = new SkillGraphFactory(skillGraphDatabase, skillGraphDatabase);
            var skillGraphProvider = new CachingSkillGraphProvider(skillGraphFactory);

            var skillGraphViewFactory = new BaseSkillGraphViewFactory(skillGraphDatabase, skillGraphDatabase);
            var skillGraphViewProvider = new CachingSkillGraphViewProvider(skillGraphViewFactory);

            var uiCanvasObject = UObject.Instantiate(_settings.UICanvasPrefab);

            var skillHandler = new SkillsHandler();
            var skillHandlerView = UObject.Instantiate(_settings.SkillsHandlerWindowPrefab);
            skillHandlerView.AttachTo(uiCanvasObject.transform);

            _skillsHandlerPresenter = new SkillsHandlerPresenter(
                skillHandler,
                skillHandlerView,
                skillGraphProvider,
                skillGraphViewProvider,
                _settings.PresenterSkillPointsDelta);

            _skillsHandlerPresenter.SetGraph(_settings.DefaultGraphName);

            Debug.Log("Show Skill Graph");
            _skillsHandlerPresenter.Show();
        }
    }
}