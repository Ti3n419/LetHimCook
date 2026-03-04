using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IKitchenObjParent
{
    public Transform GetKitchenObjFollowTransform();// lay vi tri tren counter de dat doi tuong bep
    public void SetKitchenObjs(KitchenObjs kitchenObjs);// dat doi tuong bep tren counter
    public KitchenObjs GetKitchenObjs();// lay doi tuong bep tren counter

    public void ClearKitchenObjs();// xoa doi tuong bep tren counter

    public bool HasKitchenObjs();// kiem tra xem co doi tuong bep tren counter hay khong
    
}
