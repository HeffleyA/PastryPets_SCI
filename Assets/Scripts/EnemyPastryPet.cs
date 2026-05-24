using UnityEngine;

public class EnemyPastryPet : PastryPet
{
    public override int GetExp()
    {
        throw new System.NotImplementedException();
    }

    public override int GetExpToLevel()
    {
        throw new System.NotImplementedException();
    }

    public override string GetName()
    {
        throw new System.NotImplementedException();
    }

    public override void OnGetAttacked(PastryPet opp)
    {
        damageToTake += (int)(opp.GetAttack() * 0.1);

        this.SetHealth(GetHealth() - damageToTake);
    }

    protected override void OnKnockedOut()
    {
        throw new System.NotImplementedException();
    }

    public override void OnLevelUp(int remainingExp)
    {
        throw new System.NotImplementedException();
    }

    public override void SetExp(int value)
    {
        throw new System.NotImplementedException();
    }

    public override void SetExpToLevel(int value)
    {
        throw new System.NotImplementedException();
    }

    public override void SetName(string value)
    {
        throw new System.NotImplementedException();
    }

    public void CreateEnemyPet()
    {
        switch (random.Next(5))
        {
            case 0:
                this.SetSpecies(PastryPet.Species.Cookiedile);
                break;
            case 1:
                this.SetSpecies(PastryPet.Species.Puppuff);
                break;
            case 2:
                this.SetSpecies(PastryPet.Species.Cupcat);
                break;
            case 3:
                this.SetSpecies(PastryPet.Species.Bonbonny);
                break;
            case 4:
                this.SetSpecies(PastryPet.Species.Moofin);
                break;
            default:
                break;
        }
        this.SetName(this.GetSpecies().ToString());

        switch (random.Next(10))
        {
            case 0:
                this.SetType(PastryPet.Type.Basic);
                break;
            case 1:
                this.SetType(PastryPet.Type.Pyro);
                break;
            case 2:
                this.SetType(PastryPet.Type.Aqua);
                break;
            case 3:
                this.SetType(PastryPet.Type.Gaia);
                break;
            case 4:
                this.SetType(PastryPet.Type.Terra);
                break;
            case 5:
                this.SetType(PastryPet.Type.Spark);
                break;
            case 6:
                this.SetType(PastryPet.Type.Toxic);
                break;
            case 7:
                this.SetType(PastryPet.Type.Metallic);
                break;
            case 8:
                this.SetType(PastryPet.Type.Aero);
                break;
            case 9:
                this.SetType(PastryPet.Type.Arcane);
                break;
            default:
                break;
        }

        this.AssignWeakTo();
        this.AssignBaseStats();
    }
}
