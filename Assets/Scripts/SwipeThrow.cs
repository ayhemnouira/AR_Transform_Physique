using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
[RequireComponent(typeof(ARRaycastManager))]
public class SwipeThrow : MonoBehaviour
{
[Header("Prefab de la balle")]
public GameObject ballPrefab;
[Header("Paramètres de lancer")]
public float forceMultiplier = 8f;
private ARRaycastManager raycastManager;
private Vector2 startPos;
private static readonly List<ARRaycastHit> hits = new();
void Awake() => raycastManager = GetComponent<ARRaycastManager>();
void Update()
{
if (Input.touchCount == 0) return;
var t = Input.GetTouch(0);
if (t.phase == TouchPhase.Began) startPos = t.position;
if (t.phase == TouchPhase.Ended)
{
Vector2 swipe = t.position - startPos;
if (swipe.magnitude < 30f) return;if (raycastManager.Raycast(startPos, hits, TrackableType.PlaneWithinPolygon))
{
Pose pose = hits[0].pose;
var ball = Instantiate(ballPrefab, pose.position + Vector3.up * 0.1f,
Quaternion.identity);
var rb = ball.GetComponent<Rigidbody>();
Vector3 forward = Camera.main.transform.forward;
forward.y = 0; forward.Normalize();
Vector3 lateral = Camera.main.transform.right * (swipe.x / Screen.width);
Vector3 v0 = (forward + lateral).normalized * (swipe.magnitude / Screen.dpi) *
forceMultiplier;
rb.AddForce(v0, ForceMode.VelocityChange);
}
}
}
}