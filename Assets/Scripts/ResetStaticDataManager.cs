using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetStaticDataManager : MonoBehaviour// lop nay de reset su kien static khi load lai scene, tranh loi su kien bi goi lap lai khi load lai scene
{
    void Awake()
    {
        CuttingCounter.ResetStaticData();// reset su kien OnAnyCut khi load lai scene, tranh loi su kien OnAnyCut bi goi lap lai khi load lai scene
        BaseCounter.ResetStaticData();// reset su kien OnAnyObjectPlacedHere khi load lai scene, tranh loi su kien OnAnyObjectPlacedHere bi goi lap lai khi load lai scene
        TrashCounter.ResetStaticData();// reset su kien OnAnyObjectTrashed khi load lai scene
    }
}
