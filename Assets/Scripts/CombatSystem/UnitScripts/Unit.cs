using System;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class Unit : MonoBehaviour
{
    public string unitName;
    public string unitLevel;

    public int physBaseDamage;
    public int mageBaseDamage;
    [HideInInspector] public int physDamage;
    [HideInInspector] public int mageDamage;


    public int defense;
    public int speed;

    public int maxHP;
    public int currentHP;

    public int maxMP;
    public int currentMP;

    public int physShield;
    public int mageShield;

    public bool immobilized; //can't change position
    public bool stunned; //can't do anything

    public TextMeshPro nameText;
    public TextMeshPro healthText;

    public static event Action<Unit> unitDied;

    public List<Effect> effectList = new List<Effect>();



    private void Start()
    {
        nameText.text = unitName;
        healthText.text = currentHP + "/" + maxHP;
        BattleSystem.updateHealth += CheckHealth;
    }

    private void OnDestroy()
    {
        BattleSystem.updateHealth -= CheckHealth;
    }

    public void TakeDamage(int dmg, DamageType damageType)
    {
        if (physShield > 0 && damageType == DamageType.Physical)
        {
            int dmgReduction = Mathf.CeilToInt(physShield / 5);
            if (dmg - dmgReduction > physShield)
            {
                int dmgLeft = (dmg - dmgReduction) - physShield;
                physShield -= (dmg - dmgReduction);
                currentHP -= dmgLeft;
            }

        }
        else if (mageShield > 0 && damageType == DamageType.Magic)
        {
            int dmgReduction = Mathf.CeilToInt(mageShield / 5);
            if (dmg - dmgReduction > mageShield)
            {
                int dmgLeft = (dmg - dmgReduction) - mageShield;
                mageShield -= (dmg - dmgReduction);
                currentHP -= dmgLeft;
            }
        }
        else
        {
            currentHP -= dmg;
        }

        CheckHealth();
    }

    public void CheckHealth()
    {
        if (currentHP > maxHP)
        {
            currentHP = maxHP;
        }
            
        if (currentHP <= 0)
        {
            Destroy(gameObject);
            unitDied?.Invoke(this);
        }
        healthText.text = currentHP + "/" + maxHP;
    }
}
