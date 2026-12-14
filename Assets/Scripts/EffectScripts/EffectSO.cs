using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "Effect", menuName = "ScriptableObjects/Effects")]
public class EffectSO : MonoBehaviour
{
    public string effectName;
    public EffectType effectType;
    public int numberInflicted;
    public int stackInflicted;
}

public enum DamageType
{
    Magic,
    Physical
}
public enum EffectType
{
    //DEFENSYWA I STATUSY
    PhysShield, //Pancerz
    MageShield, //Os³ona
    PhysShatter, //Kruszenie
    MageShatter, //Rozproszenie
    PhysBoost, //Potêga - procentowe
    MageBoost, //Amplifikacja - procentowe
    PhysWeaken, //Wyczerpanie
    MageWeaken, //Zak³ócenie

    //CZASOWOŒÆ I KONTROLA
    Regen, //Regeneracja
    Bleed, //Krwawienie
    Poison, //Trucizna
    Immobilize, //Unieruchomienie
    Stun, //Og³uszenie
}

public class Effect
{
    public EffectSO effectData;

    public string name;
    public EffectType type;

    public int numberInflicted;
    public DamageType damageType;
    public int numberOfStacks;

    public bool additiveStack;
    public bool resolved;

    private void Start()
    {
        name = effectData.name;
        type = effectData.effectType;
        numberInflicted = effectData.numberInflicted;
    }
}

public interface EffectLogic
{
    public void AddEffect(Effect effect, Unit unit, int stacksToInflict) //ADD CHECK FOR SAME EFFECTS
    {
        if (unit.effectList.Contains(effect))
        {
            if (effect.additiveStack)
            {
                //effect.numberOfStacks
            }
        }
        unit.effectList.Add(effect);
    }

