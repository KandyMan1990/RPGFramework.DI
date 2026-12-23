using System.Threading.Tasks;
using RPGFramework.DI;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiExample.Game
{
    public sealed class GameModule : IGameModule
    {
        private readonly ICore m_Core;
        private readonly IScoreManager m_ScoreManager;
        private readonly IDIResolver m_Resolver;

        private PanelRenderer m_PanelRenderer;
        private int m_UIVersion;
        private Button m_ScoreButton;
        private Button m_PrefabButton;
        private Button m_SceneButton;

        public GameModule(ICore core, IScoreManager scoreManager, IDIResolver resolver)
        {
            m_Core = core;
            m_ScoreManager = scoreManager;
            m_Resolver = resolver;
        }

        Task IModule.OnEnterAsync()
        {
            m_PanelRenderer = Object.FindAnyObjectByType<PanelRenderer>();
            m_PanelRenderer.RegisterUIReloadCallback(OnUIReload);

            return Task.CompletedTask;
        }

        Task IModule.OnExitAsync()
        {
            m_PanelRenderer.UnregisterUIReloadCallback(OnUIReload);

            m_SceneButton.UnregisterCallback<ClickEvent>(OnFrontEndButtonClicked);
            m_PrefabButton.UnregisterCallback<ClickEvent>(OnPrefabButtonClicked);
            m_ScoreButton.UnregisterCallback<ClickEvent>(OnScoreButtonClicked);

            return Task.CompletedTask;
        }

        // Unity has built the UI, which it does later in the frame the scene loads. It calls again with the same version
        // when the UI is switched back on, its buttons already hooked up.
        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            if (version == m_UIVersion)
            {
                return;
            }

            m_UIVersion = version;

            m_ScoreButton = root.Q<Button>("ScoreButton");
            m_PrefabButton = root.Q<Button>("PrefabButton");
            m_SceneButton = root.Q<Button>("SceneButton");

            m_ScoreButton.RegisterCallback<ClickEvent>(OnScoreButtonClicked);
            m_PrefabButton.RegisterCallback<ClickEvent>(OnPrefabButtonClicked);
            m_SceneButton.RegisterCallback<ClickEvent>(OnFrontEndButtonClicked);
        }

        private void OnFrontEndButtonClicked(ClickEvent e)
        {
            m_Core.LoadModuleAsync<IFrontEndModule>("FrontEnd");
        }

        private void OnScoreButtonClicked(ClickEvent e)
        {
            m_ScoreManager.IncreaseScore();
        }

        // The prefab is bound in this scene's installer, and its injected method takes the global score manager, so
        // each spawn logs the score so far.
        private void OnPrefabButtonClicked(ClickEvent e)
        {
            IParticle particle = m_Resolver.InstantiatePrefab<IParticle>();

            float x = Random.Range(-10f, 10f);
            float y = Random.Range(-10f, 10f);

            particle.SetPosition(new Vector3(x, y, 0));
        }
    }
}
