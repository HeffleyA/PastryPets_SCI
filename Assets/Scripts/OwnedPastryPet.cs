using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class OwnedPastryPet : PastryPet
{
    override
    public string GetName() { return name; }

    override
    public int GetExp() { return exp; }

    override
    public int GetExpToLevel() { return expToLvl; }
    
    override
    public void SetName(string value) { name = value; }

    override
    public void SetExp(int value) { exp = value; }

    override
    public void SetExpToLevel(int value) { expToLvl = value; }

    override
    public void OnLevelUp(int remainingExp)
    {
        level++;

        health = (int)(health + ((health * 0.1)) / 2);
        attack = (int)(attack + ((attack * 0.1)) / 2);
        defense = (int)(defense + ((defense * 0.1)) / 2);
        speed = (int)(speed + ((speed * 0.1)) / 2);

        exp = remainingExp;
        expToLvl = level * random.Next(3, 5);
    }

    override
    public void OnGetAttacked(PastryPet opp)
    {
        damageToTake += (int)(opp.GetAttack() * 0.1);

        if (opp.type == this.weakTo)
        {
            int damageMod = damageToTake / 2;
            damageToTake += damageMod;
            opp.hitSuperEffective = true;
        }

        if (random.Next(16) == 5)
        {
            int damageMod = damageToTake / 2;
            damageToTake += damageMod;
            opp.hitCritical = true;
        }
        
        if (this.isDefending)
        {
            damageToTake = damageToTake / 2;
            hasDefended = true;
            isDefending = false;
        }

        if (this.isDodging)
        {
            if (random.Next(11) == 5)
            {
                damageToTake = 0;
                hasDodged = true;
            }
            else
            {
                hasDodged = false;
            }

            isDodging = false;
        }

        this.SetHealth(GetHealth() - damageToTake);
    }

    override
    protected void OnKnockedOut()
    {

    }


}