using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public abstract class PastryPet
{
    protected System.Random random = new System.Random();

    public enum Species
    {
        Cookiedile,
        Bonbonny,
        Puppuff,
        Cupcat,
        Moofin,
        Default
    }

    public enum Type
    {
        Basic,
        Pyro,
        Aqua,
        Gaia,
        Terra,
        Spark,
        Toxic,
        Metallic,
        Aero,
        Arcane,
        Default
    }

    protected string name;
    protected Species species = Species.Default;
    public Type type = Type.Basic;
    protected Type weakTo = Type.Basic;
    public int maxHealth;
    public int health;
    protected int attack;
    protected int defense;
    protected int speed;
    protected int level;

    protected int exp;
    protected int expToLvl;
    protected bool knockedOut;
    public int damageToTake = 0;

    protected Sprite[] sprites;
    protected SpriteRenderer spriteRenderer;

    public bool isAttacking = false;
    protected bool isDefending = false;
    protected bool isDodging = false;
    public bool hitCritical;
    public bool hitSuperEffective;
    public bool hasDodged = false;
    public bool hasDefended = false;

    public abstract string GetName();
    public abstract int GetExp();
    public abstract int GetExpToLevel();

    public Species GetSpecies() { return species; }
    protected Type GetType() { return type; }
    public Type GetWeakTo() { return weakTo; }
    public int GetMaxHealth() { return maxHealth; }
    public int GetHealth() { return health; }
    public int GetAttack() { return attack; }
    public int GetDefense() { return defense; }
    public int GetSpeed() { return speed; }
    public int GetLevel() { return level; }
    public bool GetKnockedOut() { return knockedOut; }

    public abstract void SetName(string value);
    public abstract void SetExp(int value);
    public abstract void SetExpToLevel(int value);

    public void SetSpecies (Species value) { species = value; }
    public void SetType(Type value) { type = value; }
    public void SetWeakTo(Type value) { weakTo = value; }
    public void SetMaxHealth(int value) { maxHealth = value; }
    public void SetHealth(int value) { health = value; }
    public void SetAttack(int value) { attack = value; }
    public void SetDefense(int value) { defense = value; }
    public void SetSpeed(int value) { speed = value; }
    public void SetLevel(int value) { level = value; }
    public void SetKnockedOut(bool value) { knockedOut = value; }

    public abstract void OnLevelUp(int remainingExp);

    public abstract void OnGetAttacked(PastryPet opp);

    protected abstract void OnKnockedOut();

    public void AssignWeakTo()
    {
        switch (type)
        {
            case Type.Basic:
                weakTo = Type.Toxic;
                return;
            case Type.Pyro:
                weakTo = Type.Aqua;
                return;
            case Type.Aqua:
                weakTo = Type.Gaia;
                return;
            case Type.Gaia:
                weakTo = Type.Pyro;
                return;
            case Type.Terra:
                weakTo = Type.Aero;
                return;
            case Type.Spark:
                weakTo = Type.Terra;
                return;
            case Type.Toxic:
                weakTo = Type.Metallic;
                return;
            case Type.Metallic:
                weakTo = Type.Arcane;
                return;
            case Type.Aero:
                weakTo = Type.Spark;
                return;
            case Type.Arcane:
                weakTo = Type.Basic;
                return;
        }
    }

    public void AssignBaseStats()
    {
        SetExpToLevel(10);
        SetExp(0);

        switch (species)
        {
            case Species.Cookiedile:
                maxHealth = random.Next(60, 80);
                health = maxHealth;
                attack = random.Next(65, 75);
                defense = random.Next(50, 65);
                speed = random.Next(40, 45);
                return;
            case Species.Bonbonny:
                maxHealth = random.Next(45, 65);
                health = maxHealth;
                attack = random.Next(50, 60);
                defense = random.Next(45, 60);
                speed = random.Next(60, 65);
                return;
            case Species.Puppuff:
                maxHealth = random.Next(55, 75);
                health = maxHealth;
                attack = random.Next(60, 70);
                defense = random.Next(55, 70);
                speed = random.Next(55, 60);
                return;
            case Species.Cupcat:
                maxHealth = random.Next(50, 70);
                health = maxHealth;
                attack = random.Next(55, 65);
                defense = random.Next(60, 75);
                speed = random.Next(50, 55);
                return;
            case Species.Moofin:
                maxHealth = random.Next(80, 100);
                health = maxHealth;
                attack = random.Next(70, 80);
                defense = random.Next(75, 90);
                speed = random.Next(45, 50);
                return;
        }
    }

    // Add these public properties to expose the protected fields for external access

    public bool IsAttacking
    {
        get => isAttacking;
        set => isAttacking = value;
    }

    public bool IsDefending
    {
        get => isDefending;
        set => isDefending = value;
    }

    public bool IsDodging
    {
        get => isDodging;
        set => isDodging = value;
    }
}