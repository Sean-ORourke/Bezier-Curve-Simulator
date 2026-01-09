using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parametric_Line : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //xEquation = (xMultiplier * (Mathf.Pow(t, xExponent))) + xAdd;

        //yEquation = (yMultiplier * (Mathf.Pow(t, yExponent))) + yAdd;

        //gameObject.transform.position = new Vector2(xEquation * 100, yEquation * 100);
    }
    //    DrawCurve();



    //private void DrawCurve()
    //{
    //    //Debug.Log("DrawCurve() called!");
    //    for (int i = 0; i < numPoints; i++)
    //    {
    //        t = i / (float)(numPoints - 1);

    //        positions[i] = new Vector3 (xEquation * 100, yEquation * 100, 0.0f);

    //        //positions[i] = CalculateBezierPoint(t, point0.position, point1.position, point2.position, point3.position);
    //        //TText.text = t.ToString();

    //    }
    //    lineRenderer.SetPositions(positions);
    //    //tDotPos.transform.position = CalculateBezierPoint(tDot, point0.position, point1.position, point2.position, point3.position);
    //}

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
