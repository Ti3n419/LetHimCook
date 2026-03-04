using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateCompleteVisual : MonoBehaviour
{
    [Serializable]
    public struct KitchenObjsSO_GameObject// cau truc chua thong tin nguyen lieu va doi tuong gameObject tuong ung
    {
        public KitchenObjsSO kitchenObjsSO;
        public GameObject gameObject;
    }
    [SerializeField] private PlateKitchenObject plateKitchenObject;
    [SerializeField] private List<KitchenObjsSO_GameObject> kitchenObjsSOGameObjectList;// danh sach nguyen lieu va doi tuong gameObject tuong ung
    private void Start()
    {
        plateKitchenObject.OnIngredientAdded += PlateKitchenObject_OnIngredientAdded;// dang ky su kien khi co nguyen lieu duoc them vao dia
        plateKitchenObject.OnPlateCleared += PlateKitchenObject_OnPlateCleared;
        foreach(KitchenObjsSO_GameObject kitchenObjsSOGameObject in kitchenObjsSOGameObjectList)// duyet qua danh sach nguyen lieu va doi tuong gameObject tuong ung
        {
            kitchenObjsSOGameObject.gameObject.SetActive(false);// an tat ca doi tuong gameObject tuong ung
        }
    }
    private void PlateKitchenObject_OnPlateCleared(object sender, EventArgs e)
    {
        foreach(KitchenObjsSO_GameObject kitchenObjsSOGameObject in kitchenObjsSOGameObjectList)
        {
            kitchenObjsSOGameObject.gameObject.SetActive(false);
        }
    }
    private void PlateKitchenObject_OnIngredientAdded(object sender, PlateKitchenObject.OnIngredientAddedEventArgs e)// xu ly su kien khi co nguyen lieu duoc them vao dia
    {
        foreach(KitchenObjsSO_GameObject kitchenObjsSOGameObject in kitchenObjsSOGameObjectList)// duyet qua danh sach nguyen lieu va doi tuong gameObject tuong ung
        {
            if(kitchenObjsSOGameObject.kitchenObjsSO == e.kitchenObjsSO)// neu nguyen lieu duoc them vao dia trung voi nguyen lieu trong danh sach
            {
                kitchenObjsSOGameObject.gameObject.SetActive(true);// hien thi doi tuong gameObject tuong ung
            }
        }
    } 
}
