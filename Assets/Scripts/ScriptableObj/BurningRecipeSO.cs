using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "BurningRecipeSO", menuName = "ScriptableObjects/BurningRecipeSO")]
public class BurningRecipeSO : ScriptableObject
{
    public KitchenObjsSO input;
    public KitchenObjsSO output;
    public float burningTimerMax;
}
