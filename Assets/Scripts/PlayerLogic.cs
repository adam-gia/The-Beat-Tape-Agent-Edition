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

    [Header("UI")]
    public Slider slider;

    [Header("Player Stats")]
    //public static bool isDead = false;
    private int hp = 100;

    //Speed
    public float walkSpeed;
    //public float runSpeed;
    private float moveSpeed;

    public float rotationSpeed;

    //Jumping
    public float jumpForce;
    public float jumpCooldown;
    bool readyToJump;

    public LayerMask whatIsGround;
    bool grounded;

   // bool takeDamage;
    bool healing;

    private bool hasKey = false;
    [SerializeField] private Image keyImage;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        readyToJump = true;

        maincamera = Camera.main;

        hp = GameData.playerHP;

        slider.value = hp;

        checkKey();
    }

    void Update()
    {
        RaycastHit hit;
        Vector3 rayCastOrigin = transform.position;
        rayCastOrigin.y = rayCastOrigin.y + 0.2f;

        grounded = Physics.SphereCast(rayCastOrigin, 0.1f, -Vector3.up, out hit, 1, whatIsGround);
        
        MyInput();
        StateHandler();
        updateHP();
        checkFall();
        checkKey();
    }

    private void checkKey()
    {
        if(hasKey)
            keyImage.CrossFadeAlpha(1, 0.01f, false);
        else
            keyImage.CrossFadeAlpha(0, 0.01f, false);
    }

    private void checkFall()
    {
        if (transform.position.y < -10)
        {
            die();
        }
    }

    private void die()
    {
        GameData.isDead = true;
    }

    private void updateHP()
    {
        slider.value = hp;
        GameData.playerHP = hp;

        if(hp < 100 && hp >= 60 && !healing){
            Debug.Log("Healing");
            healing = true;
            StartCoroutine("Heal");
        }
        else if(hp >= 100 || hp < 60)
        {
            StopCoroutine("Heal");
            healing = false;
        }

        if (hp <= 0 && !GameData.isDead)
        {
            die();
        }
    }

    IEnumerator Heal()
    {
        int currHealth = hp;

        for (currHealth = hp; currHealth <= 100; currHealth += 1)
        {
            hp = currHealth;
            yield return new WaitForSeconds(0.5f);
        }
        healing = false;
    }
    Vector3 direction;
    Quaternion toRotation;
    private void MyInput()
    {
        float hor = Input.GetAxisRaw("Horizontal");
        float vert = Input.GetAxisRaw("Vertical");

        direction = new Vector3(hor, 0, vert).normalized;

        //transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);
        //rb.AddForce(direction * moveSpeed, ForceMode.Acceleration);

        if (direction != Vector3.zero)
        {
            //toRotation = Quaternion.LookRotation(direction, Vector3.up);
            //transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);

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

        if (Input.GetKeyDown(KeyCode.Space) && readyToJump && grounded)
        {
            state = MovementState.jump;
            readyToJump = false;
            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void FixedUpdate()
    {
        //if (state == MovementState.idle || state == MovementState.walking)
        
        rb.velocity = new Vector3(direction.x * moveSpeed, rb.velocity.y, direction.z* moveSpeed );
        
        if(direction != Vector3.zero)    
            toRotation = Quaternion.LookRotation(direction, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.fixedDeltaTime);

        //rb.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.fixedDeltaTime);

        

    }

    private void ResetJump()
    {
        readyToJump = true;
        animator.SetBool("isJumping", false);
    }

    private void Jump()
    {
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        FindObjectOfType<AudioManager>().Play("Jump");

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
            moveSpeed = walkSpeed;
        }
        if (state == MovementState.jump)
        {
            animator.SetBool("isMoving", false);
            animator.SetBool("isJumping", true);
            animator.SetBool("isGrounded", false);
            animator.SetBool("isFalling", false);
        }
        if (state == MovementState.air)
        {
            animator.SetBool("isJumping", false);
            animator.SetBool("isGrounded", false);
            animator.SetBool("isFalling", true);
        }
    }

    public void TakeDamage(int damage)
    {
        StopCoroutine("Heal");
        healing = false;
        hp -= damage;
    }

    public void setHP(int value)
    {
        hp = value;
    }

    public void setKey(bool value)
    {
        this.hasKey = value;
    }
    public bool getKey()
    {
        return hasKey;
    }

}
