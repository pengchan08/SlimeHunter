using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainManager : MonoBehaviour
{ 
    public GameObject button; 
    
    void Start()
    {
        button.SetActive(false);
        StartCoroutine(ActiveButton());
    }
    
    IEnumerator ActiveButton()
    {
        yield return new WaitForSeconds(1f);
        button.SetActive(true);
    }
}
