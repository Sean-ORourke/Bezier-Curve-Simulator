using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Bezier : MonoBehaviour
{
    private float tDot = 0.69f;
    public GameObject tDotPos;

    [SerializeField] private Slider _slider;
    [SerializeField] private TextMeshProUGUI _sliderText;

    

    public float t = 0.69f;

    public Text p0xText, p0yText, p1xText, p1yText, p2xText, p2yText, p3xText, p3yText;
    public Text te0, te1, te2, te3, te4, te5, te6, te7, te8, te9, te10, te11;
    public Text TText;

    public LineRenderer lineRenderer;
    public LineRenderer partialLineRenderer;
    public Transform point0, point1, point2, point3;

    private int numPoints = 25;
    private Vector3[] positions = new Vector3[25];
    private Vector3[] PartialPositions = new Vector3[25];

    private float startTvalue = 0.69f;

    // Start is called before the first frame update
    void Start()
    {
        //tDotPos = tDotPos;
        lineRenderer.positionCount = numPoints;
        DrawCurve();

        te0.text = startTvalue.ToString("0.00");
        te1.text = startTvalue.ToString("0.00");
        te2.text = startTvalue.ToString("0.00");
        te3.text = startTvalue.ToString("0.00");
        te4.text = startTvalue.ToString("0.00");
        te5.text = startTvalue.ToString("0.00");
        te6.text = startTvalue.ToString("0.00");
        te7.text = startTvalue.ToString("0.00");
        te8.text = startTvalue.ToString("0.00");
        te9.text = startTvalue.ToString("0.00");
        te10.text = startTvalue.ToString("0.00");
        te11.text = startTvalue.ToString("0.00");

        _slider.onValueChanged.AddListener((v) =>
        {
            _sliderText.text = v.ToString("0.00");
            te0.text = v.ToString("0.00");
            te1.text = v.ToString("0.00");
            te2.text = v.ToString("0.00");
            te3.text = v.ToString("0.00");
            te4.text = v.ToString("0.00");
            te5.text = v.ToString("0.00");
            te6.text = v.ToString("0.00");
            te7.text = v.ToString("0.00");
            te8.text = v.ToString("0.00");
            te9.text = v.ToString("0.00");
            te10.text = v.ToString("0.00");
            te11.text = v.ToString("0.00");
            //t = v;
            tDot = v;
            //DrawPartialCurve(tDot);
        });

        


    }

    // Update is called once per frame
    void Update()
    {
        if (gameObject.tag == "mainShowcase")
        {
            p0xText.text = point0.position.x.ToString("0");
            p0yText.text = point0.position.y.ToString("0");
            p1xText.text = point1.position.x.ToString("0");
            p1yText.text = point1.position.y.ToString("0");
            p2xText.text = point2.position.x.ToString("0");
            p2yText.text = point2.position.y.ToString("0");
            p3xText.text = point3.position.x.ToString("0");
            p3yText.text = point3.position.y.ToString("0");
        }


        DrawCurve();
        //DrawPartialCurve(tDot);
    }

    private void DrawCurve()
    {
        //Debug.Log("DrawCurve() called!");
        for (int i = 0; i < numPoints; i++)
        {
            t = i / (float)(numPoints -1);
            
            positions[i] = CalculateBezierPoint(t, point0.position, point1.position, point2.position, point3.position);
            TText.text = t.ToString();
            
        }
        lineRenderer.SetPositions(positions);
        tDotPos.transform.position = CalculateBezierPoint(tDot, point0.position, point1.position, point2.position, point3.position);
    }

    private void DrawPartialCurve(float tDot)
    {
        //Debug.Log("DrawPartialCurve() called!");
        for (int i = 0; i < (int)tDot; i++)
        {
            t = i / (float)(numPoints - 1);

            PartialPositions[i] = CalculateBezierPoint(t, point0.position, point1.position, point2.position, point3.position);
            tDotPos.transform.position = CalculateBezierPoint(t, point0.position, point1.position, point2.position, point3.position);
            TText.text = t.ToString();
        }
        partialLineRenderer.SetPositions(PartialPositions);
    }

    private Vector3 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
    {
        //Debug.Log("CalculateBezierPoint() called!");
        //return = (1-t)^3 p0 + 3(1-t)^2 tp1 + 3(1-t) t^2 p2 + t^3 p3

        return (Mathf.Pow((1-t), 3)*p0) + (3 * Mathf.Pow((1-t), 2) * t * p1) + ((3 *(1-t)) * Mathf.Pow(t, 2) * p2 ) + (Mathf.Pow(t, 3) * p3);
    }

}
