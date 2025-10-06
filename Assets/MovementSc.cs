using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.StandaloneInputModule;


public class MovementSc : MonoBehaviour
{
    private Animator _animator;
    private CharacterController _controller;

    [SerializeField]
    [Range(1, 10)]
    private float _speedPlayer;

    [SerializeField]
    [Range(1, 10)]
    private float _jumpForce;

    private bool isMoving;

    private bool isGrounded = false;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
    }


    // Update is called once per frame
    void Update()
    {
        Vector3 inputMov = getInput();
        isGrounded = GetComponent<GroundedSc>().isGrounded;
        if (inputMov.magnitude > 0) isMoving = true;
        else isMoving = false;

        changeToWorldRot(ref inputMov);

        move(inputMov, AttackSc.canAttack);
        rotate(inputMov, isMoving);
        jump(inputMov , isGrounded && Input.GetKey(KeyCode.Space));

        _animator.SetBool("isMoving", isMoving);
        _animator.SetFloat("Movement", inputMov.magnitude, 0.1f, Time.deltaTime);
    }

    Vector3 getInput()
    {
        return new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")).normalized;
    }

    void changeToWorldRot(ref Vector3 inputMovement)
    {
        inputMovement = Quaternion.AngleAxis(Camera.main.transform.eulerAngles.y, Vector3.up) * inputMovement;
    }

    void move(Vector3 inputMovement, bool canMove)
    {
        if (!canMove) return;
        _controller.Move(inputMovement * _speedPlayer * Time.deltaTime);
    }

    void jump(Vector3 direction , bool jump)
    {
        if (!jump) return;
        float velocity = Mathf.Sqrt(-2 * Physics.gravity.y * _jumpForce);
        _controller.Move(velocity * direction);
    }

    void rotate(Vector3 inputMovement, bool canRotate)
    {
        if (!canRotate) return;
        float dirAngle = Mathf.Atan2(inputMovement.x, inputMovement.z) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, dirAngle, 0f);
    }
}
