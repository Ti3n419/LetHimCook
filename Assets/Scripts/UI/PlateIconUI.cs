using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateIconUI : MonoBehaviour
{
    [SerializeField] private PlateKitchenObject plateKitchenObject;
    [SerializeField] private Transform iconTemplate;
    void Awake()
    {
        iconTemplate.gameObject.SetActive(false);// tat doi tuong iconTemplate de khong hien thi
    }
    private void Start()
    {
        plateKitchenObject.OnIngredientAdded += PlateKitchenObject_OnIngredientAdded;// dang ky su kien khi co nguyen lieu duoc them vao dia
        plateKitchenObject.OnPlateCleared += PlateKitchenObject_OnPlateCleared;// THÊM DÒNG NÀY: Lắng nghe sự kiện đĩa bị clear
    }
    // THÊM HÀM NÀY
    private void PlateKitchenObject_OnPlateCleared(object sender, EventArgs e)
    {
        // Update lại UI. Nó sẽ destroy hết icon cũ và không vẽ thêm gì vì list đồ ăn đã rỗng
        UpdateVisual();
    }

    private void PlateKitchenObject_OnIngredientAdded(object sender, PlateKitchenObject.OnIngredientAddedEventArgs e)// xu ly su kien khi co nguyen lieu duoc them vao dia
    {
        this.UpdateVisual();
    }
    private void UpdateVisual()// cap nhat hinh anh tren UI khi co nguyen lieu duoc them vao dia
    {
        foreach (Transform child in transform)// duyet qua tat ca doi tuong con cua iconTemplate
        {
            if (child == iconTemplate) continue;// neu doi tuong con la iconTemplate thi bo qua
            Destroy(child.gameObject);// huy tat ca doi tuong con khac
        }
        foreach (KitchenObjsSO kitchenObjsSO in plateKitchenObject.GetKitchenObjsSOList())// duyet qua danh sach nguyen lieu tren dia
        {
            Transform iconTransform = Instantiate(iconTemplate, transform);// tao doi tuong icon moi tu iconTemplate lam con cua iconTemplate
            iconTransform.gameObject.SetActive(true);// hien thi doi tuong icon moi
            iconTransform.GetComponent<PlateIconSingleUI>().SetKitchenObjectSO(kitchenObjsSO);// set hinh anh cho doi tuong icon moi

        }
    }
}
