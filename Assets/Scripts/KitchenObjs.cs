using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KitchenObjs : MonoBehaviour
{
    [SerializeField] private KitchenObjsSO kitchenObjsSO;
    private IKitchenObjParent kitchenObjParent;// counter hoac playerCtrl chua doi tuong bep
    public KitchenObjsSO GetKitchenObjsSO()
    {
        return kitchenObjsSO;
    }
    public void SetKitchenObjectParent(IKitchenObjParent kitchenObjParent)// dat counter hoac playerCtrl cho doi tuong bep
    {
        if (this.kitchenObjParent != null)// neu doi tuong bep da co counter hoac playerCtrl thi xoa no di
        {
            this.kitchenObjParent.ClearKitchenObjs();
        }

        this.kitchenObjParent = kitchenObjParent;

        if (kitchenObjParent.HasKitchenObjs())// neu counter hoac playerCtrl da co doi tuong bep thi bao loi
        {
            Debug.LogError("IKitchenObjParent da co doi tuong bep");
            return;
        }

        kitchenObjParent.SetKitchenObjs(this);// dat doi tuong bep tren counter hoac playerCtrl
        transform.parent = kitchenObjParent.GetKitchenObjFollowTransform();// dat cha cho doi tuong bep la counter hoac playerCtrl
        transform.localPosition = Vector3.zero;// dat vi tri doi tuong bep ve vi tri counter hoac playerCtrl
    }

    public IKitchenObjParent GetKitchenObjParent()// lay counter hoac playerCtrl chua doi tuong bep
    {
        return kitchenObjParent;
    }
    public void DespawnSelf()
    {
        kitchenObjParent.ClearKitchenObjs();
        // If this is a plate, clear its state before returning to pool
        if (this is PlateKitchenObject)
        {
            (this as PlateKitchenObject).ClearPlate();
        }
        // 🔴 THÊM DÒNG NÀY ĐỂ FIX BUG: 
        // Ép object phải quên Parent cũ đi trước khi bị cất vào Pool, 
        // tránh việc sau này bị tái sử dụng nó lại gọi nhầm hàm ClearKitchenObjs() của Parent cũ.
        kitchenObjParent = null;
        gameObject.SetActive(false);
    }
    public bool TryGetPlate(out PlateKitchenObject plateKitchenObject)// kiem tra doi tuong bep co phai la dia khong
    {
        if (this is PlateKitchenObject)// neu doi tuong bep la dia
        {
            plateKitchenObject = this as PlateKitchenObject;// chuyen doi doi tuong bep thanh dia
            return true;
        }
        else
        {
            plateKitchenObject = null;// gan dia bang null
            return false;
        }
    }
    public static KitchenObjs SpawnKitchenObjs(KitchenObjsSO kitchenObjsSO, IKitchenObjParent kitchenObjParent)// tao doi tuong bep moi tren counter hoac playerCtrl
    {
        //Transform kichenObjTransform = Instantiate(kitchenObjsSO.prefab);// tao doi tuong bep moi
        GameObject kichenObjTransform = PoolManager.Instance.GetFromPool(kitchenObjsSO.prefab.gameObject);
        KitchenObjs kitchenObjs = kichenObjTransform.GetComponent<KitchenObjs>();
        kitchenObjs.SetKitchenObjectParent(kitchenObjParent);// dat counter hoac playerCtrl cho doi tuong bep
        return kitchenObjs;
    }
}
