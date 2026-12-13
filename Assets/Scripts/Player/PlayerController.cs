using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    
    InputSystem_Actions inputAction;

    public static PlayerController instance { get; private set; }

    private PlayerAttack playerAttack;
    private PlayerResources playerResources;
    private PlayerAnimations playerAnimations;
    public GameObject sprite;

    public bool canMove = true;
    private bool canDash = true;
    private bool dashing = false;

    public float speed;
    public float currentSpeed;
    public Rigidbody rb;

    public Vector2 moveInput;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        currentSpeed = speed;
        
        inputAction = new InputSystem_Actions();

        rb = GetComponent<Rigidbody>();
        playerAttack = GetComponent<PlayerAttack>();
        playerResources = GetComponent<PlayerResources>();
        playerAnimations = GetComponent<PlayerAnimations>();
    }

    void Update()
    {
        moveInput = inputAction.Player.Move.ReadValue<Vector2>();
        if (canMove && playerAnimations.currentDir == PlayerAnimations.DirectionState.Horizontal)
        {
            XDirection();
        }

        if (Mathf.Abs(moveInput.x) > 0.3f || Mathf.Abs(moveInput.y) > 0.3f)
        {
            if (moveInput.y > Mathf.Abs(moveInput.x) + 0.2f) 
            {
                playerAnimations.currentDir = PlayerAnimations.DirectionState.Up;
            }
            else { playerAnimations.currentDir = PlayerAnimations.DirectionState.Horizontal; }
        }

        AnimationConditions();
    }

    private void FixedUpdate()
    {
        // Hareket Sistemi [z eksenindeki hýza + 3 ekliyorum kamera acisindan dolayi.](Kameranýn acisi yüzünden karakterin x ekseni hizi daha fazla gibi gözüküyor)
        
        Vector3 direction = transform.right * moveInput.x * currentSpeed + transform.forward * moveInput.y * (currentSpeed + 3);
        if (canMove)
        {
            if (Mathf.Abs(moveInput.x) > 0.3f || Mathf.Abs(moveInput.y) > 0.3f)
            {
                rb.linearVelocity = new Vector3(direction.x, rb.linearVelocity.y, direction.z);
            }
            else
            {
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            }

        }
        

        
    }

    private void OnEnable()
    { 
        if (instance != null && instance == this)
        {
            inputAction.Enable();

            inputAction.Player.Attack.performed += OnAttack;
            inputAction.Player.Exploit.performed += OnExploit;
            inputAction.Player.Ulti.performed += OnUlti;
            inputAction.Player.Special.performed += OnSpecial;
            inputAction.Player.Dash.performed += OnDash;
        }
    }

    private void OnDisable()
    {

        if (instance != null && instance == this)
        {
            inputAction.Player.Attack.performed -= OnAttack;
            inputAction.Player.Exploit.performed -= OnExploit;
            inputAction.Player.Ulti.performed -= OnUlti;
            inputAction.Player.Special.performed -= OnSpecial;
            inputAction.Player.Dash.performed -= OnDash;

            inputAction.Disable();
        }
    }

    private void XDirection()
    {
        if(moveInput.x > 0.3)
        {
            sprite.transform.localScale = new Vector3(1, 1, 1);
        }
        else if(moveInput.x < -0.3) { sprite.transform.localScale = new Vector3(-1, 1, 1); }
    }

    public void AnimationConditions()
    {
        if ((Mathf.Abs(moveInput.x) > 0.3|| Mathf.Abs(moveInput.y) > 0.3) && !playerAttack.attacking && !playerAttack.exploit && !dashing)
        {
            playerAnimations.currentState = PlayerAnimations.PlayerState.Run;
        }
        else if (moveInput.x == 0 && moveInput.y == 0 && !playerAttack.attacking && !playerAttack.exploit && !dashing)
        {
            playerAnimations.currentState = PlayerAnimations.PlayerState.Idle;
        }
    }

    // Button Functions
    private void OnAttack(InputAction.CallbackContext context)
    {
        playerAttack.Attack();
    }

    private void OnExploit(InputAction.CallbackContext context)
    {
        playerAttack.Exploit();
    }

    private void OnUlti(InputAction.CallbackContext context)
    {
        playerResources.UseUlti();
    }

    private void OnSpecial(InputAction.CallbackContext context)
    {
        playerResources.UseSpecial();
    }

    private void OnDash(InputAction.CallbackContext context)
    {
        if (canDash && canMove)
        {
            StartCoroutine(DashRoutine());
        }
    }

    IEnumerator DashRoutine()
    {
        dashing = true;
        playerAnimations.currentState = PlayerAnimations.PlayerState.Dash;
        canDash = false;
        Vector3 dir = transform.right * moveInput.x + transform.forward * moveInput.y;
        rb.linearVelocity = Vector3.zero;
        canMove = false;
        playerAttack.canAttack = false;

        if(dir.sqrMagnitude < 0.01f)
        {
            if(sprite.transform.localScale.x < 0)
            {
                dir = -transform.right;
            }
            else
            {
                dir = transform.right;
            }
        }
        rb.AddForce(dir.normalized * 300,ForceMode.Impulse);
        yield return new WaitForSeconds(0.2f);
        rb.linearVelocity = Vector3.zero;
        dashing = false;
        canMove = true;
        playerAttack.canAttack = true;
        playerAnimations.currentState = PlayerAnimations.PlayerState.Idle;
        yield return new WaitForSeconds(0.3f);
        canDash = true;

    }
}
