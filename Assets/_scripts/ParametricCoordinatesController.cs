using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ParametricCoordinatesController : MonoBehaviour
{
    /*float x = t - 1;
    float y = t;
    float NewX = 50;
    float NewY = 20;

    float OldX = 0;
    float OldY = 0;
    */

    float xEquation;
    float yEquation;

    public float xMultiplier = 2f;
    public float yMultiplier = 1f;

    public float xExponent = 1f;
    public float yExponent = 2f;

    public float xAdd = 0f;
    public float yAdd = 0f;

    public float t = 0f;
    public float tt = 0f;

    //public InputField tField;

    //private string input;

    [SerializeField] private Slider _slider;
    [SerializeField] private TextMeshProUGUI _sliderText;
    [SerializeField] private TextMeshProUGUI _tText;
    public TMP_InputField tBox;

    public LineRenderer lineRenderer;
    public LineRenderer lineRenderer2;
    //public LineRenderer partialLineRenderer;
    //public Transform point0, point1, point2, point3;

    private int numPoints = 25;
    private Vector3[] positions = new Vector3[25];
    private Vector3[] PartialPositions = new Vector3[25];

    public void ReadStringInputYA(string s)
    {
        yAdd = float.Parse(s);
        Debug.Log("yAdd = " + yAdd);
    }

    public void ReadStringInputXA(string s)
    {
        xAdd = float.Parse(s);
        Debug.Log("xAdd = " + xAdd);
    }

    public void ReadStringInputYE(string s)
    {
        yExponent = float.Parse(s);
        Debug.Log("yExponent = " + yExponent);
    }

    public void ReadStringInputXE(string s)
    {
        xExponent = float.Parse(s);
        Debug.Log("xExponent = " + xExponent);
    }

    public void ReadStringInputYM(string s)
    {
        yMultiplier = float.Parse(s);
        Debug.Log("yMulitplier = " + yMultiplier);
    }

    public void ReadStringInputXM(string s)
    {
        xMultiplier = float.Parse(s);
        Debug.Log("xMulitplier = " + xMultiplier);
    }

    public void ReadStringInputT(string s)
    {
        //input = s;
        //Debug.Log(input);

        t = float.Parse(s);
        _sliderText.text = float.Parse(s).ToString("0.00");
        Debug.Log("t = " + t);
    }


    // Start is called before the first frame update
    void Start()
    {

        xMultiplier = 2f;
        yMultiplier = 1f;

        xExponent = 1f;
        yExponent = 2f;

        xAdd = 0f;
        yAdd = 0f;

        //_tText.text = "69";

        //StartCoroutine(ExampleCoroutine());
        _slider.onValueChanged.AddListener((v) =>
        {
            _sliderText.text = v.ToString("0.00");
            t = v;
            _tText.text = _sliderText.text;
            tBox.text = _sliderText.text;

        });


    }

    // Update is called once per frame
    void Update()
    {

        _tText.text = _sliderText.text;
        xEquation = (xMultiplier * (Mathf.Pow(t, xExponent))) + xAdd;

        yEquation = (yMultiplier * (Mathf.Pow(t, yExponent))) + yAdd;

        if (_slider != null) 
        gameObject.transform.position = new Vector2(xEquation * 100, yEquation * 100);
    //}
        DrawCurve();
    //    //DrawPartialCurve(tDot);
    }

    private void DrawCurve()
    {
        //Debug.Log("DrawCurve() called!");
        for (int i = 0; i < numPoints; i++)
        {
            //if (i > numPoints / 2)
            //{
                //tt = (i * 4) / (float)((numPoints) - 1);
            //} else
            //{
                tt = (i * 4) / (float)((numPoints) - 1);
            //}

            positions[i] = new Vector3(((xMultiplier * (Mathf.Pow(tt, xExponent))) + xAdd) * 100, ((yMultiplier * (Mathf.Pow(tt, yExponent))) + yAdd) * 100, 5.0f);

            //positions[i] = CalculateBezierPoint(t, point0.position, point1.position, point2.position, point3.position);
            //TText.text = t.ToString();

        }
        lineRenderer.SetPositions(positions);

        for (int i = 0; i < numPoints; i++)
        {
            //if (i > numPoints / 2)
            //{
            //tt = (i * 4) / (float)((numPoints) - 1);
            //} else
            //{
            tt = (i * -4) / (float)((numPoints) - 1);
            //}

            positions[i] = new Vector3(((xMultiplier * (Mathf.Pow(tt, xExponent))) + xAdd) * 100, ((yMultiplier * (Mathf.Pow(tt, yExponent))) + yAdd) * 100, 5.0f);

            //positions[i] = CalculateBezierPoint(t, point0.position, point1.position, point2.position, point3.position);
            //TText.text = t.ToString();

        }

        //for (int i = 0; i < numPoints/2; i++)
        //{
        //    //if (i > numPoints / 2)
        //    //{
        //    //tt = (i * 4) / (float)((numPoints) - 1);
        //    //} else
        //    //{
        //    tt = (i * 4) / (float)((numPoints) - 1);
        //    //}

        //    positions[i] = new Vector3(((xMultiplier * (Mathf.Pow(tt, xExponent))) + xAdd) * 100, ((yMultiplier * (Mathf.Pow(tt, yExponent))) + yAdd) * 100, 5.0f);

        //    //positions[i] = CalculateBezierPoint(t, point0.position, point1.position, point2.position, point3.position);
        //    //TText.text = t.ToString();

        //}

        lineRenderer2.SetPositions(positions);
        //tDotPos.transform.position = CalculateBezierPoint(tDot, point0.position, point1.position, point2.position, point3.position);
    }

    //private void DrawPartialCurve(float tDot)
    //{
    //    //Debug.Log("DrawPartialCurve() called!");
    //    for (int i = 0; i < (int)tDot; i++)
    //    {
    //        t = i / (float)(numPoints - 1);

    //        //PartialPositions[i] = CalculateBezierPoint(t, point0.position, point1.position, point2.position, point3.position);
    //        //tDotPos.transform.position = CalculateBezierPoint(t, point0.position, point1.position, point2.position, point3.position);
    //        //TText.text = t.ToString();
    //    }
    //    //partialLineRenderer.SetPositions(PartialPositions);
    //}



    //private Vector3 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
    //{
    //    //Debug.Log("CalculateBezierPoint() called!");
    //    //return = (1-t)^3 p0 + 3(1-t)^2 tp1 + 3(1-t) t^2 p2 + t^3 p3

    //    return (Mathf.Pow((1 - t), 3) * p0) + (3 * Mathf.Pow((1 - t), 2) * t * p1) + ((3 * (1 - t)) * Mathf.Pow(t, 2) * p2) + (Mathf.Pow(t, 3) * p3);
    //}

}

    
