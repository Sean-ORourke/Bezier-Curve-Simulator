using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionController : MonoBehaviour
{

    //private int numScene = 1;
    // Start is called before the first frame update
    void Start()
    {
        //Screen.SetResolution(1046, 537, false);
    }

    // Update is called once per frame
    void Update()
    {
        //if (SceneManager.GetActiveScene().name == "Title")
            //{
            if (Input.GetKeyDown(KeyCode.P))
            {
                SceneManager.LoadScene("Parametric_Equations", LoadSceneMode.Single);
            }

            if (Input.GetKeyDown(KeyCode.B))
            {
                SceneManager.LoadScene("bezier_curves_showcase", LoadSceneMode.Single);
            }

            if (Input.GetKeyDown(KeyCode.C))
            {
                SceneManager.LoadScene("Credits", LoadSceneMode.Single);
            }

            if (Input.GetKeyDown(KeyCode.T))
            {
                SceneManager.LoadScene("Title", LoadSceneMode.Single);
            }

        //}
        /*
        if (Input.GetKeyDown(KeyCode.C) && (SceneManager.GetActiveScene().name == "FirstCutScene"))
        {
            SceneManager.LoadScene("Beginning", LoadSceneMode.Single);
        }

        if (Input.GetKeyDown(KeyCode.C) && (SceneManager.GetActiveScene().name == "SecondCutScene"))
        {
            SceneManager.LoadScene("Choice", LoadSceneMode.Single);
        }

        if (Input.GetKeyDown(KeyCode.C) && (SceneManager.GetActiveScene().name == "WinCutScene" || SceneManager.GetActiveScene().name == "LoseCutScene"))
        {
            SceneManager.LoadScene("Credits", LoadSceneMode.Single);
        }

        if (Input.GetKeyDown(KeyCode.C) && (SceneManager.GetActiveScene().name == "Credits"))
        {
            SceneManager.LoadScene("Title", LoadSceneMode.Single);
        }
        */
    }

    /*private void OnTriggerEnter2D(Collider2D collision)

    {
        Debug.Log(collision.gameObject.tag);
        if (collision.gameObject.tag == "Player")
        {
            switch (SceneManager.GetActiveScene().name.ToLower())
            {
                case "beginning":

                    if (gameObject.tag == "mid")
                    {
                        SceneManager.LoadScene("SecondCutScene");
                    }

                    break;
                case "choice":
                    if (gameObject.tag == "altFinish")
                    {

                        SceneManager.LoadScene("LoseCutScene");
                        //SceneManager.LoadScene("01_Step1");
                        numScene = 3;
                        Debug.Log("crossed alt finish!");
                    }

                    if (gameObject.tag == "Higher")
                    {
                        SceneManager.LoadScene("Higher");
                        //SceneManager.LoadScene("01_Step1");
                        numScene = 3;
                        Debug.Log(numScene);
                    }
                    break;

                case "higher":
                    if (gameObject.tag == "Finish")
                    {
                        SceneManager.LoadScene("WinCutScene");
                        //SceneManager.LoadScene("01_Step1");
                        numScene = 3;
                        Debug.Log(numScene);
                    }
                    break;
                default:
                    Debug.Log("not good");
                    break;
            }




        }
    }*/
}


