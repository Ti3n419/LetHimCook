using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoaderCallBack : MonoBehaviour// lop nay de goi ham LoaderCallBack khi scene loading duoc load xong, de load scene can load
{
    private bool isFistUpdate = true;// bien de dam bao ham LoaderCallBack chi duoc goi 1 lan khi scene loading duoc load xong, tranh loi goi lap lai khi scene loading duoc load xong nhieu lan
    private void Update()// ham Update se duoc goi moi khung hinh, khi scene loading duoc load xong thi ham Update se duoc goi va goi ham LoaderCallBack de load scene can load
    {
        if(isFistUpdate)
        {
            isFistUpdate = false;
            Loader.LoaderCallBack();// goi ham LoaderCallBack de load scene can load, ham nay se duoc goi khi scene loading duoc load xong
        }
    }
}
