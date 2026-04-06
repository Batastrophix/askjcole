using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Randomizer : MonoBehaviour
{
    public InputActionReference askAction;
    
    public GameObject[] jcoles;
    public int jcoleRandomizer;

    public Animator canvasAnimator;
    private bool isCanvasAnimated = false;
    private float canvasTimer = 0.0f;
    public float canvasTimerMax = 2.05f;
    private AudioSource audioSource;
    public AudioClip askedClip;
    
   // public GameObject jcole;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (askAction.action.WasPressedThisFrame() && !isCanvasAnimated)
        {
            canvasAnimator.SetBool("isAsked", true);
            audioSource.PlayOneShot(askedClip);
            isCanvasAnimated = true;
        }

        if (isCanvasAnimated)
        {
            canvasTimer += Time.deltaTime;
        }
        else
        {
            canvasTimer = 0.0f;
        }

        if (canvasTimer >= canvasTimerMax)
        {
            canvasAnimator.SetBool("isAsked", false);
            
            int rand = Random.Range(0, 100);

            if (rand < 33)
            {
                jcoleRandomizer = 0;
            }
            else if (rand > 33 && rand < 66)
            {
                jcoleRandomizer = 1;
            }
            else if (rand > 66 && rand < 99)
            {
                jcoleRandomizer = 2;
            }
            
            isCanvasAnimated = false;
        }
        
            
        //jcoleRandomizer = Random.Range(0, jcoles.Length);

            

        switch (jcoleRandomizer)
        {
            case 0:
                HappyJCole();
                break;
            case 1:
                ConfusedJCole();
                break;
            case 2:
                SadJCole();
                break;
        }
    }



    private void HappyJCole()
    {
        for (int i = 0; i < jcoles.Length; i++)
        {
            if (i == 0)
            {
                jcoles[i].SetActive(true);
            }
            else
            {
                jcoles[i].SetActive(false);
            }
        }
    }
    
    private void ConfusedJCole()
    {
        for (int i = 0; i < jcoles.Length; i++)
        {
            if (i == 1)
            {
                jcoles[i].SetActive(true);
            }
            else
            {
                jcoles[i].SetActive(false);
            }
        }
    }
    
    private void SadJCole()
    {
        for (int i = 0; i < jcoles.Length; i++)
        {
            if (i == 2)
            {
                jcoles[i].SetActive(true);
            }
            else
            {
                jcoles[i].SetActive(false);
            }
        }
    }
}
