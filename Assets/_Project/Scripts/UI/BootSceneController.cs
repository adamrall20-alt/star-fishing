using StarFishing.Core;
using StarFishing.Data;
using UnityEngine;

namespace StarFishing.UI
{
    /// <summary>
    /// Boot scene entry point: ensures persistent session & cloud-wipe singletons exist,
    /// then transitions into MainMenu.
    /// </summary>
    public class BootSceneController : MonoBehaviour
    {
        [SerializeField] private ContentDatabaseSO contentDatabase;
        [SerializeField] private Sprite cloudPuffSprite;
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        private void Start()
        {
            GameSessionManager.EnsureInstance(contentDatabase);
            CloudWipeTransition wipe = CloudWipeTransition.EnsureInstance(cloudPuffSprite);
            wipe.TransitionToScene(mainMenuSceneName);
        }
    }
}
