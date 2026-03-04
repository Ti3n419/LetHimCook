using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveCounter : BaseCounter, IHasProgress
{
    public enum State
    {
    Idle, Frying, Fried, Burned
    }   
    public event EventHandler<IHasProgress.OnProgressChangeEventArgs> OnProgressChanged;// su kien khi tien do nuong thit thay doi
    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;// su kien thay doi trang thai
    public class OnStateChangedEventArgs : EventArgs// lop su kien thay doi trang thai
    {
        public State state;
    }
    private State state;
    [SerializeField] private FryingRecipeSO[] fryingRecipeSOArray;
    [SerializeField] private BurningRecipeSO[] burningRecipeSOArray;
    [SerializeField] private float fryingTimer;
    [SerializeField] private float burningTimer;

    private FryingRecipeSO fryingRecipeSO;
    private BurningRecipeSO burningRecipeSO;

    private void Start()
    {
        state = State.Idle;
    }
    void FixedUpdate()
    {
        if (HasKitchenObjs())
        {
            switch (state)
            {
                case State.Idle:
                    break;
                case State.Frying:
                    fryingTimer += Time.fixedDeltaTime;

                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangeEventArgs
                    {
                        progressNormalized = fryingTimer / fryingRecipeSO.fryingTimeMax
                    });// goi su kien khi tien do nuong thit thay doi

                    if (fryingTimer >= fryingRecipeSO.fryingTimeMax)
                    {

                        GetKitchenObjs().DespawnSelf();// huy doi tuong bep hien tai
                        KitchenObjs.SpawnKitchenObjs(fryingRecipeSO.output, this);// tao doi tuong bep moi tren counter
                        state = State.Fried;
                        burningTimer = 0f;
                        burningRecipeSO = GetBurningRecipeSOWithInput(GetKitchenObjs().GetKitchenObjsSO());// khoi tao cong thuc lam chay thit o day de tranh loi khi lam chay thit xong 
                                                                                                           //, mieng thit fried despawnSelf va khong the lay cong thuc lam chay thit voi doi tuong bep dau vao
                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        });// goi su kien thay doi trang thai


                    }
                    break;
                case State.Fried:
                    burningTimer += Time.fixedDeltaTime;
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangeEventArgs
                    {
                        progressNormalized = burningTimer / burningRecipeSO.burningTimerMax
                    });// goi su kien khi tien do nuong thit thay doi
                    if (burningTimer >= burningRecipeSO.burningTimerMax)
                    {
                        GetKitchenObjs().DespawnSelf();// huy doi tuong bep hien tai
                        KitchenObjs.SpawnKitchenObjs(burningRecipeSO.output, this);// tao doi tuong bep moi tren counter                        
                        state = State.Burned;
                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        });// goi su kien thay doi trang thai
                        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangeEventArgs
                        {
                            progressNormalized = 0f
                        });// goi su kien khi tien do nuong thit thay doi
                    }
                    break;
                case State.Burned:
                    break;
            }
            Debug.Log(state);
        }
    }
    public override void Interact(PlayerCtrl player)
    {
        if (!HasKitchenObjs())// neu tren counter chua co doi tuong bep
        {
            if (player.HasKitchenObjs())// neu player dang cam doi tuong bep
            {
                if (HasRecipeWithInput(player.GetKitchenObjs().GetKitchenObjsSO()))// neu co cong thuc nuong thit voi doi tuong bep dau vao
                {
                    player.GetKitchenObjs().SetKitchenObjectParent(this);// dat doi tuong bep tren counter
                    // khoi tao cong thuc nuong thit o day de tranh loi khi nuong thit xong , mieng thit uncooked desawnSelf va khong the lay cong thuc nuong thit voi doi tuong bep dau vao
                    fryingRecipeSO = GetFryingRecipeSOWithInput(GetKitchenObjs().GetKitchenObjsSO());// lay cong thuc nuong thit voi doi tuong bep dau vao
                    state = State.Frying;// chuyen trang thai sang dang nuong thit
                    fryingTimer = 0f;
                    OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                    {
                        state = state
                    });// goi su kien thay doi trang thai
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangeEventArgs
                    {
                        progressNormalized = fryingTimer / fryingRecipeSO.fryingTimeMax
                    });// goi su kien khi tien do nuong thit thay doi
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
                        
                        state = State.Idle;

                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        });// goi su kien thay doi trang thai

                        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangeEventArgs
                        {
                            progressNormalized = 0f
                        });// goi su kien khi tien do nuong thit thay doi
                    }
                }
            }
            else
            {
                GetKitchenObjs().SetKitchenObjectParent(player);// dat doi tuong bep cho player
                state = State.Idle;
                OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                {
                    state = state
                });// goi su kien thay doi trang thai
                OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangeEventArgs
                {
                    progressNormalized = 0f
                });// goi su kien khi tien do nuong thit thay doi
            }
        }
    }
    private bool HasRecipeWithInput(KitchenObjsSO inputKitchenObjSO)// kiem tra xem co cong thuc cat voi doi tuong bep dau vao khong
    {
        FryingRecipeSO fryingRecipeSO = GetFryingRecipeSOWithInput(inputKitchenObjSO);
        return fryingRecipeSO != null;
    }
    private KitchenObjsSO GetOutputForInput(KitchenObjsSO inputKitchenObjSO)// lay doi tuong bep dau ra tu doi tuong bep dau vao
    {
        FryingRecipeSO fryingRecipeSO = GetFryingRecipeSOWithInput(inputKitchenObjSO);
        if (fryingRecipeSO != null)
        {
            return fryingRecipeSO.output;
        }
        return null;
    }
    private FryingRecipeSO GetFryingRecipeSOWithInput(KitchenObjsSO inputKitchenObjSO)// lay cong thuc nuong thit voi doi tuong bep dau vao
    {
        foreach (FryingRecipeSO fryingRecipeSO in fryingRecipeSOArray)
        {
            if (fryingRecipeSO.input == inputKitchenObjSO)
            {
                return fryingRecipeSO;
            }
        }
        return null;
    }
    private BurningRecipeSO GetBurningRecipeSOWithInput(KitchenObjsSO inputKitchenObjSO)// lay cong thuc lam chay thit voi doi tuong bep dau vao
    {
        foreach (BurningRecipeSO burningRecipeSO in burningRecipeSOArray)
        {
            if (burningRecipeSO.input == inputKitchenObjSO)
            {
                return burningRecipeSO;
            }
        }
        return null;
    }
    public bool IsFried()
    {
        return state == State.Fried;
    }
}
