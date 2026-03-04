using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingCounterVisual : MonoBehaviour
{
    private const string CUT = "Cut";
    [SerializeField] private CuttingCounter cuttingCounter;
    private Animator anim;
    void Awake()
    {
        anim = transform.GetComponent<Animator>();
    }
    void Start()
    {
        cuttingCounter.OnCut += CuttingCounter_OnCut;// dang ky su kien khi bat dau cat
    }

    private void CuttingCounter_OnCut(object sender, EventArgs e)// xu ly su kien khi bat dau cat
    {
        anim.SetTrigger(CUT);
    }
}
