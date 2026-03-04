using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI keyMoveUpText;
    [SerializeField] private TextMeshProUGUI keyMoveDownText;
    [SerializeField] private TextMeshProUGUI keyMoveLeftText;
    [SerializeField] private TextMeshProUGUI keyMoveRightText;
    [SerializeField] private TextMeshProUGUI keyInteractText;
    [SerializeField] private TextMeshProUGUI keyInteractAltText;
    [SerializeField] private TextMeshProUGUI keyPauseText;
    private void Start()
    {
        InputManager.Instance.OnBindingRebind += InputManager_OnBindingRebind;// dang ky su kien khi co thay doi phim dang ky de cap nhat lai UI settings va UI tutorial, su kien nay se duoc goi khi nguoi choi thay doi phim dang ky de cap nhat lai UI settings va UI tutorial
        GameHandler.Instance.OnStateChanged += GameHandler_OnStateChanged;// dang ky su kien khi trang thai game thay doi de an UI tutorial, ham nay se duoc goi khi trang thai game thay doi tu TutorialShow sang WaitingToStart
        UpdateVisual();// cap nhat UI tutorial moi khung hinh voi gia tri phim dang ky tu InputManager
        Show();// hien thi UI tutorial
    }

    private void GameHandler_OnStateChanged(object sender, EventArgs e)
    {
        if(GameHandler.Instance.IsWaitingToStart())// neu trang thai game la WaitingToStart thi an UI tutorial
        {
            Hide();
        }
    }

    private void InputManager_OnBindingRebind(object sender, EventArgs e)
    {
        UpdateVisual();// cap nhat UI tutorial moi khung hinh voi gia tri phim dang ky tu InputManager, ham nay se duoc goi khi nguoi choi thay doi phim dang ky de cap nhat lai UI settings va UI tutorial
    }

    private void UpdateVisual()// ham nay se cap nhat UI tutorial moi khung hinh voi gia tri phim dang ky tu InputManager, ham nay se duoc goi khi bat dau game de hien thi UI tutorial voi phim dang ky mac dinh va sau khi nguoi choi thay doi phim dang ky de cap nhat lai UI tutorial
    {
        keyMoveUpText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Move_Up);
        keyMoveDownText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Move_Down);
        keyMoveLeftText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Move_Left);
        keyMoveRightText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Move_Right);
        keyInteractText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Interact);
        keyInteractAltText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Interact_Alternate);
        keyPauseText.text = InputManager.Instance.GetBindingText(InputManager.Binding.Pause);
    }
    private void Show()
    {
        gameObject.SetActive(true);// hien thi UI tutorial
    }
    private void Hide()
    {
        gameObject.SetActive(false);// an UI tutorial
    }
}
