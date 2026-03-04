using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCtrl : MonoBehaviour, IKitchenObjParent
{
    private static PlayerCtrl instance;
    public static PlayerCtrl Instance => instance;
    public event EventHandler OnPickedSomething;// su kien khi nguoi choi nhan vat the
    public event EventHandler<OnSelectedCounterChangedEventArgs> OnSelectedCounterChanged;// su kien khi doi vat the tuong tac duoc chon
    public class OnSelectedCounterChangedEventArgs : EventArgs // lop truyen tham so su kien
    {
        public BaseCounter selectedCounter;
    }
    [SerializeField] private Transform kitchenObjHoldPoint;
    [SerializeField] protected float moveSpeed = 5f;
    [SerializeField] private Animator animator;
    float playerRadius = 0.7f;
    float playerHeight = 2f;
    private bool isWalking = false;
    public bool IsWalking => isWalking;
    private KitchenObjs kitchenObjs;

    [SerializeField] private LayerMask counterLayerMask;

    private Vector3 lastInteractDir;// huong tuong tac cuoi cung

    private BaseCounter selectedCounter;// vat the tuong tac duoc chon hien tai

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
        animator = GetComponentInChildren<Animator>();
    }
    private void Start()
    {
        InputManager.Instance.OnInteractAction += InputManager_OnInteractAction;// dang ky su kien tuong tac
        InputManager.Instance.OnInteractAlternateAction += InputManager_OnInteractAlternateAction;// dang ky su kien tuong tac thay the
    }

    private void InputManager_OnInteractAlternateAction(object sender, EventArgs e)// xu ly su kien tuong tac thay the
    {
        if(!GameHandler.Instance.IsGamePlaying())// chi tuong tac khi game dang choi
        {
            return;
        }
        if (selectedCounter != null)
        {
            selectedCounter.InteractAlternate(this);// tuong tac thay the voi vat the duoc chon
        }
    }

    private void InputManager_OnInteractAction(object sender, EventArgs e)// xu ly su kien tuong tac
    {
        if (!GameHandler.Instance.IsGamePlaying())// chi tuong tac khi game dang choi
        {
            return;
        }
        if (selectedCounter != null)
        {
            selectedCounter.Interact(this);// tuong tac voi vat the duoc chon
        }
    }

    private void Update()
    {
        this.HandleMovement();
        this.HandleInteraction();
    }
    public void HandleMovement()
    {
        Vector2 input = Vector2.zero;
        float moveDistance = moveSpeed * Time.deltaTime;
        if (InputManager.Instance != null)
        {
            input = InputManager.Instance.GetInputVector();//Cache Input Manager Singleton
        }
        else
        {
            Debug.LogWarning("InputManager Instance is null");
        }

        Vector3 moveDir = new Vector3(input.x, 0, input.y);// khoa huong di chuyen truc Y

        bool canMove = this.DetectCollision(moveDir, moveDistance);
        if (!canMove)
        {
            // khong di chuyen duoc theo huong hien tai, thu di chuyen truc x hoac z
            Vector3 moveDirX = new Vector3(moveDir.x, 0, 0).normalized;// thu chi di chuyen truc x
            canMove = this.DetectCollision(moveDirX, moveDistance) && moveDir.x != 0;// kiem tra co di chuyen duoc theo truc x khong va huong x khac 0 de xoay player theo huong di chuyen
            if (canMove)
            {
                moveDir = moveDirX; //chi co the di chuyen truc x
            }
            else
            {
                // khong di chuyen duoc theo truc x, thu di chuyen truc z
                Vector3 moveDirZ = new Vector3(0, 0, moveDir.z).normalized;// thu chi di chuyen truc z
                canMove = this.DetectCollision(moveDirZ, moveDistance) && moveDir.z != 0;// kiem tra co di chuyen duoc theo truc z khong va huong z khac 0 de xoay player theo huong di chuyen
                if (canMove)
                {
                    moveDir = moveDirZ; //chi co the di chuyen truc z
                }
                else
                {
                    // khong di chuyen duoc 
                }
            }
        }
        if (canMove && moveDir.sqrMagnitude > 0.0001f)// chi di chuyen neu co huong di chuyen va khong bi cham vao vat the
        {
            transform.position += moveDir * moveDistance;
        }

        // Rotate Player Towards Movement Direction
        if (moveDir.sqrMagnitude > 0.0001f) // chi quay neu co di chuyen
        {
            Vector3 dir = moveDir.normalized;
            float rotateSpeed = 10f;
            Quaternion target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotateSpeed * Time.deltaTime);
        }


        isWalking = moveDir != Vector3.zero;// kiem tra di chuyen 
        animator.SetBool("IsWalking", isWalking);// truyen gia tri isWalking vao animator
    }
    private bool DetectCollision(Vector3 direction, float distance)
    {
        return !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight,
                                   playerRadius, direction, distance);
    }
    private void HandleInteraction()// tuong tac voi vat the
    {
        Vector2 input = Vector2.zero;
        if (InputManager.Instance != null)
        {
            input = InputManager.Instance.GetInputVector();//Cache Input Manager Singleton
        }
        else
        {
            Debug.LogWarning("InputManager Instance is null");
        }

        Vector3 interactDir = new Vector3(input.x, 0, input.y);// khoa huong di chuyen truc Y
        if (interactDir != Vector3.zero)
        {
            lastInteractDir = interactDir.normalized;// cap nhat huong tuong tac cuoi cung
        }

        // Raycast in the last interaction direction
        float interactDistance = 2f;
        if (Physics.Raycast(transform.position, lastInteractDir, out RaycastHit hit, interactDistance, counterLayerMask))
        {
            if (hit.transform.TryGetComponent<BaseCounter>(out BaseCounter baseCounter))
            {
                if (baseCounter != selectedCounter)
                {
                    selectedCounter = baseCounter;// cap nhat vat the tuong tac duoc chon
                    SetSelectedCounter(selectedCounter);
                }
            }
            else
            {
                SetSelectedCounter(null);
            }
        }
        else
        {
            SetSelectedCounter(null);
        }
    }
    private void SetSelectedCounter(BaseCounter selectedCounter)
    {
        this.selectedCounter = selectedCounter;
        OnSelectedCounterChanged?.Invoke(this, new OnSelectedCounterChangedEventArgs
        {
            selectedCounter = selectedCounter
        });// goi su kien khi doi vat the tuong tac duoc chon
    }

    public Transform GetKitchenObjFollowTransform()
    {
        return kitchenObjHoldPoint;
    }

    public void SetKitchenObjs(KitchenObjs kitchenObjs)
    {
        this.kitchenObjs = kitchenObjs;
        if(kitchenObjs != null)
        {
            OnPickedSomething?.Invoke(this, EventArgs.Empty);// goi su kien khi nguoi choi nhan vat the
        }
    }

    public KitchenObjs GetKitchenObjs()
    {
        return kitchenObjs;
    }

    public void ClearKitchenObjs()
    {
        kitchenObjs = null;
    }

    public bool HasKitchenObjs()
    {
        return kitchenObjs != null;
    }
}
