using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Randomizer : MonoBehaviour
{

    public GameObject[] jcoles;
    public int jcoleRandomizer;
   // public GameObject jcole;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jcoleRandomizer = Random.Range(0, jcoles.Length);


            switch (jcoleRandomizer)
            {
                case 0:
                    jcoles[0].SetActive(true);
                    jcoles[1].SetActive(false);
                    break;
                case 1:
                    jcoles[0].SetActive(false);
                    jcoles[1].SetActive(true);
                    break;
            }
        }
    }
}
