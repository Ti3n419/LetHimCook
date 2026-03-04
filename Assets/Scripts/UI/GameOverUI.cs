using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeDeliveredText;
    [SerializeField] private Button mainMenuButton;
    void Start()
    {
        GameHandler.Instance.OnStateChanged += GameHandler_OnStateChanged;// dang ky su kien thay doi trang thai cua game
        this.Hide();
    }

    private void GameHandler_OnStateChanged(object sender, EventArgs e)
    {
        if(GameHandler.Instance.IsGameOver())// neu trang thai game over thi hien thi text game over
        {
            this.Show();
            recipeDeliveredText.text = DeliveryManager.Instance?.GetSuccessfulRecipesAmount().ToString();// cap nhat text so don hang da giao moi khung hinh voi gia tri duoc lay tu DeliveryManager
        }
        else
        {
            this.Hide();
        }
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
    public void OnClickMainMenuButton()
    {
        Loader.Load(Loader.Scene.MainMenuScene);// goi ham Load de load scene MainMenuScene, ham Load se load scene LoadingScene truoc, khi scene LoadingScene duoc load xong thi se goi ham LoaderCallBack de load scene MainMenuScene
    }
}
