using System;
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
        if (canMove)
        {
            XDirection();
        }
    }

    private void FixedUpdate()
    {
        // Hareket Sistemi [z eksenindeki hýza + 3 ekliyorum kamera acisindan dolayi.](Kameranýn acisi yüzünden karakterin x ekseni hizi daha fazla gibi gözüküyor)
        
        Vector3 direction = transform.right * moveInput.x * currentSpeed + transform.forward * moveInput.y * (currentSpeed + 3);
        if (canMove)
        {
            rb.linearVelocity = new Vector3(direction.x, rb.linearVelocity.y, direction.z);
            
        }    

        AnimationConditions();
    }

    private void OnEnable()
    {
        inputAction.Enable();

        inputAction.Player.Attack.performed += OnAttack;
        inputAction.Player.Exploit.performed += OnExploit;
        inputAction.Player.Ulti.performed += OnUlti;
        inputAction.Player.Special.performed += OnSpecial;
    }

    private void OnDisable()
    {
        inputAction.Player.Attack.performed -= OnAttack;
        inputAction.Player.Exploit.performed -= OnExploit;
        inputAction.Player.Ulti.performed -= OnUlti;
        inputAction.Player.Special.performed -= OnSpecial;

        inputAction.Disable();      
    }

    private void XDirection()
    {
        if(moveInput.x > 0.5)
        {
            sprite.transform.localScale = new Vector3(1, 1, 1);
        }
        else if(moveInput.x < -0.5) { sprite.transform.localScale = new Vector3(-1, 1, 1); }
    }

    public void AnimationConditions()
    {
        if ((moveInput.x != 0 || moveInput.y != 0) && !playerAttack.attacking)
        {
            playerAnimations.currentState = PlayerAnimations.PlayerState.Run;
        }
        else if (moveInput.x == 0 && moveInput.y == 0 && !playerAttack.attacking)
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
}
