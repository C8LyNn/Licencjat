using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Spell", menuName = "Scriptable Objects/Spell")]
public class SpellData : ScriptableObject
{
    public string spellName = "New spell";
    public int damage = 3;
    [Min(1)] public int targetCount = 1;
    public Effect effectInflicted;


    public bool samePatternForAllTargets = true;

    public TargetPattern sharedPattern = new TargetPattern();
    public List<TargetPattern> perTargetPatterns = new List<TargetPattern>();

    public TargetPattern GetPattern(int targetIndex)
    {
        if (targetCount <= 1 || samePatternForAllTargets)
            return sharedPattern;

        if(targetIndex >= 0 && targetIndex < perTargetPatterns.Count)
            return perTargetPatterns[targetIndex];

        return sharedPattern;
    }
}