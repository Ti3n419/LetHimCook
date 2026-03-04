using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryManagerSingleUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeNameText;// bien de hien thi ten cong thuc trong UI
    [SerializeField] private Transform iconContainer;// bien de chua cac icon mon an trong UI
    [SerializeField] private Transform iconTemplate;// bien de tao ra cac icon mon an moi trong UI

    private void Awake()
    {
        iconTemplate.gameObject.SetActive(false);// tat iconTemplate de khong hien thi trong UI
    }
    public void SetRecipeSO(RecipeSO recipeSO)// ham de dat ten cong thuc trong UI
    {
        recipeNameText.text = recipeSO.recipeName;// dat ten cong thuc trong UI bang ten cong thuc trong RecipeSO
        foreach(Transform child in iconContainer)
        {
            if(child == iconTemplate) continue;
            Destroy(child.gameObject);
        }
        foreach(KitchenObjsSO kitchenObjsSO in recipeSO.kitchenObjsSOList)// vong lap de tao ra cac icon mon an moi trong UI tu danh sach kitchenObjsSOList trong RecipeSO
        {
            Transform iconTransform = Instantiate(iconTemplate, iconContainer);
            iconTransform.gameObject.SetActive(true);
            iconTransform.GetComponent<Image>().sprite = kitchenObjsSO.sprite;// dat hinh anh icon mon an trong UI bang hinh anh trong KitchenObjsSO
        }
    }
}
