using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
[RequireComponent(typeof(ARRaycastManager))]
public class ARTapToPlace : MonoBehaviour
{
[Header("Prefab à placer")]
public GameObject placedPrefab;
private ARRaycastManager raycastManager;
private static readonly List<ARRaycastHit> hits = new();
void Awake() => raycastManager = GetComponent<ARRaycastManager>();
void Update()
{
if (Input.touchCount == 0) return;
var touch = Input.GetTouch(0);
if (touch.phase != TouchPhase.Began) return;
if (raycastManager.Raycast(touch.position, hits,
TrackableType.PlaneWithinPolygon))
{
Pose pose = hits[0].pose;
Instantiate(placedPrefab, pose.position, pose.rotation);}
}
}