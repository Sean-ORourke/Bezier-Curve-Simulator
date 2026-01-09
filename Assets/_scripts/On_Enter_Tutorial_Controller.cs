using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class On_Enter_Tutorial_Controller : MonoBehaviour
{

    public List<GameObject> flipImages;
    public GameObject dim;
    public GameObject n_prompt;
    GameObject currentImage;
    private int imageCounter = 0;
    private int n = 0;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 1; i < flipImages.Count; i++)
        {
            //flipImages[i].GetComponent<SpriteRenderer>().enabled = false;
            flipImages[i].gameObject.SetActive(false);
        }

        //n_prompt.SetActive(false);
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
                    flipImages[0].gameObject.SetActive(false);
                    flipImages[1].gameObject.SetActive(true);
                    break;
                case 1:
                    n++;
                    flipImages[1].gameObject.SetActive(false);
                    flipImages[2].gameObject.SetActive(true);
                    break;

                case 2:
                    n++;
                    flipImages[2].gameObject.SetActive(false);
                    flipImages[3].gameObject.SetActive(true);
                    break;

                case 3:
                    n++;
                    flipImages[3].gameObject.SetActive(false);
                    flipImages[4].gameObject.SetActive(true);
                    break;

                case 4:
                    n++;
                    flipImages[4].gameObject.SetActive(false);
                    flipImages[5].gameObject.SetActive(true);
                    break;

                case 5:
                    n++;
                    flipImages[5].gameObject.SetActive(false);
                    flipImages[6].gameObject.SetActive(true);
                    break;

                case 6:
                    n++;
                    flipImages[6].gameObject.SetActive(false);
                    flipImages[7].gameObject.SetActive(true);
                    break;

                case 7:
                    n++;
                    flipImages[7].gameObject.SetActive(false);
                    flipImages[8].gameObject.SetActive(true);
                    break;

                case 8:
                    n++;
                    flipImages[8].gameObject.SetActive(false);
                    flipImages[9].gameObject.SetActive(true);
                    break;

                case 9:
                    n++;
                    flipImages[9].gameObject.SetActive(false);
                    flipImages[10].gameObject.SetActive(true);
                    break;

                case 10:
                    n++;
                    flipImages[10].gameObject.SetActive(false);
                    flipImages[11].gameObject.SetActive(true);
                    break;

                case 11:
                    n++;
                    flipImages[11].gameObject.SetActive(false);
                    flipImages[12].gameObject.SetActive(true);
                    break;

                case 12:
                    n++;
                    flipImages[12].gameObject.SetActive(false);
                    flipImages[13].gameObject.SetActive(true);
                    break;

                case 13:
                    n++;
                    flipImages[13].gameObject.SetActive(false);
                    flipImages[14].gameObject.SetActive(true);
                    break;

                case 14:
                    n++;
                    flipImages[14].gameObject.SetActive(false);
                    //flipImages[15].gameObject.SetActive(true);
                    flipImages[16].gameObject.SetActive(true);
                    break;

                case 15:
                    n++;
                    //flipImages[15].gameObject.SetActive(false);
                    flipImages[16].gameObject.SetActive(false);
                    flipImages[17].gameObject.SetActive(true);

                    break;

                case 16:
                    n++;
                    
                    flipImages[17].gameObject.SetActive(false);
                    flipImages[18].gameObject.SetActive(true);
                    break;

                case 17:
                    n++;
                    flipImages[18].gameObject.SetActive(false);
                    flipImages[15].gameObject.SetActive(true);
                    break;

                case 18:
                    n++;
                    flipImages[15].gameObject.SetActive(false);
                    flipImages[19].gameObject.SetActive(true);
                    flipImages[20].gameObject.SetActive(true);

                    break;

                case 19:
                    n++;
                    flipImages[19].gameObject.SetActive(false);
                    flipImages[21].gameObject.SetActive(true);
                    break;

                case 20:
                    n++;
                    flipImages[21].gameObject.SetActive(false);
                    flipImages[22].gameObject.SetActive(true);
                    break;

                case 21:
                    n++;
                    flipImages[22].gameObject.SetActive(false);
                    flipImages[23].gameObject.SetActive(true);
                    break;

                case 22:
                    n++;
                    flipImages[23].gameObject.SetActive(false);
                    flipImages[24].gameObject.SetActive(true);
                    break;

                case 23:
                    n++;
                    flipImages[24].gameObject.SetActive(false);
                    
                    flipImages[25].gameObject.SetActive(true);
                    break;

                case 24:
                    n++;
                    flipImages[20].gameObject.SetActive(false);
                    flipImages[25].gameObject.SetActive(false);
                    n_prompt.SetActive(false);
                    dim.GetComponent<SpriteRenderer>().enabled = false;

                    //flipImages[26].gameObject.SetActive(true);
                    break;

                //case 26:
                //    Debug.Log("case 26!");
                //    n++;
                //    flipImages[26].gameObject.SetActive(false);
                //    n_prompt.SetActive(false);
                //    dim.GetComponent<SpriteRenderer>().enabled = false;
                //    break;
            }

        }


    }
}
