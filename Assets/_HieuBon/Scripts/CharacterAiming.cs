using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAiming : MonoBehaviour
{
    Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void FixedUpdate()
    {
        float cameraEulerY = mainCamera.transform.eulerAngles.y;

        transform.rotation = Quaternion.Euler(transform.eulerAngles.x, cameraEulerY, transform.eulerAngles.z);
    }
}
