using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateKitchenObject : KitchenObjs
{
    public event EventHandler OnPlateCleared;
    public event EventHandler<OnIngredientAddedEventArgs> OnIngredientAdded;// su kien khi co nguyen lieu duoc them vao dia
    public class OnIngredientAddedEventArgs : EventArgs
    {
        public KitchenObjsSO kitchenObjsSO;// nguyen lieu duoc them vao dia
    }
    [SerializeField] private List<KitchenObjsSO> validKitchenObjSOList;// danh sach nguyen lieu hop le tren dia
    private List<KitchenObjsSO> kitchenObjsSOList = new List<KitchenObjsSO>();
    public bool TryAddIngredient(KitchenObjsSO kitchenObjsSO)
    {
        if(!validKitchenObjSOList.Contains(kitchenObjsSO))// neu nguyen lieu khong hop le thi bo qua
        {
            return false;
        }
        if(kitchenObjsSOList.Contains(kitchenObjsSO))// neu dia da co nguyen lieu thi bo qua
        {
            return false;
        }
        else
        {
            kitchenObjsSOList.Add(kitchenObjsSO);
            OnIngredientAdded?.Invoke(this, new OnIngredientAddedEventArgs
            {
                kitchenObjsSO = kitchenObjsSO
            });// goi su kien khi co nguyen lieu duoc them vao dia
            return true;
        }
    }
    public List<KitchenObjsSO> GetKitchenObjsSOList()
    {
        return kitchenObjsSOList;
    }

    public void ClearPlate()
    {
        kitchenObjsSOList.Clear();
        OnPlateCleared?.Invoke(this, EventArgs.Empty);
    }
}
