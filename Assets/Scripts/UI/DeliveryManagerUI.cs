using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManagerUI : MonoBehaviour
{
    [SerializeField] private Transform container;// bien container de chua cac recipe hien co trong UI
    [SerializeField] private Transform recipeTemplate;// bien recipeTemplate de tao ra cac recipe moi trong UI
    private void Awake()
    {
        recipeTemplate.gameObject.SetActive(false);
    }
    private void Start()
    {
        DeliveryManager.Instance.OnRecipeSpawned += DeliveryManager_OnRecipeSpawned;// dang ky su kien khi co cong thuc moi duoc tao ra trong danh sach dang doi
        DeliveryManager.Instance.OnRecipeCompleted += DeliverManager_OnRecipeCompleted;// dang ky su kien khi giao hang thanh cong
        this.UpdateVisual();// cap nhat lai UI khi bat dau game, hien thi cac recipe co san trong danh sach dang doi
    }
    private void DeliveryManager_OnRecipeSpawned(object sender, EventArgs e)
    {
        this.UpdateVisual();// cap nhat lai UI khi co cong thuc moi duoc tao ra trong danh sach dang doi
    }

     private void DeliverManager_OnRecipeCompleted(object sender, EventArgs e)
    {
        this.UpdateVisual();// cap nhat lai UI khi giao hang thanh cong, xoa cong thuc da giao khoi danh sach dang doi
    }

    private void UpdateVisual()
    {
        foreach(Transform child in container)// vong lap de xoa tat ca cac recipe hien co trong container tru recipeTemplate
        {
            if(child == recipeTemplate)// neu child la recipeTemplate thi bo qua, khong xoa
            {
                continue;
            }
            Destroy(child.gameObject);
        }
        foreach (RecipeSO recipeSO in DeliveryManager.Instance?.GetWaitingRecipeSOList())// vong lap de tao ra cac recipe moi trong container tu danh sach waitingRecipeSOList trong DeliveryManager
        {
            Transform recipeTransform = Instantiate(recipeTemplate, container);
            recipeTransform.gameObject.SetActive(true);
            recipeTransform.GetComponent<DeliveryManagerSingleUI>().SetRecipeSO(recipeSO);// dat ten cong thuc trong UI bang ten cong thuc trong RecipeSO
        }
    }
}
