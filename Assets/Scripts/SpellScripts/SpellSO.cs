using System.IO;
using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "Spell", menuName = "Scriptable Objects/Spell")]
public class SpellSO : ScriptableObject
{
    [Header("Target Details")]
    public int targetNumber;
    public enum TargetType {NONE, CHOICE, SET, MIRROR};

    [Header("Spell Details")]
    public string spellName;
    public string spellID;

    [Header("Spell Effects")]
    public float? damageMult;
    public float? healNumber;
    //public Effect inflictedEffect;




}