using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private enum Mode
    {
        LookAt,
        LookAtInversted,
        CameraForward,
        CameraForwardInversted
    }
    [SerializeField] private Mode mode;
    private void LateUpdate()
    {
        switch (mode)
        {
            case Mode.LookAt:
                transform.LookAt(Camera.main.transform);
                break;
            case Mode.LookAtInversted:
                Vector3 dirFromCamera = transform.position - Camera.main.transform.position;// huong tu camera den doi tuong
                transform.LookAt(transform.position + dirFromCamera);// quay doi tuong de mat doi tuong huong ve camera
                break;
            case Mode.CameraForward:
                transform.forward = Camera.main.transform.forward;// dat huong cua doi tuong giong huong camera
                break;
            case Mode.CameraForwardInversted:
                transform.forward = -Camera.main.transform.forward;// dat huong cua doi tuong nguoc huong camera
                break;
        }

    }
}
