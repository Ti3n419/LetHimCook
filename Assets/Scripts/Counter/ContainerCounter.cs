using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContainerCounter : BaseCounter
{
    public event EventHandler OnPlayerGrabObj;// su kien khi player lay obj tu container counter
    [SerializeField] private KitchenObjsSO kitchenObjsSO;

    public override void Interact(PlayerCtrl player)// xu ly tuong tac voi counter
    {
        if (!player.HasKitchenObjs())
        {
            KitchenObjs.SpawnKitchenObjs(kitchenObjsSO, player);// tao doi tuong bep moi cho player
            OnPlayerGrabObj?.Invoke(this, EventArgs.Empty);// goi su kien khi player lay obj tu container counter
        }


    }


}
