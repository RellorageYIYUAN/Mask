using UnityEngine;

public class Move : MonoBehaviour
{
    public float moveSpeed;
    public float turnSpeed;
    private bool canMove = true;
    private CharacterController characterController;
    private Camera mainCamera;

    private Animator animator;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        mainCamera = Camera.main;
        animator = GetComponentInChildren<Animator>();
        MessageBus.Subscribe<MoveMessage>(SetMove);
    }

    void Update()
    {
            HandleMove();
    }
    private void HandleMove()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 cameraForward = mainCamera.transform.forward;
        Vector3 cameraRight = mainCamera.transform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection = cameraForward * vertical + cameraRight * horizontal;

        if (moveDirection.magnitude > 0.1f && canMove)
        {
            characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
            animator.SetFloat("Velocity", 1, 0.1f, Time.deltaTime);
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
        else
        {
            animator.SetFloat("Velocity", 0f, 0.1f, Time.deltaTime);
        }
    }

    private void SetMove(MoveMessage msg)
    {
        canMove = msg.canMove;
    }
}

public class MoveMessage
{
    public bool canMove;
}