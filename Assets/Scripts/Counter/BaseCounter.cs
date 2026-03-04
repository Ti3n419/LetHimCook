using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseCounter : MonoBehaviour, IKitchenObjParent
{
    public static event EventHandler OnAnyObjectPlacedHere;// su kien khi co doi tuong bep duoc dat tren counter nay, su kien nay se duoc goi khi co doi tuong bep duoc dat tren counter nay
    public static void ResetStaticData()// ham nay de reset su kien OnAnyObjectPlacedHere khi load lai scene, tranh loi su kien OnAnyObjectPlacedHere bi goi lap lai khi load lai scene
    {
        OnAnyObjectPlacedHere = null;
    }
    [SerializeField] private Transform counterTopPoint;
    private KitchenObjs kitchenObjs;

    public virtual void Interact(PlayerCtrl player)
    {
        Debug.Log("BaseCounter Interact");
    }
    public virtual void InteractAlternate(PlayerCtrl player)
    {
        Debug.Log("BaseCounter InteractAlternate");
    }

    public Transform GetKitchenObjFollowTransform()
    {
        return counterTopPoint;
    }

    public void SetKitchenObjs(KitchenObjs kitchenObjs)
    {
        this.kitchenObjs = kitchenObjs;
        if(kitchenObjs != null)
        {
            OnAnyObjectPlacedHere?.Invoke(this, EventArgs.Empty);// goi su kien khi co doi tuong bep duoc dat tren counter nay
        }
    }

    public KitchenObjs GetKitchenObjs()
    {
        return kitchenObjs;
    }

    public void ClearKitchenObjs()
    {
        kitchenObjs = null;
    }

    public bool HasKitchenObjs()
    {
        return kitchenObjs != null;
    }
}
