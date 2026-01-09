using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ImageFlipController : MonoBehaviour
{
    public List<GameObject> flipImages;

    public GameObject dim;
    GameObject currentImage;
    private int imageCounter = 0;
    private int n = 0;
    // Start is called before the first frame update
    void Start()
    {
        //imageCounter = flipImages.Count;
        //  Debug.Log(flipImages.Count);

        //for (int i = 0; i < flipImages; i++)
        {

        }
        InvokeRepeating("FlipImage", 0f, 2.5f);

        //dim.GetComponent<SpriteRenderer>().enabled = false;

        WaitTutorial();
        //dim.GetComponent<SpriteRenderer>().enabled = false;


    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.N))
        {
                switch (n)
            {
                case 0:
                    n++;
                    flipImages[0].GetComponent<SpriteRenderer>().enabled = false;
                    break;
                case 1:
                    n++;
                    flipImages[1].GetComponent<SpriteRenderer>().enabled = false;
                    break;
                case 2:
                    n++;
                    dim.GetComponent<SpriteRenderer>().enabled = false;
                    break;
            }

        }
            /*
            for (int i = 0; i < flipImages.Count; i++)
            {
                if (flipImages[i].enabled && (Time.time >= timeWhenDisappear))
                {
                    WhateverTextThingy.enabled = false;
                }
            }
            */


        }

    void FlipImage()
    {

        Debug.Log(imageCounter);
        if (currentImage != null)
        {
            Destroy(currentImage);
        }
        else { }
        if (imageCounter <= flipImages.Count)
        {
            currentImage = Instantiate(flipImages[imageCounter], new Vector2(0f, 0f), Quaternion.identity);
        }
        if (imageCounter >= flipImages.Count)
        {
            //dim.GetComponent<SpriteRenderer>().enabled = false;
            imageCounter = 0;
        }
        else
        {
            imageCounter++;
        }



        // yield return new WaitForSeconds(5f);
        // StartCoroutine(FlipImage());
    }

    IEnumerator WaitTutorial()
    {
        yield return new WaitForSeconds(5f);
        //dim.GetComponent<SpriteRenderer>().enabled = false;
    }

}

//dim.GetComponent<SpriteRenderer>().enabled = false;