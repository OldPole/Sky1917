using UnityEngine;
[RequireComponent(typeof(Camera))]
public class FlightCamera:MonoBehaviour
{
    void LateUpdate(){var c=GetComponent<Camera>();c.orthographicSize=Mathf.Max(9,16/Mathf.Max(.1f,c.aspect));}
}
