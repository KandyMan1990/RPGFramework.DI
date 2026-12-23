using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiExample.FrontEnd
{
    public sealed class FrontEndModule : IFrontEndModule
    {
        private readonly ICore m_Core;
        private readonly IScoreManager m_ScoreManager;

        private PanelRenderer m_PanelRenderer;
        private int m_UIVersion;
        private Button m_SceneButton;

        public FrontEndModule(ICore core, IScoreManager scoreManager)
        {
            m_Core = core;
            m_ScoreManager = scoreManager;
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

            m_SceneButton.UnregisterCallback<ClickEvent>(OnGameButtonClicked);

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

            root.Q<Label>("ScoreLabel").text = $"My Score: {m_ScoreManager.Score}";
            m_SceneButton = root.Q<Button>("SceneButton");

            m_SceneButton.RegisterCallback<ClickEvent>(OnGameButtonClicked);
        }

        private void OnGameButtonClicked(ClickEvent e)
        {
            m_Core.LoadModuleAsync<IGameModule>("Game");
        }
    }
}
