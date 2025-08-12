/*
 * ------------------------------------------------------------
 * Author: Boddepalli Trikaran Tribhuvansai
 * LinkedIn: https://www.linkedin.com/in/trikaran-tribhuvansai-boddepalli/
 * GitHub:   https://github.com/Tribhuvan321
 * ------------------------------------------------------------
 * Script Name: NewCameraPointerManager.cs
 * Description:
 *     - Handles gaze-based and trigger-based object interaction for Google Cardboard VR.
 *     - Supports both UI (Canvas) and 3D world object interaction.
 *     - Manages pointer scaling, positioning, and gaze dwell timing via GazeManager.
 * Usage:
 *     - Attach this script to the Main Camera or XR Rig head.
 *     - Assign the "pointer" GameObject in the Inspector.
 *     - Ensure interactable 3D objects have the "Interactable" tag and implement:
 *           OnPointerEnter(), OnPointerExit(), OnPointerClick() methods.
 * Dependencies:
 *     - GazeManager.cs for gaze dwell timing.
 *     - Google.XR.Cardboard API for trigger press detection.
 *     - Unity UI EventSystem for UI raycasting.
 * ------------------------------------------------------------
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Google.XR.Cardboard;
using UnityEngine.UI;

public class NewCameraPointerManager : MonoBehaviour
{
    [SerializeField] private GameObject pointer;                // VR pointer object
    [SerializeField] private float maxDistancePointer = 4.5f;   // Default pointer distance when not gazing
    [Range(0, 1)] [SerializeField] private float disPointerObject = 0.95f; // Pointer offset factor toward hit point

    private const float _maxDistance = 10;                      // Max raycast distance
    private GameObject _gazedAtObject = null;                   // Currently gazed object
    private GameObject _previousGazedObject = null;              // Previously gazed object

    private readonly string interactableTag = "Interactable";    // Tag for interactable objects
    private float scaleSize = 0.025f;                            // Pointer scaling factor

    private void Start()
    {
        // Subscribe to gaze selection event from GazeManager
        GazeManager.Instance.OnGazeSelection += GazeSelection;
    }

    // Called when gaze dwell time completes
    private void GazeSelection()
    {
        ClickCurrentTarget();
    }

    public void Update()
    {
        bool hitUI = false;

        // --- UI Raycast ---
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = new Vector2(Screen.width / 2, Screen.height / 2) // Center of screen
        };

        List<RaycastResult> uiResults = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, uiResults);

        // Check for UI button hits
        foreach (var result in uiResults)
        {
            if (result.gameObject.GetComponent<Button>() != null)
            {
                hitUI = true;
                _gazedAtObject = result.gameObject;

                // Start gaze timer if new object
                if (_gazedAtObject != _previousGazedObject)
                {
                    _previousGazedObject = _gazedAtObject;
                    GazeManager.Instance.StartGazeSelection();
                }

                PointerOnGaze(_gazedAtObject.transform.position);

                // Trigger pressed: click immediately
                if (Api.IsTriggerPressed)
                    ClickCurrentTarget();

                return; // Skip 3D raycast if UI hit
            }
        }

        // --- 3D Object Raycast ---
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, _maxDistance))
        {
            GameObject hitObj = hit.transform.gameObject;

            if (hitObj.CompareTag(interactableTag))
            {
                // If new object is gazed at
                if (_gazedAtObject != hitObj)
                {
                    SafeSendMessage(_gazedAtObject, "OnPointerExit");
                    _gazedAtObject = hitObj;
                    SafeSendMessage(_gazedAtObject, "OnPointerEnter");

                    _previousGazedObject = hitObj;
                    GazeManager.Instance.StartGazeSelection();
                }

                PointerOnGaze(hit.point);

                // Trigger pressed: click immediately
                if (Api.IsTriggerPressed)
                    ClickCurrentTarget();
            }
            else
            {
                ClearGaze();
            }
        }
        else
        {
            ClearGaze();
        }
    }

    // Executes click event on current gazed object
    private void ClickCurrentTarget()
    {
        if (_gazedAtObject == null) return;

        // If UI button
        if (_gazedAtObject.GetComponent<Button>() != null)
        {
            ExecuteEvents.Execute(_gazedAtObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
        }
        // If 3D interactable
        else if (_gazedAtObject.CompareTag(interactableTag))
        {
            SafeSendMessage(_gazedAtObject, "OnPointerClick");
        }

        // Cancel gaze selection timer
        GazeManager.Instance.CancelGazeSelection();
    }

    // Adjusts pointer position and scale based on hit point
    private void PointerOnGaze(Vector3 hitPoint)
    {
        float scalefactor = scaleSize * Vector3.Distance(transform.position, hitPoint);
        pointer.transform.localScale = Vector3.one * scalefactor;
        pointer.transform.position = CalculatePointerPosition(transform.position, hitPoint, disPointerObject);
    }

    // Resets pointer to default state
    private void PointerOutGaze()
    {
        pointer.transform.localScale = Vector3.one * 0.1f;
        pointer.transform.parent.transform.localPosition = new Vector3(0, 0, maxDistancePointer);
        pointer.transform.parent.parent.transform.rotation = transform.rotation;
    }

    // Calculates a position between two points using t (0-1)
    private Vector3 CalculatePointerPosition(Vector3 p0, Vector3 p1, float t)
    {
        return new Vector3(
            p0.x + t * (p1.x - p0.x),
            p0.y + t * (p1.y - p0.y),
            p0.z + t * (p1.z - p0.z)
        );
    }

    // Clears current gaze target
    private void ClearGaze()
    {
        PointerOutGaze();
        SafeSendMessage(_gazedAtObject, "OnPointerExit");
        _gazedAtObject = null;
        _previousGazedObject = null;
        GazeManager.Instance.CancelGazeSelection();
    }

    // Safely sends a message to the target object (avoiding UI issues)
    private void SafeSendMessage(GameObject target, string methodName)
    {
        if (target == null) return;

        try
        {
            target.SendMessage(methodName, SendMessageOptions.DontRequireReceiver);
        }
        catch (System.Exception ex)
        {
            Debug.Log($"[Pointer] Ignored {methodName} call on {target.name} — likely UI element: {ex.Message}");
        }
    }
}
