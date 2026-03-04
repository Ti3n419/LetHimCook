using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

public class GamePlayingClockUI : MonoBehaviour
{
    [SerializeField] private Image timerImage;
    [SerializeField, Tooltip("When fillAmount is greater than or equal to this value the timer will flash and turn red.")]
    private float flashThreshold = 0.9f;// gia tri fill amount de bat dau nhay va doi mau timer
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField, Tooltip("Flashes per second.")]
    private float flashFrequency = 2f;// so lan nhay tren giay khi fill amount dat den flashThreshold
    [SerializeField, Tooltip("Minimum alpha while flashing.")]
    private float minAlpha = 0.2f;// do trong toi thieu khi nhay

    private Color originalColor;
    private Coroutine flashCoroutine;// bien de luu tru coroutine nhay timer de co the dung khi can

    private void Start()
    {
        if (timerImage != null) originalColor = timerImage.color;
    }

    private void Update()
    {
        if (timerImage == null) return;

        // If showing tutorial, waiting to start or in countdown, show original color and ensure no flashing
        if (GameHandler.Instance.IsTutorialShow() || GameHandler.Instance.IsWaitingToStart() || GameHandler.Instance.IsCountdownToStartActive())
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
                flashCoroutine = null;
            }
            timerImage.color = originalColor;
            SetImageAlpha(1f);
            timerImage.fillAmount = GameHandler.Instance.GetGamePlayingTimer();
            return;
        }

        // If game over, stop flashing and show solid flashColor (red)
        if (GameHandler.Instance.IsGameOver())
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
                flashCoroutine = null;
            }
            timerImage.color = flashColor;
            SetImageAlpha(1f);
            timerImage.fillAmount = GameHandler.Instance.GetGamePlayingTimer();
            return;
        }

        // Otherwise (GamePlaying) use existing logic: update fill and flash when threshold reached
        float fill = GameHandler.Instance.GetGamePlayingTimer(); // cap nhat fill amount moi khung hinh voi gia tri duoc lay tu GameHandler
        timerImage.fillAmount = fill;

        if (fill >= flashThreshold)
        {
            if (flashCoroutine == null)
            {
                timerImage.color = flashColor;
                flashCoroutine = StartCoroutine(FlashTimer());
                
            }
        }
        else
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
                flashCoroutine = null;
                timerImage.color = originalColor;
                SetImageAlpha(1f);
            }
        }
    }

    private IEnumerator FlashTimer()
    {
        float halfPeriod = 0.5f / Mathf.Max(0.0001f, flashFrequency);// tinh thoi gian cho mot nua chu ky nhay de dam bao flashFrequency luon duoc tu 0.0001 tro len de tranh chia cho 0
        while (true)
        {
            // Play sound once at the start of each full flash cycle
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayCountdownSound(Vector3.zero);
            }
            float t = 0f;
            while (t < halfPeriod)
            {
                t += Time.deltaTime;
                float a = Mathf.Lerp(1f, minAlpha, t / halfPeriod);// lerp alpha tu 1 den minAlpha trong nửa chu kỳ
                SetImageAlpha(a);
                yield return null;
            }

            t = 0f;
            while (t < halfPeriod)
            {
                t += Time.deltaTime;
                float a = Mathf.Lerp(minAlpha, 1f, t / halfPeriod);// lerp alpha tu minAlpha den 1 trong nửa chu kỳ
                SetImageAlpha(a);
                yield return null;
            }            
        }
    }

    private void SetImageAlpha(float alpha)
    {
        Color c = timerImage.color;
        c.a = Mathf.Clamp01(alpha);
        timerImage.color = c;
    }
}
