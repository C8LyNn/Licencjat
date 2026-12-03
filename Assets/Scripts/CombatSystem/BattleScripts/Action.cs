using System.Collections.Generic;

[System.Serializable]
public class Action
{
    public Unit actionSender;
    public ActionType actionType;
    public List<Unit> actionsRecievers = new List<Unit>();
    public bool isPlayerAction;
}