using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCounter : BaseCounter
{
    [SerializeField] private KitchenObjsSO kitchenObjsSO;
    public override void Interact(PlayerCtrl player)// xu ly tuong tac voi counter
    {
        if (!HasKitchenObjs())// neu tren counter chua co doi tuong bep
        {
            if (player.HasKitchenObjs())// neu player dang cam doi tuong bep
            {
                player.GetKitchenObjs().SetKitchenObjectParent(this);// dat doi tuong bep tren counter
            }
            else
            {
                return;
            }
        }
        else
        {
            if (player.GetKitchenObjs())// neu player dang cam doi tuong bep
            {
                if(player.GetKitchenObjs().TryGetPlate(out PlateKitchenObject plateKitchenObject))// kiem tra doi tuong bep tren player co phai la dia khong
                {
                    if(plateKitchenObject.TryAddIngredient(GetKitchenObjs().GetKitchenObjsSO()))// neu co the them nguyen lieu vao dia
                    {
                        GetKitchenObjs().DespawnSelf();// huy doi tuong bep tren counter
                    }
                }
                else// neu doi tuong bep tren player khong phai la dia ma la gi do khac
                {
                    if(GetKitchenObjs().TryGetPlate(out plateKitchenObject))// kiem tra doi tuong bep tren counter co phai la dia khong
                    {
                        // neu doi tuong bep tren counter la dia thi khong lam gi ca
                        if(plateKitchenObject.TryAddIngredient(player.GetKitchenObjs().GetKitchenObjsSO()))// them nguyen lieu tren player vao dia tren counter
                        {
                            player.GetKitchenObjs().DespawnSelf();
                        }
                    }               
                }
            }
            else
            {
                GetKitchenObjs().SetKitchenObjectParent(player);// dat doi tuong bep cho player
            }
        }
    }  
}
