using UnityEngine;

public class TouchManipulation : MonoBehaviour
{
    [Header("Vitesses de manipulation")]
    [Range(0.001f, 0.02f)] public float dragSpeed = 0.005f;
    [Range(10f, 200f)] public float rotateSpeed = 90f;
    
    [Header("Bornes d'échelle")]
    [Range(0.05f, 1f)] public float minScale = 0.05f;
    [Range(0.05f, 1f)] public float maxScale = 0.5f;
    
    private Camera cam;
    
    void Start() => cam = Camera.main;
    
    void Update()
    {
        if (Input.touchCount == 1)
        {
            var t0 = Input.GetTouch(0);
            if (t0.phase == TouchPhase.Moved)
            {
                Vector3 right = cam.transform.right;
                Vector3 forward = Vector3.Cross(right, Vector3.up).normalized;
                Vector3 delta = (right * t0.deltaPosition.x + forward * t0.deltaPosition.y) * dragSpeed;
                transform.position += delta; // World space
            }
        }
        else if (Input.touchCount == 2)
        {
            var touch0 = Input.GetTouch(0);
            var touch1 = Input.GetTouch(1);
            
            // Scale (pinch)
            float prevMag = (touch0.position - touch0.deltaPosition - (touch1.position - touch1.deltaPosition)).magnitude;
            float curMag = (touch0.position - touch1.position).magnitude;
            float diff = (curMag - prevMag) / Screen.dpi;
            float target = Mathf.Clamp(transform.localScale.x + diff, minScale, maxScale);
            transform.localScale = Vector3.one * target;
            
            // Rotate (twist autour de Y local)
            float prevAngle = Vector2.SignedAngle(touch1.position - touch1.deltaPosition - (touch0.position - touch0.deltaPosition), Vector2.right);
            float curAngle = Vector2.SignedAngle(touch1.position - touch0.position, Vector2.right);
            float dAngle = Mathf.DeltaAngle(prevAngle, curAngle);
            transform.Rotate(Vector3.up, dAngle * (rotateSpeed / 90f), Space.Self);
        }
    }
}