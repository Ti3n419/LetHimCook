using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContainerCounterVisual : MonoBehaviour
{
    private const string OPEN_CLOSE = "OpenClose";
    [SerializeField] private ContainerCounter containerCounter;
    private Animator anim;
    void Awake()
    {
        anim = transform.GetComponent<Animator>();
    }
    void Start()
    {
        containerCounter.OnPlayerGrabObj += ContainerCounter_OnPlayerGrabObj;// dang ky su kien khi player lay obj tu container counter
    }

    private void ContainerCounter_OnPlayerGrabObj(object sender, EventArgs e)// xu ly su kien khi player lay obj tu container counter
    {
        anim.SetTrigger(OPEN_CLOSE);
    }
}