    public void ResolveEffect(Effect effect, Unit unit) //resolves a single effect
    {
        switch (effect.type)
        {
            case EffectType.PhysShield: //PANCERZ
                unit.physShield += effect.numberInflicted;
                unit.effectList.Remove(effect);
                break;

            case EffectType.MageShield: //OS£ONA
                unit.mageShield += effect.numberInflicted;
                unit.effectList.Remove(effect);
                break;

            case EffectType.PhysShatter: //KRUSZENIE
                unit.physShield -= effect.numberInflicted;
                unit.effectList.Remove(effect);
                break;

            case EffectType.MageShatter: //ROZPROSZENIE
                unit.mageShield -= effect.numberInflicted;
                unit.effectList.Remove(effect);
                break;

            case EffectType.PhysBoost: //POTÊGA
                unit.physDamage *= effect.numberInflicted;
                effect.resolved = true;
                break;

            case EffectType.MageBoost: //AMPLIFIKACJA
                unit.mageDamage *= effect.numberInflicted;
                effect.resolved = true;
                break;

            case EffectType.PhysWeaken: //WYCZERPANIE
                unit.physDamage *= effect.numberInflicted;
                effect.resolved = true;
                break;

            case EffectType.MageWeaken: //ZAK£ÓCENIE
                unit.physDamage *= effect.numberInflicted;
                effect.resolved = true;
                break;

            case EffectType.Regen: //REGENERACJA
                unit.currentHP += effect.numberInflicted;
                unit.CheckHealth();
                effect.resolved = true;
                break;

            case EffectType.Bleed: //KRWAWIENIE
                unit.TakeDamage(effect.numberInflicted, effect.damageType);
                unit.CheckHealth();
                effect.resolved = true;
                break;

            case EffectType.Poison: //TRUCIZNA
                unit.TakeDamage(effect.numberInflicted, effect.damageType);
                unit.CheckHealth();
                effect.resolved = true;
                break;

            case EffectType.Immobilize: //UNIERUCHOMIENIE
                unit.immobilized = true;
                effect.resolved = true;
                break;

            case EffectType.Stun: //OG£USZENIE
                unit.stunned = true;
                effect.resolved = true;
                break;
            }
        }
    public void ResolveAllEffects(Unit unit) //resolves all effects
    {
        unit.physDamage = unit.physBaseDamage;
        unit.mageDamage = unit.mageBaseDamage;
        foreach (Effect effect in unit.effectList)
        {
            if (unit == null)
            {
                Debug.Log("Unit is dead; Stopped resolving effects");
                break;
            }
            switch (effect.type)
            {
                case EffectType.PhysBoost: //POTÊGA
                    unit.physDamage *= effect.numberInflicted;
                    if(effect.resolved == true)
                    {
                        effect.resolved = false;
                        continue;
                    }
                    else if (effect.numberOfStacks > 0)
                    {
                        effect.numberOfStacks--;
                    }
                    else
                    {
                        unit.effectList.Remove(effect);
                    }
                    continue;

                case EffectType.MageBoost: //AMPLIFIKACJA
                    unit.mageDamage *= effect.numberInflicted;
                    if (effect.resolved == true)
                    {
                        effect.resolved = false;
                        continue;
                    }
                    else if (effect.numberOfStacks > 0)
                    {
                        effect.numberOfStacks--;
                    }
                    else
                    {
                        unit.effectList.Remove(effect);
                    }
                    continue;

                case EffectType.PhysWeaken: //WYCZERPANIE
                    unit.physDamage *= effect.numberInflicted;
                    if (effect.resolved == true)
                    {
                        effect.resolved = false;
                        continue;
                    }
                    else if (effect.numberOfStacks > 0)
                    {
                        effect.numberOfStacks--;
                    }
                    else
                    {
                        unit.effectList.Remove(effect);
                    }
                    continue;

                case EffectType.MageWeaken: //ZAK£ÓCENIE
                    unit.physDamage *= effect.numberInflicted;
                    if (effect.resolved == true)
                    {
                        effect.resolved = false;
                        continue;
                    }
                    else if (effect.numberOfStacks > 0)
                    {
                        effect.numberOfStacks--;
                    }
                    else
                    {
                        unit.effectList.Remove(effect);
                    }
                    continue;

                case EffectType.Regen: //REGENERACJA
                    unit.TakeDamage(effect.numberInflicted, effect.damageType);
                    unit.CheckHealth();
                    if (effect.resolved == true)
                    {
                        effect.resolved = false;
                        continue;
                    }
                    else if (effect.numberOfStacks > 0)
                    {
                        effect.numberOfStacks--;
                    }
                    else
                    {
                        unit.effectList.Remove(effect);
                    }
                    continue;

                case EffectType.Bleed: //KRWAWIENIE
                    unit.TakeDamage(effect.numberInflicted, effect.damageType);
                    unit.CheckHealth();
                    if (effect.resolved == true)
                    {
                        effect.resolved = false;
                        continue;
                    }
                    else if (effect.numberOfStacks > 0)
                    {
                        effect.numberOfStacks--;
                    }
                    else
                    {
                        unit.effectList.Remove(effect);
                    }
                    continue;

                case EffectType.Poison: //TRUCIZNA
                    unit.TakeDamage(effect.numberInflicted, effect.damageType);
                    unit.CheckHealth();
                    if (effect.resolved == true)
                    {
                        effect.resolved = false;
                        continue;
                    }
                    else if (effect.numberOfStacks > 0)
                    {
                        effect.numberOfStacks--;
                    }
                    else
                    {
                        unit.effectList.Remove(effect);
                    }
                    continue;

                case EffectType.Immobilize: //UNIERUCHOMIENIE
                    unit.immobilized = true;
                    if (effect.resolved == true)
                    {
                        effect.resolved = false;
                        continue;
                    }
                    else if (effect.numberOfStacks > 0)
                    {
                        effect.numberOfStacks--;
                    }
                    else
                    {
                        unit.immobilized = false;
                        unit.effectList.Remove(effect);
                    }
                    continue;

                case EffectType.Stun: //OG£USZENIE
                    unit.stunned = true;
                    if (effect.resolved == true)
                    {
                        effect.resolved = false;
                        continue;
                    }
                    else if (effect.numberOfStacks > 0)
                    {
                        effect.numberOfStacks--;
                    }
                    else
                    {
                        unit.stunned = false;
                        unit.effectList.Remove(effect);
                    }
                    continue;
            }
        }
    }
}
