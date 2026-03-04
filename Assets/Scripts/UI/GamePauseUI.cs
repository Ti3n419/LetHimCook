using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePauseUI : MonoBehaviour
{
    void Start()
    {
        GameHandler.Instance.OnGamePaused += GameHandler_OnGamePaused;// dang ky su kien tam dung game de hien thi UI tam dung
        GameHandler.Instance.OnGameUnpaused += GameHandler_OnGameUnpaused;// dang ky su kien tiep tuc game de an UI tam dung
        Hide();
    }
    private void GameHandler_OnGamePaused(object sender, System.EventArgs e)
    {
        Show();
    }
    private void GameHandler_OnGameUnpaused(object sender, System.EventArgs e)
    {
        Hide();
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
    public void OnClickMainMenuButton()
    {
        Loader.Load(Loader.Scene.MainMenuScene);// goi ham Load de load scene MainMenuScene, ham Load se load scene LoadingScene truoc, khi scene LoadingScene duoc load xong thi se goi ham LoaderCallBack de load scene MainMenuScene
    }
    public void OnClickResumeButton()
    {
        GameHandler.Instance.TogglePauseGame();// goi ham TogglePauseGame de tiep tuc game, ham nay se duoc goi khi click vao nut Resume tren UI tam dung
    }
    public void OnclickSettingsButton()
    {
        SettingUI.Instance.Show();// goi ham Show de hien thi UI settings, ham nay se duoc goi khi click vao nut Settings tren UI tam dung
    }
}
