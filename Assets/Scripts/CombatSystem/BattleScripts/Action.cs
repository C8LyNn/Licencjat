using System.Collections.Generic;

[System.Serializable]
public class Action
{
    public Unit actionSender;
    public ActionType actionType;
    public bool isPlayerAction;
    public List<Unit> actionsRecievers = new List<Unit>();

    public SpellData spell;
    public List<int> chosenSlots = new List<int>();
}