using System.Collections;
using UnityEngine;

public class play : MonoBehaviour
{
    public  bool isinBattle;
    public GameObject player1 = null;
    public GameObject player2 = null;
    public SelectValues player1select;
    public SelectValues player2select;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (ImageTracker.Instance.prefabGeneratedsList.Count == 2)
            {
                if (isinBattle == false)
                {
                    isinBattle = true;
                    foreach (var cube in ImageTracker.Instance.prefabGeneratedsList)
                    {
                        cube.GetComponent<materialManager>().startGame();
                        if (player1 == null)
                        {
                            player1 = cube;
                        }
                        else if (player2 == null)
                        {
                            player2 = cube;
                        }
                    }
                    StartCoroutine(wins());
                }
            }
            else
            {
                Debug.Log("no hay jugadores necesarios");
            }
        }
    }
    IEnumerator wins()
    {
        yield return new WaitForSeconds(6f);
        if (player1 != null && player2 != null)
        {
            player1select = player1.GetComponent<materialManager>().choice;
            player2select = player2.GetComponent<materialManager>().choice;

            if (player1select == player2select)
            {
                Debug.Log("Empate!");
            }
            else
            {
                switch (player1select)
                {
                    case SelectValues.Rocks:
                        if (player2select == SelectValues.Scissors)
                        {
                            Debug.Log("Player 1");
                            player2.GetComponent<materialManager>().Lose();
                        }
                        else
                        {
                            Debug.Log("Player 2");
                            player1.GetComponent<materialManager>().Lose();
                        }
                        break;

                    case SelectValues.Paper:
                        if (player2select == SelectValues.Rocks)
                        {
                            Debug.Log("Player 1");
                            player2.GetComponent<materialManager>().Lose();
                        }
                        else
                        {
                            Debug.Log("Player 2");
                            player1.GetComponent<materialManager>().Lose();
                        }
                        break;

                    case SelectValues.Scissors:
                        if (player2select == SelectValues.Paper)
                        {
                            Debug.Log("Player 1");
                            player2.GetComponent<materialManager>().Lose();
                        }
                        else
                        {
                            Debug.Log("Player 2");
                            player1.GetComponent<materialManager>().Lose();
                        }
                        break;
                }
            }
            isinBattle = false;
        }
    }
}
