
using System.Collections.Generic;
using UnityEngine;

public class PlayerResources : MonoBehaviour
{
    private PlayerComponents playerComponents;
    public int soul;

    public List<Ults> unlockedUlts = new List<Ults>();

    public List<SpecialAttack> unlockedSpecialAttacks = new List<SpecialAttack>();

    public Ults currentUlti;
    public SpecialAttack currentSpecialAttack;

    public HealthUIManager healthUIManager;
    public PlayerHealth playerHealth;
    public PlayerAttack playerAttack;

    public float ultiCooldown = 0;
    public float specialCooldown = 0;

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
        playerHealth = GetComponent<PlayerHealth>();
        playerComponents = GetComponent<PlayerComponents>();
        healthUIManager.UpdateSoulsUI(soul);

        healthUIManager.currentUlti = currentUlti;
    }

    private void Update()
    {
        if(ultiCooldown > 0)
        {
            ultiCooldown -= Time.deltaTime;
        }
        else if(ultiCooldown < 0)
        {
            ultiCooldown = 0;
        }
    }

    public void AddSoul(int count)
    {
        soul += count;
        healthUIManager.UpdateSoulsUI(soul);
    }

    public void ConsumeSoul(int count)
    {
        soul -= count;
        healthUIManager.UpdateSoulsUI(soul);
    }

    public void UnlockUlti(Ults ulti)
    {
        unlockedUlts.Add(ulti);
    }

    public void UnlockSpecial(SpecialAttack special)
    {
        unlockedSpecialAttacks.Add(special);
    }

    public void UseUlti()
    {
        if(playerHealth.currentMana > currentUlti.manaCost && (ultiCooldown <=0))
        {
            currentUlti.Activate(this.gameObject, playerComponents);
            ultiCooldown = currentUlti.coolDown;
            playerHealth.ConsumeMana(currentUlti.manaCost);
        }
    }

    public void UseSpecial()
    {
        Debug.Log("Özel Saldýrý Kullanýldý.");
    }




}
