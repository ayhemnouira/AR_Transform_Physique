using UnityEngine;
using System.Collections.Generic;
public class PinSetup : MonoBehaviour
{
public GameObject pinPrefab;
public float spacing = 0.22f;
private readonly List<GameObject> pins = new();
public void BuildTriangle(Vector3 origin, Quaternion rot)
{
Clear();
int[] row = {4,3,2,1};
for (int r = 0; r < row.Length; r++)
{
int count = row[r];
for (int c = 0; c < count; c++)
{
float x = (c - (count-1)/2f) * spacing;float z = r * spacing;
Vector3 pos = origin + rot * new Vector3(x, 0, z);
pins.Add(Instantiate(pinPrefab, pos, rot, transform));
}
}
}
public void Clear()
{
foreach (var p in pins) if (p) GameObject.Destroy(p);
pins.Clear();
}
}