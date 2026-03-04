using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeFailed;// su kien khi giao hang that bai, su kien nay se duoc goi khi thoi gian giao hang het va nguoi choi van chua giao hang thanh cong
    public event EventHandler OnRecipeSuccess;// su kien khi giao hang thanh cong, su kien nay se duoc goi khi nguoi choi giao hang thanh cong va con thoi gian giao hang
    public static DeliveryManager Instance { get; private set; }
    [SerializeField] private RecipeListSO recipeListSO;
    private List<RecipeSO> waitingRecipeSOList = new List<RecipeSO>();
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 4f;
    private int waitingRecipeMax = 4;
    private int successfulRecipesAmount;// bien dem so luong cong thuc da giao thanh cong
   
    void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        spawnRecipeTimer += Time.deltaTime;
        if(spawnRecipeTimer > spawnRecipeTimerMax)
        {
            spawnRecipeTimer = 0f;
            if(GameHandler.Instance.IsGamePlaying() && waitingRecipeSOList.Count < waitingRecipeMax)
            {
                RecipeSO waitingRecipeSO = recipeListSO.recipeSOList[UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count)];
                waitingRecipeSOList.Add(waitingRecipeSO);
                //Debug.Log(waitingRecipeSO.recipeName);
                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);// goi su kien khi co cong thuc moi duoc tao ra trong danh sach dang doi
            }
        }
    }
    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)// ham nay se duoc goi khi nguoi choi dat dia len counter giao hang
    {
        for(int i =0 ; i < waitingRecipeSOList.Count; i++)// duyet qua tung cong thuc dang doi
        {
            RecipeSO waitingRecipeSO = waitingRecipeSOList[i];// lay cong thuc dang doi
            if(waitingRecipeSO.kitchenObjsSOList.Count == plateKitchenObject.GetKitchenObjsSOList().Count)// so sanh so luong mon an tren dia va trong cong thuc
            {
                bool plateContentsMatchesRecipe = true;// bien kiem tra xem mon an tren dia co giong cong thuc khong
                foreach(KitchenObjsSO recipeKitchenObjsSO in waitingRecipeSO.kitchenObjsSOList)// so sanh tung mon an trong cong thuc
                {
                    bool ingredientFound = false;// bien kiem tra xem mon an trong cong thuc co trong dia hay khong
                    foreach(KitchenObjsSO plateKitchenObjsSO in plateKitchenObject.GetKitchenObjsSOList())// so sanh tung mon an tren dia va trong cong thuc
                    {
                        if(recipeKitchenObjsSO == plateKitchenObjsSO)
                        {
                           ingredientFound = true;// neu mon an trong cong thuc co trong dia thi dat bien kiem tra la true
                           break;
                        }
                    }
                    if(!ingredientFound)// neu mon an trong cong thuc khong co trong dia thi dat bien kiem tra la false
                    {
                        plateContentsMatchesRecipe = false;// dat bien kiem tra la false 
                       
                    }
                }
                if(plateContentsMatchesRecipe)// deliver the correct recipe!
                {

                    waitingRecipeSOList.RemoveAt(i);// xoa cong thuc da giao thanh cong khoi danh sach dang doi
                    //Debug.Log("Deliever correct recipe");
                    successfulRecipesAmount++;// tang so luong cong thuc da giao thanh cong len 1
                    OnRecipeCompleted?.Invoke(this, EventArgs.Empty);// goi su kien giao hang thanh cong
                    OnRecipeSuccess?.Invoke(this, EventArgs.Empty);// goi su kien giao hang thanh cong va con thoi gian giao hang
                    return;
                }
            }
        }
        //No matches found!
        //Player did not deliver a correcct recipe
        Debug.Log("Player did not deliver a correct recipe!"); 
        OnRecipeFailed?.Invoke(this, EventArgs.Empty);// goi su kien giao hang that bai
    }
    public List<RecipeSO> GetWaitingRecipeSOList()
    {
        return waitingRecipeSOList;
    }
     public int GetSuccessfulRecipesAmount()
    {
        return successfulRecipesAmount;
    }
}
