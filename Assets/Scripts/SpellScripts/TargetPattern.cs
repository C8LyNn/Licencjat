using System;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.Loading;

public enum TargetCell { NONE, CHOICE, SET, MIRROR }

[Serializable]
public class TargetPattern
{

    public const int Size = 4;

    public TargetCell[] cells = new TargetCell[4];

    public int ChoiceIndex => Array.IndexOf(cells, TargetCell.CHOICE);

    public bool NeedsChoice => ChoiceIndex >= 0;

    public List<int> GetHitSlots(int chosenSlot, Unit[] slots)
    {
        List<int> result = new List<int>();
        if (cells == null || cells.Length != Size || slots == null)
            return result;

        int choice = ChoiceIndex;

        if (choice >= 0)
        {
            AddSlot(result, chosenSlot, slots.Length);

            for (int i = 0; i < Size; i++)
            {
                int offset = i - choice;

                if (cells[i] == TargetCell.SET)
                {
                    AddSlot(result, chosenSlot + offset, slots.Length);
                }
                else if (cells[i] == TargetCell.MIRROR)
                {
                    AddSlot(result, chosenSlot + offset, slots.Length);
                }
            }
        }
        else
        {
            int anchor = FirstAliveSlot(slots);
            if (anchor < 0)
                return result;

            for (int i = 0; i < Size; i++)
            {
                if (cells[i] == TargetCell.SET)
                {
                    AddSlot(result, anchor + i, slots.Length);
                }
            }
        }

        return result;
    }

    private static void AddSlot(List<int> result, int slot, int slotCount)
    {
        if (slot >= 0 && slot < slotCount && !result.Contains(slot))
            result.Add(slot);
    }

    private static int FirstAliveSlot(Unit[] slots)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (IsAlive(slots[i]))
                return i;
        }
        return -1;
    }

    public static bool IsAlive(Unit u)
    {
        return u != null && u.currentHP > 0;
    }

    public static List<string> Validate(TargetCell[] cells)
    {
        List<string> warnings = new List<string>();
        int choiceCount = 0;
        bool hasSet = false;
        bool hasMirror = false;

        foreach (TargetCell c in cells)
        {
            if (c == TargetCell.CHOICE) choiceCount++;
            if (c == TargetCell.SET) hasSet = true;
            if (c == TargetCell.MIRROR) hasMirror = true;
        }

        if (choiceCount > 1)
            warnings.Add("Wzór mo¿e mieæ tylko jedno pole CHOICE. Liczone bêdzie pierwsze od lewej");

        if (choiceCount == 0 && hasMirror)
            warnings.Add("MIRROR dzia³a tylko razem z CHOICE. Bez CHOICE pola MIRROR s¹ pomijane");

        if (choiceCount == 0 && !hasSet)
            warnings.Add("Wzór jest pusty; czar w nic nie trafi");

        return warnings;
    }
}
