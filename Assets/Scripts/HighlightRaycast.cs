using UnityEngine;
public class HighlightRaycast : MonoBehaviour
{
public float distance = 5f;
public Color highlight = Color.yellow;
Renderer last;
Color lastColor;
void Update()
{
if (last) { last.material.color = lastColor; last = null; }
Ray ray = new Ray(Camera.main.transform.position,
Camera.main.transform.forward);
if (Physics.Raycast(ray, out RaycastHit hit, distance))
{
var r = hit.collider.GetComponent<Renderer>();
if (r)
{
last = r;
lastColor = r.material.color;
r.material.color = highlight;
}
}
}
}