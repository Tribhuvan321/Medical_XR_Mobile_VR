/*
 * ------------------------------------------------------------
 * Author: Boddepalli Trikaran Tribhuvansai
 * LinkedIn: https://www.linkedin.com/in/trikaran-tribhuvansai-boddepalli/
 * GitHub:   https://github.com/Tribhuvan321
 * ------------------------------------------------------------
 * Script Name: GazeManager.cs
 * Description:
 *     - Manages gaze-based selection interactions in VR (Google Cardboard).
 *     - Tracks how long the user is looking at an object and triggers an event when the dwell time completes.
 *     - Displays a circular UI progress indicator during gaze selection.
 * Usage:
 *     - Attach to a persistent GameObject (singleton pattern).
 *     - Subscribe to OnGazeSelection event to handle object activation.
 *     - Call StartGazeSelection() when gaze enters an interactable object.
 *     - Call CancelGazeSelection() when gaze exits the object.
 * Dependencies:
 *     - Requires a Canvas with a radial fill Image for the progress bar.
 * ------------------------------------------------------------
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class GazeManager : MonoBehaviour
{
    // Event triggered when the gaze dwell time is completed
    public event Action OnGazeSelection;

    // Singleton instance
    public static GazeManager Instance;

    private void Awake()
    {
        // Ensure only one instance exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    [Header("UI References")]
    [SerializeField] private GameObject gazeBarCanvas; // The canvas containing the gaze progress bar
    [SerializeField] private Image fillIndicator;      // Radial fill UI element

    [Header("Timing Settings")]
    [Tooltip("Time (in seconds) required to complete gaze selection")]
    [SerializeField] private float timeForSelection = 2.5f; // Default gaze time

    private float timeCounter;     // Tracks current gaze time
    private float timeProggres;    // Internal progress tracker
    private bool runTimer;         // Whether the gaze timer is active

    private void Start()
    {
        // Hide the progress bar initially
        gazeBarCanvas.SetActive(false);

        // Ensure fill starts empty
        fillIndicator.fillAmount = Normalise();
    }

    private void Update()
    {
        // If gaze selection is active, increment progress
        if (runTimer)
        {
            timeProggres += Time.deltaTime;
            AddValue(timeProggres);
        }
    }

    /// <summary>
    /// Sets the time needed for gaze selection dynamically.
    /// </summary>
    public void SetUpGaze(float timeForSelection)
    {
        this.timeForSelection = timeForSelection;
    }

    /// <summary>
    /// Starts the gaze selection process (shows UI and begins timer).
    /// </summary>
    public void StartGazeSelection()
    {
        gazeBarCanvas.SetActive(true);
        runTimer = true;
        timeProggres = 0;
    }

    /// <summary>
    /// Cancels the gaze selection process (hides UI and resets timer).
    /// </summary>
    public void CancelGazeSelection()
    {
        gazeBarCanvas.SetActive(false);
        runTimer = false;
        timeProggres = 0;
        timeCounter = 0;
    }

    /// <summary>
    /// Updates progress and checks if gaze selection is complete.
    /// </summary>
    private void AddValue(float val)
    {
        timeCounter = val;

        // If gaze time exceeds limit, trigger selection
        if (timeCounter >= timeForSelection)
        {
            timeCounter = 0;
            runTimer = false;
            OnGazeSelection?.Invoke();
        }

        // Update progress bar fill
        fillIndicator.fillAmount = Normalise();
    }

    /// <summary>
    /// Normalizes current gaze time to a 0–1 range for UI fill amount.
    /// </summary>
    private float Normalise()
    {
        return (float)timeCounter / timeForSelection;
    }
}
