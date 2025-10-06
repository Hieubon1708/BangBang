using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class NewBehaviourScript : MonoBehaviour
{
    Animator animator;

    Vector2 input;

    public FixedJoystick joystick;

    float currentVelocityX;
    float currentVelocityY;

    float xSmoothVelocity;
    float ySmoothVelocity;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        animator.SetBool("Run", joystick.isOutOfJoystick);

        currentVelocityX = Mathf.SmoothDamp(currentVelocityX, joystick.Horizontal, ref xSmoothVelocity, 0.1f);
        currentVelocityY = Mathf.SmoothDamp(currentVelocityY, joystick.Vertical, ref ySmoothVelocity, 0.1f);

        animator.SetFloat("X", currentVelocityX);
        animator.SetFloat("Y", currentVelocityY);
    }
}
