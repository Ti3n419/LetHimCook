using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class SettingUI : MonoBehaviour
{
    public static SettingUI Instance { get; private set; }
    
    [SerializeField] private TextMeshProUGUI soundEffectText;
    [SerializeField] private TextMeshProUGUI musicBgText;
    [Header("TEXT")]
    [SerializeField] private TextMeshProUGUI moveUpText;
    [SerializeField] private TextMeshProUGUI moveDownText;
    [SerializeField] private TextMeshProUGUI moveLeftText;
    [SerializeField] private TextMeshProUGUI moveRightText;
    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private TextMeshProUGUI interactAltText;
    [SerializeField] private TextMeshProUGUI pauseText;
    [Header("Button")]
    [SerializeField] private Button moveUpButton;
    [SerializeField] private Button moveDownButton;
    [SerializeField] private Button moveLeftButton;
    [SerializeField] private Button moveRightButton;
    [SerializeField] private Button interactButton;
    [SerializeField] private Button interactAltButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Transform pressToRebindKeyTransform;
    private void Awake()
    {
        Instance = this;
        moveUpButton.onClick.AddListener(() => {RebindBinding(InputManager.Binding.Move_Up);});// dang ky su kien click cho nut moveUpButton, khi nguoi choi click vao nut nay thi se goi ham RebindBinding de thay doi phim dang ky cho Move_Up va truyen vao UpdateVisual de cap nhat lai UI settings sau khi da thay doi xong
        moveDownButton.onClick.AddListener(() => {RebindBinding(InputManager.Binding.Move_Down);});
        moveLeftButton.onClick.AddListener(() => {RebindBinding(InputManager.Binding.Move_Left);});
        moveRightButton.onClick.AddListener(() => {RebindBinding(InputManager.Binding.Move_Right);});
        interactButton.onClick.AddListener(() => {RebindBinding(InputManager.Binding.Interact);});
        interactAltButton.onClick.AddListener(() => {RebindBinding(InputManager.Binding.Interact_Alternate);});
        pauseButton.onClick.AddListener(() => {RebindBinding(InputManager.Binding.Pause);});
    }
    public void OnClickSoundEffectButton()
    {
        SoundManager.Instance?.ChangeVolume();// goi ham ChangeVolume de thay doi am luong am thanh, ham nay se duoc goi khi nguoi choi click vao nut SoundEffectButton
        UpdateVisual();// cap nhat UI settings moi khung hinh voi gia tri do am duoc lay tu SoundManager va MusicBgManager
    }
    public void OnClickMusicBgButton()
    {
        MusicBgManager.Instance?.ChangeVolume();// goi ham ChangeVolume de thay doi am luong nhac, ham nay se duoc goi khi nguoi choi click vao nut MusicButton
        UpdateVisual();// cap nhat UI settings moi khung hinh voi gia tri do am duoc lay tu SoundManager va MusicBgManager
    }
    private void Start()
    {
        if (GameHandler.Instance != null)
        {
            GameHandler.Instance.OnGameUnpaused += GameHandler_OnGameUnpaused;// dang ky su kien tiep tuc game de an UI settings, ham nay se duoc goi khi trang thai game thay doi tu tam dung sang tiep tuc
        }
        UpdateVisual(); // cap nhat UI settings moi khung hinh voi gia tri do am duoc lay tu SoundManager va MusicBgManager
        this.Hide(); // an UI settings khi bat dau game
        this.HidePressToRebindKey(); // an UI "Press a key to rebind" khi bat dau game
    }
    private void GameHandler_OnGameUnpaused(object sender, EventArgs e)
    {
        this.Hide();// an UI settings khi tiep tuc game, ham nay se duoc goi khi trang thai game thay doi tu tam dung sang tiep
    }

    private void UpdateVisual()
    {
        if (soundEffectText != null && SoundManager.Instance != null)
        {
            soundEffectText.text = "Sound Effect: " + Mathf.RoundToInt(SoundManager.Instance.GetVolume() * 10f);
        }
        if (musicBgText != null && MusicBgManager.Instance != null)
        {
            musicBgText.text = "MusicBg: " + Mathf.RoundToInt(MusicBgManager.Instance.GetVolume() * 10f);
        }
        moveUpText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Move_Up);
        moveDownText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Move_Down);
        moveLeftText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Move_Left);
        moveRightText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Move_Right);
        interactText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Interact);
        interactAltText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Interact_Alternate);
        pauseText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Pause);    
    }
    public void Hide()
    {
        gameObject.SetActive(false);// an UI khi bat dau game
    }
    public void Show()
    {
        gameObject.SetActive(true);// hien thi UI
    }
    public void OnClickClose()
    {
        this.Hide();
    }
    public void ShowPressToRebindKey()
    {
        pressToRebindKeyTransform.gameObject.SetActive(true);// hien thi UI "Press a key to rebind" khi nguoi choi click vao nut thay doi phim
    }
    public void HidePressToRebindKey()
    {
        pressToRebindKeyTransform.gameObject.SetActive(false);// an UI "Press a key to rebind" khi da thay doi xong phim
    }
    private void RebindBinding(InputManager.Binding binding)// ham RebindBinding se duoc su dung de thay doi phim dang ky, ham nay se goi khi nguoi choi click vao nut thay doi phim tren UI settings, ham nay se truyen vao biding de biet duoc biding nao can thay doi va onActionRebound de goi lai ham nay sau khi da thay doi xong de cap nhat lai UI settings
    {
        ShowPressToRebindKey();// hien thi UI "Press a key to rebind" khi nguoi choi click vao nut thay doi phim
        InputManager.Instance.RebindBinding(binding,() =>{
            HidePressToRebindKey();
            UpdateVisual();
        });// goi ham RebindBinding de thay doi phim dang ky cho binding duoc truyen vao, va truyen vao UpdateVisual de cap nhat lai UI settings sau khi da thay doi xong
    }
}
