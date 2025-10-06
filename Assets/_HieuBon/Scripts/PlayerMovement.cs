using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    float moveSpeed = 5f;
    float jumpHeight = 3f;
    float gravity = -9.81f;

    CharacterController controller;

    Vector3 velocity;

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
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        currentVelocityX = Mathf.SmoothDamp(currentVelocityX, joystick.Horizontal, ref xSmoothVelocity, 0.1f);
        currentVelocityY = Mathf.SmoothDamp(currentVelocityY, joystick.Vertical, ref ySmoothVelocity, 0.1f);

        animator.SetFloat("X", currentVelocityX);
        animator.SetFloat("Y", currentVelocityY);

        Vector3 move = transform.right * currentVelocityX + transform.forward * currentVelocityY;

        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -3f;

            animator.SetBool("Run", joystick.isOutOfJoystick);

            if (Input.GetButtonDown("Jump"))
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

                animator.SetTrigger(joystick.isOutOfJoystick ? "JumpRun" : "Jump");
            }
        }
       
        velocity.y += gravity * Time.deltaTime;

        controller.Move(move * (joystick.isOutOfJoystick ? moveSpeed * 1.5f : moveSpeed) * Time.deltaTime);
        controller.Move(velocity * Time.deltaTime);
    }
}