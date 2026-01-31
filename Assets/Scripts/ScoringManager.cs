using UnityEngine;
using UnityEngine.UI;
public class ScoringManager : MonoBehaviour
{
public Text scoreText;
public Transform pinsParent;
[Header("Seuils de chute")]
public float fallenAngle = 60f;
public float fallenY = -0.05f;
void Update()
{
if (!scoreText || !pinsParent) return;
int fallen = 0;
foreach (Transform t in pinsParent)
{
if (!t) continue;
float tilt = Vector3.Angle(t.up, Vector3.up);
if (tilt > fallenAngle || t.position.y < fallenY) fallen++;
}
scoreText.text = $"Score: {fallen}";
}
}