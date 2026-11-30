using UnityEngine.SceneManagement;

namespace Checkers.Flow
{
    // The only place that knows how to switch scenes. Lives for the whole app (ProjectContext).
    public class SceneLoader
    {
        public void Load(SceneName scene)
        {
            SceneManager.LoadScene(scene.ToString());
        }
    }
}
