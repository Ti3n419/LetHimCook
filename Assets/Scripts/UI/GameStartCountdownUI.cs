using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameStartCountdownUI : MonoBehaviour
{
    private const string COUNTDOWN_NUMBER = "NumberPopup";
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private Animator animator;
    private int previousCountdownNumber;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    void Start()
    {
        GameHandler.Instance.OnStateChanged += GameHandler_OnStateChanged;// dang ky su kien thay doi trang thai cua game
        this.Hide();
    }

    private void GameHandler_OnStateChanged(object sender, EventArgs e)
    {
        if(GameHandler.Instance.IsCountdownToStartActive())// neu trang thai dem nguoc bat dau thi hien thi text countdown
        {
            this.Show();
        }
        else
        {
            this.Hide();
        }
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Update()
    {
        int countdownNumber = Mathf.CeilToInt(GameHandler.Instance?.GetCountdownToStartTimer() ?? 0);// lay gia tri dem nguoc duoc lam tron len tu GameHandler, neu GameHandler la null thi se tra ve 0
        countdownText.text = countdownNumber.ToString();// cap nhat text countdown moi khung hinh voi gia tri dem nguoc duoc lay tu GameHandler
        if(previousCountdownNumber != countdownNumber)// neu gia tri dem nguoc thay doi thi cho chay animation countdown
        {
            previousCountdownNumber = countdownNumber;
            animator.SetTrigger(COUNTDOWN_NUMBER);
            SoundManager.Instance.PlayCountdownSound(Vector3.zero);// cho phat am thanh dem nguoc khi gia tri dem nguoc thay doi
        }
    }
}