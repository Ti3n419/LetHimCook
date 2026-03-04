using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameHandler : MonoBehaviour
{
    public static GameHandler Instance { get; private set; }
    public event System.EventHandler OnStateChanged;
    public event System.EventHandler OnGamePaused;
    public event System.EventHandler OnGameUnpaused;

    private enum State
    {
        TutorialShow, WaitingToStart, CountdownToStart, GamePlaying, GameOver
    }
    private State state;
    private float waitingToStartTimer = 1f;
    private float countdownToStartTimer = 3f;
    private float gamePlayingTimer;
    public float GamePlayingTimerMax = 60f;
    private void Start()
    {
        InputManager.Instance.OnPauseAction += InputManager_OnPauseAction;// dang ky su kien tam dung game
        InputManager.Instance.OnInteractAction += InputManager_OnInteractAction;// dang ky su kien tuong tac de tat tutorial
    }

    private void InputManager_OnPauseAction(object sender, EventArgs e)// xu ly su kien tam dung game
    {
        TogglePauseGame();
    }

    private void Awake()
    {
        Instance = this;
        state = State.TutorialShow;
    }
    private void Update()
    {
        switch(state)
        {
            case State.TutorialShow:
                // Waiting for player to press interact to hide tutorial; transition handled in InputManager_OnInteractAction
                break;
            case State.WaitingToStart:
                waitingToStartTimer -= Time.deltaTime;
                if(waitingToStartTimer <0)
                {
                    state = State.CountdownToStart;
                    OnStateChanged?.Invoke(this, System.EventArgs.Empty);
                }
                break;
            case State.CountdownToStart:
                countdownToStartTimer -= Time.deltaTime;
                if(countdownToStartTimer <0)
                {
                    state = State.GamePlaying;
                    gamePlayingTimer = GamePlayingTimerMax;
                    OnStateChanged?.Invoke(this, System.EventArgs.Empty);
                }
                break;
            case State.GamePlaying:
                gamePlayingTimer -= Time.deltaTime;
                if(gamePlayingTimer <0)
                {
                    state = State.GameOver;
                    OnStateChanged?.Invoke(this, System.EventArgs.Empty);
                }   
                break;
            case State.GameOver:

                break;  
        }
        
    }
    private void OnDestroy()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnPauseAction -= InputManager_OnPauseAction;
            InputManager.Instance.OnInteractAction -= InputManager_OnInteractAction;
        }
    }

    private void InputManager_OnInteractAction(object sender, EventArgs e)
    {
        if (state == State.TutorialShow)
        {
            state = State.WaitingToStart;
            OnStateChanged?.Invoke(this, System.EventArgs.Empty);
        }
    }
    public bool IsWaitingToStart()
    {
        return state == State.WaitingToStart;
    }
    public bool IsTutorialShow()
    {
        return state == State.TutorialShow;
    }
    public bool IsGamePlaying()
    {
        return state == State.GamePlaying;
    }
    public bool IsCountdownToStartActive()
    {
        return state == State.CountdownToStart;
    }
    public float GetCountdownToStartTimer()
    {
        return countdownToStartTimer;
    }
    public bool IsGameOver()
    {
        return state == State.GameOver;
    }
    public float GetGamePlayingTimer()
    {
        return 1 - gamePlayingTimer / GamePlayingTimerMax;// tra ve gia tri tu 0 den 1 de cap nhat fill amount cua timer trong GamePlayingClockUI
    }
    public void TogglePauseGame()
    {
        Time.timeScale = Time.timeScale == 0 ? 1 : 0;// neu timeScale la 0 thi set lai 1 de tiep tuc game, neu timeScale la 1 thi set lai 0 de tam dung game
        if(Time.timeScale == 0)
        {
            OnGamePaused?.Invoke(this, System.EventArgs.Empty);// goi su kien tam dung game neu timeScale la 0
        }
        else
        {
            OnGameUnpaused?.Invoke(this, System.EventArgs.Empty);// goi su kien tiep tuc game neu timeScale la 1
        }
    }
}
