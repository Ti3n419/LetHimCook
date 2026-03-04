using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarUI : MonoBehaviour
{
    [SerializeField] private Image barImage;
    [SerializeField] GameObject hasProgressGameObject;// doi tuong co tien do can hien thi
    private IHasProgress hasProgress;
    void Start()
    {
        hasProgress = hasProgressGameObject.GetComponent<IHasProgress>();// lay giao dien IHasProgress tu doi tuong
        hasProgress.OnProgressChanged += HasProgress_OnProgressChanged;// dang ky su kien khi tien do cat thay doi
        barImage.fillAmount = 0f;
        HideBar();
    }

    private void HasProgress_OnProgressChanged(object sender, IHasProgress.OnProgressChangeEventArgs e)// xu ly su kien khi tien do cat thay doi
    {
        barImage.fillAmount = e.progressNormalized;// cap nhat thanh tien do
        if(e.progressNormalized == 0f || e.progressNormalized == 1f)
        {
            HideBar();
        }
        else
        {
            ShowBar();
        }
    }
    void ShowBar()
    {
        gameObject.SetActive(true);
    }
    void HideBar()
    {
        gameObject.SetActive(false);
    }
}
