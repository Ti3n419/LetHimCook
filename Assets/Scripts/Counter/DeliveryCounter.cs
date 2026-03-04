using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryCounter : BaseCounter
{
    public static DeliveryCounter Instance {get; private set;}
    private void Awake()
    {
        Instance = this;
    }
    public override void Interact(PlayerCtrl player)
    {
        if (player.HasKitchenObjs())
        {
           if(player.GetKitchenObjs().TryGetPlate(out PlateKitchenObject plateKitchenObject))// kiem tra xem vat the tren tay nguoi choi co phai la dia khong
            {
                DeliveryManager.Instance.DeliverRecipe(plateKitchenObject);// goi ham giao mon an
                player.GetKitchenObjs().DespawnSelf();// xoa vat the tren tay nguoi choi
            }
        }
    }
}
