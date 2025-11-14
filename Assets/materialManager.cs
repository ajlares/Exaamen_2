using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class materialManager : MonoBehaviour
{
    public Material questionMaterial;
    public List<Material> selectsMaterials = new List<Material>();
    public SelectValues choice = new SelectValues();

    private void Start()
    {
        gameObject.GetComponent<MeshRenderer>().material = questionMaterial;
    }

    public void startGame()
    {
        StartCoroutine(CreateQuestion());
    }
    IEnumerator CreateQuestion()
    {
        choice = SelectValues.Null;
        gameObject.GetComponent<MeshRenderer>().material = questionMaterial;
        yield return new WaitForSeconds(5f);
        int selects = Random.Range(0, 3); 
        gameObject.GetComponent<MeshRenderer>().material = selectsMaterials[selects];
        switch (selects)
        {
            case 0:
                choice = SelectValues.Rocks;
                break;
            case 1:
                choice = SelectValues.Paper;
                break;
            case 2:
                choice = SelectValues.Scissors;
                break;
            default:
                choice = SelectValues.Null;
                break;
        }
    }
    public void Lose()
    {
        gameObject.GetComponent<MeshRenderer>().material = questionMaterial;
    }
}