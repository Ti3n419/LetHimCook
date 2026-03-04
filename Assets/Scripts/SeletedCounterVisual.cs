using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeletedCounterVisual : MonoBehaviour
{
    [SerializeField] BaseCounter baseCounter;
    [SerializeField] GameObject[] visualGameObjectArray;

    private void Start()
    {
        PlayerCtrl.Instance.OnSelectedCounterChanged += PlayerCtrl_OnSelectedCounterChanged;// dang ky su kien khi doi vat the tuong tac duoc chon
    }

    private void PlayerCtrl_OnSelectedCounterChanged(object sender, PlayerCtrl.OnSelectedCounterChangedEventArgs e)// xu ly su kien khi doi vat the tuong tac duoc chon
    {
        if (e.selectedCounter == baseCounter)
        {
            Show();
        }
        else
        {
            Hide();
        }
    }
    private void Show()
    {
        foreach (var visualGameObject in visualGameObjectArray) 
        {
            visualGameObject.SetActive(true); 
        }

    }
    private void Hide()
    {
        foreach (var visualGameObject in visualGameObjectArray) 
        {
            visualGameObject.SetActive(false); 
        }
    }
}
