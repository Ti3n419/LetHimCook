using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashCounter : BaseCounter
{
    public static event EventHandler OnAnyObjectTrashed;// su kien khi co doi tuong bep bi xoa tren counter nay, su kien nay se duoc goi khi co doi tuong bep bi xoa tren counter nay
    new public static void ResetStaticData()// ham nay de reset su kien OnAnyObjectTrashed khi load lai scene, tranh loi su kien OnAnyObjectTrashed bi goi lap lai khi load lai scene
    {
        OnAnyObjectTrashed = null;
    }
    public override void Interact(PlayerCtrl playerCtrl)
    {
        if (playerCtrl.HasKitchenObjs())// neu player dang cam doi tuong bep
        {
            playerCtrl.GetKitchenObjs().DespawnSelf();// huy doi tuong bep tren player
            OnAnyObjectTrashed?.Invoke(this, EventArgs.Empty);// goi su kien khi co doi tuong bep bi xoa tren counter nay
        }
    }
}
