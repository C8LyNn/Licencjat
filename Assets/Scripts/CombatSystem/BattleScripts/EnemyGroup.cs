using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class EnemyGroup : MonoBehaviour
{
    //Position 1 is the farthest position to the opposing team: _ _ _ _ | _ _ _ _<- position 1
    //So 4th positions are always next to each other
    //It's done this way because the player is always on the position 1 in our team
    public List<GameObject> enemyList = new List<GameObject>();

    private void ActivateThis()
    {
        GetIntoBattle();
    }

    private void GetIntoBattle()
    {
        GameManager.enemyTeam = new List<GameObject>(this.enemyList);

        if (enemyList.Count > 0)
        {
            SceneManager.LoadScene("CombatTestingScene");
        }
        else
        {
            Debug.Log("Enemy Group is empty!");
        }
    }


}
