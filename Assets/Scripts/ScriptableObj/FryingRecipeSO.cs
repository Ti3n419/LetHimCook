using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "FryingRecipeSO", menuName = "ScriptableObjects/FryingRecipeSO")]
public class FryingRecipeSO : ScriptableObject
{
    public KitchenObjsSO input;
    public KitchenObjsSO output;
    public float fryingTimeMax;
}
