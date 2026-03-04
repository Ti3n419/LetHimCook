using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WaitingStartUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI waitingToStartText;
    private void Start()
    {
        GameHandler.Instance.OnStateChanged += GameHandler_OnStateChanged;// dang ky su kien thay doi trang thai cua game
        this.Show();
    }

    private void GameHandler_OnStateChanged(object sender, EventArgs e)
    {
        if(GameHandler.Instance.IsWaitingToStart())
        {
            this.Show();
        }
        else
        {
            this.Hide();
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
