using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private const string PLAYER_PREFS_BINDINGS = "InputBindings";// key de luu tru phim dang ky trong PlayerPrefs
    public event EventHandler OnInteractAction;// su kien hanh dong tuong tac
    public event EventHandler OnInteractAlternateAction;// su kien hanh dong tuong tac thay the
    public event EventHandler OnPauseAction;// su kien hanh dong tam dung
    private static  InputManager instance;
    public static InputManager Instance => instance;
    public event EventHandler OnBindingRebind;// su kien khi co thay doi phim dang ky, su kien nay se duoc goi khi nguoi choi thay doi phim dang ky de cap nhat lai UI settings va UI tutorial
    public enum Binding
    {
        Move_Up,
        Move_Down,
        Move_Left,
        Move_Right,
        Interact,
        Interact_Alternate,
        Pause
    }

    private PlayerInputSystem playerInputSystem;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
        }
        playerInputSystem = new PlayerInputSystem();
        if(PlayerPrefs.HasKey(PLAYER_PREFS_BINDINGS))
        {
            playerInputSystem.LoadBindingOverridesFromJson(PlayerPrefs.GetString(PLAYER_PREFS_BINDINGS));// neu PlayerPrefs co chua phim dang ky thi tai phim dang ky tu PlayerPrefs vao playerInputSystem
        }
        playerInputSystem.Player.Enable();
        playerInputSystem.Player.Interact.performed += Interact_performed;// dang ky su kien cho hanh dong tuong tac
        playerInputSystem.Player.InteractAlternate.performed += InteractAlternate_performed;// dang ky su kien cho hanh dong tuong tac thay the
        playerInputSystem.Player.Pause.performed += Pause_performed;// dang ky su kien cho hanh dong tam dung
    }
    private void OnDestroy()// ham OnDestroy se duoc goi khi doi tuong bi huy, o day ta se huy dang ky su kien va giai phong playerInputSystem
    {
        playerInputSystem.Player.Interact.performed -= Interact_performed;// huy dang ky su kien cho hanh dong tuong tac
        playerInputSystem.Player.InteractAlternate.performed -= InteractAlternate_performed;// huy dang ky su kien cho hanh dong tuong tac thay the
        playerInputSystem.Player.Pause.performed -= Pause_performed;// huy dang ky su kien cho hanh dong tam dung
        playerInputSystem.Dispose();// giai phong playerInputSystem
    }
    private void Pause_performed(InputAction.CallbackContext context)
    {
        OnPauseAction?.Invoke(this, EventArgs.Empty);// goi su kien neu co dang ky
    }

    private void InteractAlternate_performed(InputAction.CallbackContext context)
    {
        OnInteractAlternateAction?.Invoke(this, EventArgs.Empty);// goi su kien neu co dang ky
    }

    public void Interact_performed(InputAction.CallbackContext context)// xu ly su kien tuong tac
    {
        OnInteractAction?.Invoke(this, EventArgs.Empty);// goi su kien neu co dang ky
    }

    public Vector2 GetInputVector()
    {
        Vector2 inputVector = playerInputSystem.Player.Move.ReadValue<Vector2>();
        return inputVector.normalized;
    }
    public string GetBindingText(Binding biding)// ham GetBindingText se tra ve chuoi ky tu tuong ung voi biding duoc truyen vao, ham nay se duoc su dung de hien thi cac phim dang ky tren UI settings
    {
        switch (biding)
        {
            default:
            case Binding.Move_Up:
                return playerInputSystem.Player.Move.bindings[1].ToDisplayString();// tra ve chuoi ky tu tuong ung voi biding Move_Up, o day ta lay bindings[1] vi trong PlayerInputSystem, Move duoc dinh nghia voi 4 bindings, trong do bindings[0] la Move_Up, bindings[1] la Move_Down, bindings[2] la Move_Left, bindings[3] la Move_Right
            case Binding.Move_Down:
                return playerInputSystem.Player.Move.bindings[2].ToDisplayString();
            case Binding.Move_Left:
                return playerInputSystem.Player.Move.bindings[3].ToDisplayString();
            case Binding.Move_Right:
                return playerInputSystem.Player.Move.bindings[4].ToDisplayString();
            case Binding.Interact:
                return playerInputSystem.Player.Interact.bindings[0].ToDisplayString();
            case Binding.Interact_Alternate:
                return playerInputSystem.Player.InteractAlternate.bindings[0].ToDisplayString();
            case Binding.Pause:
                return playerInputSystem.Player.Pause.bindings[0].ToDisplayString();
        }
    }
    public void RebindBinding(Binding binding, Action onActionRebound)// ham RebindBinding se duoc su dung de thay doi phim dang ky, ham nay se duoc goi khi nguoi choi click vao nut thay doi phim tren UI settings, ham nay se truyen vao biding de biet duoc biding nao can thay doi va onActionRebound de goi lai ham nay sau khi da thay doi xong de cap nhat lai UI settings
    {
        playerInputSystem.Player.Disable();// tam thoi tat playerInputSystem de tranh viec nhan duoc input trong qua trinh thay doi phim
        InputAction inputAction;
        int bindingIndex;
        switch(binding)// xac dinh inputAction va bindingIndex tuong ung voi biding duoc truyen vao, de biet duoc phim nao can thay doi
        {
            default:// case mac dinh, neu biding duoc truyen vao khong nam trong cac truong hop duoi day thi se xu ly nhu Move_Up
            case Binding.Move_Up:// neu biding duoc truyen vao la Move_Up thi se xac dinh inputAction la playerInputSystem.Player.Move va bindingIndex la 1, vi trong PlayerInputSystem, Move duoc dinh nghia voi 4 bindings, trong do bindings[0] la Move_Up, bindings[1] la Move_Down, bindings[2] la Move_Left, bindings[3] la Move_Right
                inputAction = playerInputSystem.Player.Move;// xac dinh inputAction la playerInputSystem.Player.Move
                bindingIndex = 1;// xac dinh bindingIndex la 1, vi trong PlayerInputSystem, Move duoc dinh nghia voi 4 bindings, trong do bindings[0] la Move_Up, bindings[1] la Move_Down, bindings[2] la Move_Left, bindings[3] la Move_Right
                break;
            case Binding.Move_Down:
                inputAction = playerInputSystem.Player.Move;
                bindingIndex = 2;
                break;
            case Binding.Move_Left:
                inputAction = playerInputSystem.Player.Move;
                bindingIndex = 3;
                break;
            case Binding.Move_Right:
                inputAction = playerInputSystem.Player.Move;
                bindingIndex = 4;
                break;
            case Binding.Interact:// neu biding duoc truyen vao la Interact thi se xac dinh inputAction la playerInputSystem.Player.Interact va bindingIndex la 0, vi trong PlayerInputSystem, Interact duoc dinh nghia voi 1 binding, bindings[0] la Interact
                inputAction = playerInputSystem.Player.Interact;// xac dinh inputAction la playerInputSystem.Player.Interact
                bindingIndex = 0;// xac dinh bindingIndex la 0, vi trong PlayerInputSystem, Interact duoc dinh nghia voi 1 binding, bindings[0] la Interact
                break;
            case Binding.Interact_Alternate:
                inputAction = playerInputSystem.Player.InteractAlternate;
                bindingIndex = 0;
                break;
            case Binding.Pause:
                inputAction = playerInputSystem.Player.Pause;
                bindingIndex = 0;
                break;
        }
        inputAction.PerformInteractiveRebinding(bindingIndex).OnComplete(callback =>// thuc hien qua trinh thay doi phim, khi nguoi choi da bam phim moi thi se goi ham nay de ket thuc qua trinh thay doi phim
        {
            // Lấy đường dẫn binding mới vừa được gán
            string newPath = inputAction.bindings[bindingIndex].effectivePath;

            // Danh sách các action cần kiểm tra để clear binding trùng
            InputAction[] actionsToCheck = new InputAction[] {
                playerInputSystem.Player.Move,
                playerInputSystem.Player.Interact,
                playerInputSystem.Player.InteractAlternate,
                playerInputSystem.Player.Pause
            };

            // Nếu bất kỳ binding nào (thuộc action khác hoặc cùng action nhưng khác bindingIndex)
            // có cùng path mới thì xóa override (đưa về unbound)
            foreach (var act in actionsToCheck)// duyệt qua tất cả action cần kiểm tra
            {
                for (int i = 0; i < act.bindings.Count; i++)// duyệt qua tất cả bindings của action
                {
                    if (act == inputAction && i == bindingIndex) continue; // bỏ qua binding vừa gán
                    if (act.bindings[i].effectivePath == newPath)// nếu có binding nào có cùng path mới
                    {
                        act.ApplyBindingOverride(i, "");
                    }
                }
            }

            callback.Dispose();// giai phong callback sau khi da thay doi xong phim
            playerInputSystem.Player.Enable();// bat lai playerInputSystem sau khi da thay doi xong phim
            onActionRebound();// goi lai ham onActionRebound de cap nhat lai UI settings sau khi da thay doi xong phim
            PlayerPrefs.SetString(PLAYER_PREFS_BINDINGS, playerInputSystem.SaveBindingOverridesAsJson());// luu tru phim dang ky moi vao PlayerPrefs sau khi da thay doi xong phim
            PlayerPrefs.Save();// luu PlayerPrefs
            OnBindingRebind?.Invoke(this, EventArgs.Empty);// goi su kien khi co thay doi phim dang ky de cap nhat lai UI settings va UI tutorial
        }).Start();// bat dau qua trinh thay doi phim
        
    }
}
