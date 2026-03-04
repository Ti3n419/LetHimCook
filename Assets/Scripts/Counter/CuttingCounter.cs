using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingCounter : BaseCounter, IHasProgress
{
    public static EventHandler OnAnyCut;// su kien khi cat, su kien nay se duoc goi khi nguoi choi cat mon an tren counter nay
    new public static void ResetStaticData()// ham nay de reset su kien OnAnyCut khi load lai scene, tranh loi su kien OnAnyCut bi goi lap lai khi load lai scene
    {
        OnAnyCut = null;
    }
    public event EventHandler<IHasProgress.OnProgressChangeEventArgs> OnProgressChanged;// su kien khi tien do cat thay doi
    public EventHandler OnCut;// su kien khi cat

    [SerializeField] private CuttingRecipeSO[] cuttingRecipeSOArray;
    private int cuttingProgress;
    public override void Interact(PlayerCtrl player)
    {
        if (!HasKitchenObjs())// neu tren counter chua co doi tuong bep
        {
            if (player.HasKitchenObjs())// neu player dang cam doi tuong bep
            {
                if (HasRecipeWithInput(player.GetKitchenObjs().GetKitchenObjsSO()))// neu co cong thuc cat voi doi tuong bep dau vao
                {
                    player.GetKitchenObjs().SetKitchenObjectParent(this);// dat doi tuong bep tren counter
                    cuttingProgress = 0;
                    CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(GetKitchenObjs().GetKitchenObjsSO());// lay cong thuc cat voi doi tuong bep dau vao
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangeEventArgs
                    {
                        progressNormalized = (float)cuttingProgress / cuttingRecipeSO.cuttingProgressMax// tien do cat = tien do cat hien tai / tien do cat toi da
                    });// goi su kien khi tien do cat thay doi
                }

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
            }
            else
            {
                GetKitchenObjs().SetKitchenObjectParent(player);// dat doi tuong bep cho player
            }
        }
    }
    public override void InteractAlternate(PlayerCtrl player)
    {
        if (HasKitchenObjs() && HasRecipeWithInput(GetKitchenObjs().GetKitchenObjsSO()))// neu tren counter co doi tuong bep va co cong thuc cat voi doi tuong bep dau vao
        {
            this.cuttingProgress++;// tang tien do cat len 1

            OnCut?.Invoke(this, EventArgs.Empty);// goi su kien khi cat
            //Debug.Log(OnAnyCut.GetInvocationList().Length);// in ra so luong su kien da dang ky cho su kien cat, de kiem tra xem su kien OnAnyCut co duoc goi hay khong
            OnAnyCut?.Invoke(this, EventArgs.Empty);// goi su kien khi cat, su kien nay se duoc goi khi nguoi choi cat mon an tren counter nay

            CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(GetKitchenObjs().GetKitchenObjsSO());// lay cong thuc cat voi doi tuong bep dau vao

            OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangeEventArgs
            {
                progressNormalized = (float)cuttingProgress / cuttingRecipeSO.cuttingProgressMax// tien do cat = tien do cat hien tai / tien do cat toi da
            });// goi su kien khi tien do cat thay doi

            if (cuttingProgress >= cuttingRecipeSO.cuttingProgressMax)
            {
                KitchenObjsSO inputKitchenObjSO = GetOutputForInput(GetKitchenObjs().GetKitchenObjsSO());// lay doi tuong bep dau ra tu doi tuong bep dau vao

                GetKitchenObjs().DespawnSelf();// huy doi tuong bep tren counter

                KitchenObjs.SpawnKitchenObjs(inputKitchenObjSO, this);// tao doi tuong bep moi tren counter
            }

        }
    }
    private bool HasRecipeWithInput(KitchenObjsSO inputKitchenObjSO)// kiem tra xem co cong thuc cat voi doi tuong bep dau vao khong
    {
        CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(inputKitchenObjSO);
        return cuttingRecipeSO != null;
    }
    private KitchenObjsSO GetOutputForInput(KitchenObjsSO inputKitchenObjSO)// lay doi tuong bep dau ra tu doi tuong bep dau vao
    {
        CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(inputKitchenObjSO);
        if (inputKitchenObjSO != null)
        {
            return cuttingRecipeSO.output;
        }
        return null;
    }
    private CuttingRecipeSO GetCuttingRecipeSOWithInput(KitchenObjsSO inputKitchenObjSO)// lay cong thuc cat voi doi tuong bep dau vao
    {
        foreach (CuttingRecipeSO cuttingRecipeSO in cuttingRecipeSOArray)
        {
            if (cuttingRecipeSO.input == inputKitchenObjSO)
            {
                return cuttingRecipeSO;
            }
        }
        return null;
    }
}
