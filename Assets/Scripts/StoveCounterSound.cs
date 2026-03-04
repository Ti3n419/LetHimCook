using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveCounterSound : MonoBehaviour
{
    [SerializeField] private StoveCounter stoveCounter;
    private AudioSource audioSource;
    private float warningSoundTimer;
    private bool playWarningSound;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    private void Start()
    {
        stoveCounter.OnStateChanged += StoveCounter_OnStateChanged;// dang ky su kien khi trang thai bep thay doi
        stoveCounter.OnProgressChanged += StoveCounter_OnProgressChanged;// dang ky su kien khi trang thai stove thay doi de hien thi UI stove burning, ham nay se duoc goi khi trang thai stove thay doi tu Normal sang Burning
    }

    private void StoveCounter_OnProgressChanged(object sender, IHasProgress.OnProgressChangeEventArgs e)
    {
        float burnShowProgressAmount = 0.5f;
        playWarningSound = stoveCounter.IsFried() && e.progressNormalized > burnShowProgressAmount;// chi chay am thanh warning khi burn show progress lon hon gia tri burn show progress de hien thi UI stove burning
    }

    private void StoveCounter_OnStateChanged(object sender, StoveCounter.OnStateChangedEventArgs e)
    {
        bool playSound = e.state == StoveCounter.State.Frying || e.state == StoveCounter.State.Fried;// chi chay am thanh khi trang thai bep la frying hoac fried
        if(playSound)
        {
            audioSource.Play();// chay am thanh
        }
        else
        {
            audioSource.Pause();// dung am thanh
        }
    }
    private void Update()
    {
        if(playWarningSound)
        {
            warningSoundTimer -= Time.deltaTime;
            if(warningSoundTimer <= 0f)
            {
                float warningSoundTimerMax = 0.2f;// thoi gian toi da de chay am thanh warning khi burn show progress lon hon gia tri burn show progress de hien thi UI stove burning, am thanh warning se duoc chay moi 0.2 giay khi burn show progress lon hon gia tri burn show progress de hien thi UI stove burning
                warningSoundTimer = warningSoundTimerMax;// reset timer am thanh warning
                SoundManager.Instance.PlayWarningSound(stoveCounter.transform.position);
            }
        }
        
    }
}

