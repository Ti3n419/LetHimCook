using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveBurningUI : MonoBehaviour
{
    [SerializeField]private StoveCounter stoveCounter;
    private void Start()
    {
        stoveCounter.OnProgressChanged += StoveCounter_OnProgressChanged;// dang ky su kien khi trang thai stove thay doi de hien thi UI stove burning, ham nay se duoc goi khi trang thai stove thay doi tu Normal sang Burning
        Hide();
    }

    private void StoveCounter_OnProgressChanged(object sender, IHasProgress.OnProgressChangeEventArgs e)// ham nay se duoc goi khi trang thai stove thay doi tu Normal sang Burning, su kien nay se duoc goi trong ham FixedUpdate cua StoveCounter khi trang thai stove la Frying va fryingTimer dat den fryingTimeMax
    {
        float burnShowProgressAmount = 0.5f;// gia tri burn show progress de hien thi UI stove burning, khi burn show progress dat den gia tri nay thi se hien thi UI stove burning
        bool show = stoveCounter.IsFried() && e.progressNormalized > burnShowProgressAmount;// neu burn show progress lon hon gia tri burn show progress de hien thi UI stove burning thi se hien thi UI stove burning
        if(show)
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
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }

}
