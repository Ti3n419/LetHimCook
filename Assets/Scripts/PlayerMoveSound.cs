using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveSound : MonoBehaviour
{
    [SerializeField] private PlayerCtrl playerCtrl;
    private float footStepTimer;// thoi gian dem nguoc de phat ra am thanh buoc chan
    private float footStepTimerMax = 0.5f;// thoi gian dem nguoc max de phat ra am thanh buoc chan
    private void Awake()
    {
        playerCtrl = GetComponent<PlayerCtrl>();
    }
    private void Update() {
        footStepTimer -= Time.deltaTime;// giam thoi gian dem nguoc theo thoi gian thuc
        if(footStepTimer <= 0f)// neu thoi gian dem nguoc <= 0 thi phat ra am thanh buoc chan
        {
            footStepTimer = footStepTimerMax;// reset thoi gian dem nguoc
            if(playerCtrl.IsWalking)// chi phat am thanh buoc chan khi player dang di chuyen
            {
                float volume = 2.5f;// am thanh buoc chan co the thay doi theo trang thai cua player (di chuyen nhanh hay cham)
            SoundManager.Instance?.PlayFootstepsSound(playerCtrl.transform.position, volume);// phat am thanh buoc chan tai vi tri cua player
            }
        }
    }
}
