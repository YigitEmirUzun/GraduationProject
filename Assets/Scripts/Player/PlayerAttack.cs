using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Stats")]
    [SerializeField] private float baseDamage = 10f;
    [SerializeField] private float baseKnockback = 1f;
    [SerializeField] private float baseCritChance = 0.1f;
    [SerializeField] private float baseCritMultiplier = 2f;
    [SerializeField] private float baseAttackDelay = 0.4f;

    public float currentDamage;
    public float currentKnockback;
    public float currentCritChance;
    public float currentCritMultiplier;
    public float currentAttackDelay;

    public GameObject attackHitbox;
    public Transform spawnPos;

    public PlayerController playerController;
    public PlayerAnimations playerAnimations;
    public SwordFollow swordFollow;

    
    public bool canAttack;
    public bool exploit = false;
    public float exploitTime = 0.3f;
    public bool isCritical;
    public bool attacking;

    private Coroutine stopMoveCo;
    private Coroutine attackSpeedCo;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerAnimations = GetComponent<PlayerAnimations>();
        swordFollow = FindAnyObjectByType<SwordFollow>();
        
        currentDamage = baseDamage;
        currentKnockback = baseKnockback;
        currentCritChance = baseCritChance;
        currentCritMultiplier = baseCritMultiplier;
        currentAttackDelay = baseAttackDelay;
    }

    public float CalculatedDamage()
    {
        isCritical = Random.value < currentCritChance;

        float damage = currentDamage;

        if (isCritical)
            damage *= currentCritMultiplier;

        return damage;
    }

    public void Attack()
    {
        if (canAttack && !attacking)
        {
            if (stopMoveCo != null) StopCoroutine(stopMoveCo);
            if (attackSpeedCo != null) StopCoroutine(attackSpeedCo);

            playerController.canMove = false;
            canAttack = false;
            attacking = true;
            playerAnimations.currentState = PlayerAnimations.PlayerState.Attack;
            swordFollow.Attack();
            stopMoveCo = StartCoroutine(StopMovementRoutine());
            attackSpeedCo = StartCoroutine(AttackSpeedRoutine());
            float damageGiven = CalculatedDamage();
            GameObject hitbox = Instantiate(attackHitbox, spawnPos.position, Quaternion.Euler(0f, 45f, 0f));
            hitbox.GetComponent<AttackHitbox>().Initialize(damageGiven, currentKnockback,isCritical);
            isCritical = false;
        }
    }

    

    public void Exploit()
    {
        if (!exploit)
        {
            if (stopMoveCo != null) StopCoroutine(stopMoveCo);
            if (attackSpeedCo != null) StopCoroutine(attackSpeedCo);

            StartCoroutine(ExploitRoutine());
        }
    }

    public IEnumerator AttackSpeedRoutine()
    {
        yield return new WaitForSeconds(currentAttackDelay);
        attacking = false;
        canAttack = true;
    }

    public IEnumerator StopMovementRoutine()
    {
        playerController.rb.linearVelocity = Vector3.zero;
        playerController.rb.AddForce(transform.right * playerController.sprite.transform.localScale.x * 26, ForceMode.Impulse);
        yield return new WaitForSeconds(0.1f);
        playerController.rb.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(currentAttackDelay - 0.1f);
        playerController.canMove = true;

    }

    IEnumerator ExploitRoutine()
    {
        playerController.canMove = false;
        playerController.rb.linearVelocity = Vector3.zero;
        exploit = true;
        playerAnimations.currentState = PlayerAnimations.PlayerState.Exploit;
        canAttack = false;
        yield return new WaitForSecondsRealtime(exploitTime);
        exploit = false;
        playerAnimations.currentState = PlayerAnimations.PlayerState.Idle;
        playerController.canMove = true;
        yield return new WaitForSecondsRealtime(currentAttackDelay - exploitTime);
        canAttack = true;
    }




}
