
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    void Awake()
    {
        Time.timeScale = 1f;// dat lai timeScale ve 1 de tranh loi tam dung game khi load lai scene MainMenuScene tu scene GameScene
    }
    public void OnClickPlayButton()
    {
        Loader.Load(Loader.Scene.GameScene);// goi ham Load de load scene GameScene, ham Load se load scene LoadingScene truoc, khi scene LoadingScene duoc load xong thi se goi ham LoaderCallBack de load scene GameScene
    }
    public void OnClickQuitButton()
    {
        Application.Quit();
    }
}
