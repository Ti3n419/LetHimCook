using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlateIconSingleUI : MonoBehaviour
{
    [SerializeField] private Image image;
    public void SetKitchenObjectSO(KitchenObjsSO kitchenObjsSO)// set hinh anh cho doi tuong icon moi
    {
        image.sprite = kitchenObjsSO.sprite;// set hinh anh cho doi tuong icon moi
    }
    
        
    
}
