using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "KitchenObj", menuName = "ScriptableObjects/KitchenObj")]
public class KitchenObjsSO : ScriptableObject
{
    public Transform prefab;
    public Sprite sprite;
    public string objName;
}
