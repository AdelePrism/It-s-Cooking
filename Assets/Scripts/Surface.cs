using UnityEngine;
using Unity.Collections;

using System.Collections.Generic;

public class Surface : MonoBehaviour
{
    [SerializeField] Vector3 PointA = Vector3.zero;
    [SerializeField] Vector3 PointB = Vector3.zero;
    
    List<content> Contents = new List<content>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    Color GizmoBlue = new Color (0, 0, 1, 0.5f);
    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position + PointA, 0.01f);

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(transform.position + PointB, 0.01f);

        Vector3 PointC = new Vector3(PointA.x, PointA.y, PointB.z);
        Vector3 PointD = new Vector3(PointB.x, PointA.y, PointA.z);

        Gizmos.color = GizmoBlue;
        Gizmos.DrawLine(PointA, PointC);
        Gizmos.DrawLine(PointC, PointB);
        Gizmos.DrawLine(PointB, PointD);
        Gizmos.DrawLine(PointD, PointA);
        Gizmos.DrawLine(PointA, PointB);
        Gizmos.DrawLine(PointC, PointD);


    }

    public class content {
        Moveable moveable;
        Vector2 position;
    }
}
