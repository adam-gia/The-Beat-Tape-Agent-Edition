using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PlayerLogic : MonoBehaviour
{
    private Camera maincamera;
    private Animator animator;
    public Rigidbody rb;

    private MovementState state;

    private enum MovementState
    {
        idle,
        walking,
        running,
        crouching,
        air,
        jump
    }


    public LayerMask whatIsGround;
    bool grounded;



    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        maincamera = Camera.main;
    }

    void Update()
    {
        RaycastHit hit;
        Vector3 rayCastOrigin = transform.position;
        rayCastOrigin.y = rayCastOrigin.y + 0.2f;

        grounded = Physics.SphereCast(rayCastOrigin, 0.1f, -Vector3.up, out hit, 1, whatIsGround);
        
        MyInput();
        StateHandler();
        
    }


    private void MyInput()
    {
        float horizontalSpeed = new Vector3(rb.velocity.x, 0f, rb.velocity.z).magnitude;

        if (horizontalSpeed > 1f)
        {
            
            if (grounded)
            {
                FindObjectOfType<AudioManager>().startWalking();
                state = MovementState.walking;
            }
            else
            {
                FindObjectOfType<AudioManager>().stopWalking();
                if (rb.velocity.y < 0)
                    state = MovementState.air;
                else
                    state = MovementState.jump;
            }
        }
        else
        {
            FindObjectOfType<AudioManager>().stopWalking();
            state = MovementState.idle;
        }

        
    }

    public void StateHandler()
    {
        if (state == MovementState.idle)
        {
            if (grounded)
            {
                animator.SetBool("isGrounded", true);
                animator.SetBool("isJumping", false);
                animator.SetBool("isFalling", false);
            }

            animator.SetBool("isMoving", false);

        }
        if (state == MovementState.walking)
        {
            animator.SetBool("isJumping", false);
            animator.SetBool("isMoving", true);
            animator.SetBool("isGrounded", true);
            animator.SetBool("isFalling", false);
          
        }
        
        if (state == MovementState.air)
        {
            animator.SetBool("isJumping", false);
            animator.SetBool("isGrounded", false);
            animator.SetBool("isFalling", true);
        }
    }

   

}
