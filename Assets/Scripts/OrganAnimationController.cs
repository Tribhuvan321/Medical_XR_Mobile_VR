/*
 * ------------------------------------------------------------
 * Author: Boddepalli Trikaran Tribhuvansai
 * LinkedIn: https://www.linkedin.com/in/trikaran-tribhuvansai-boddepalli/
 * GitHub:   https://github.com/Tribhuvan321
 * ------------------------------------------------------------
 * Script Name: OrganAnimationController.cs
 * Description:
 *     - Handles open/close animations for an organ in the anatomy scene.
 *     - Controls visibility of UI rotation buttons for the organ.
 *     - Integrates with ModelRotator to perform organ-specific rotations.
 *     - Resets organ rotation smoothly upon closing.
 * Usage:
 *     - Attach to each organ GameObject that has an Animator.
 *     - Assign Animator, UI rotation buttons, and organ Transform in the Inspector.
 *     - Ensure organName matches the case-insensitive name expected in ModelRotator.
 * Dependencies:
 *     - ModelRotator.cs for rotation functions.
 *     - Animator component with "Open" and "Close" triggers set up in Animator Controller.
 * ------------------------------------------------------------
 */

using UnityEngine;

public class OrganAnimationController : MonoBehaviour
{
    [Header("Animation & UI References")]
    [Tooltip("Animator controlling this organ's open/close animation.")]
    public Animator animator;

    [Tooltip("UI buttons for rotating this organ.")]
    public GameObject[] rotateButtons;

    [Tooltip("The display name for this organ (e.g., 'Liver', 'Heart', 'Skeleton').")]
    public string organName;

    [Tooltip("The Transform of the organ model to rotate.")]
    public Transform organModel;

    [Header("Rotation Reset Settings")]
    [Tooltip("Time in seconds to reset rotation when closing.")]
    public float resetRotationDuration = 0.5f;

    // --- Private state variables ---
    private bool isOpen = false;                     // Tracks if organ is currently open
    private ModelRotator modelRotator;               // Reference to rotation manager
    private Quaternion originalRotation;             // Initial rotation for reset
    private Coroutine resetRotationCoroutine;        // Reference to rotation reset coroutine

    private void Start()
    {
        // Hide rotation buttons at start
        SetRotateButtonsVisible(false);

        // Find ModelRotator in scene
        modelRotator = FindObjectOfType<ModelRotator>();

        // Store starting rotation for reset
        if (organModel != null)
            originalRotation = organModel.rotation;
    }

    /// <summary>
    /// Plays the open animation and enables rotation buttons.
    /// </summary>
    public void PlayOpen()
    {
        if (animator != null)
        {
            animator.SetTrigger("Open");
            isOpen = true;
            SetRotateButtonsVisible(true);
        }
    }

    /// <summary>
    /// Plays the close animation, disables rotation buttons, and resets rotation smoothly.
    /// </summary>
    public void PlayClose()
    {
        if (animator != null)
        {
            animator.SetTrigger("Close");
            isOpen = false;
            SetRotateButtonsVisible(false);
        }

        // Reset organ rotation smoothly
        if (organModel != null)
        {
            if (resetRotationCoroutine != null)
                StopCoroutine(resetRotationCoroutine);

            resetRotationCoroutine = StartCoroutine(ResetRotationSmoothly());
        }
    }

    /// <summary>
    /// Returns whether the organ is currently in the open state.
    /// </summary>
    public bool IsOpen()
    {
        return isOpen;
    }

    /// <summary>
    /// Shows or hides rotation buttons for this organ.
    /// </summary>
    private void SetRotateButtonsVisible(bool visible)
    {
        if (rotateButtons != null)
        {
            foreach (var btn in rotateButtons)
            {
                if (btn != null)
                    btn.SetActive(visible);
            }
        }
    }

    /// <summary>
    /// Triggers the appropriate rotation method from ModelRotator based on organName.
    /// </summary>
    public void RotateOrgan()
    {
        if (modelRotator == null) return;

        switch (organName.ToLower())
        {
            case "skeleton":
                modelRotator.RotateSkeleton180();
                break;
            case "liver":
                modelRotator.RotateLiver90();
                break;
            case "heart":
                modelRotator.RotateHeart90();
                break;
            case "lung":
                modelRotator.RotateLung90();
                break;
            case "stomach":
                modelRotator.RotateStomach90();
                break;
            case "kidney":
                modelRotator.RotateKidney90();
                break;
            default:
                Debug.LogWarning($"No rotation function for organ: {organName}");
                break;
        }
    }

    /// <summary>
    /// Smoothly interpolates organ rotation back to its original state.
    /// </summary>
    private System.Collections.IEnumerator ResetRotationSmoothly()
    {
        Quaternion startRotation = organModel.rotation;
        float elapsed = 0f;

        while (elapsed < resetRotationDuration)
        {
            elapsed += Time.deltaTime;
            organModel.rotation = Quaternion.Slerp(startRotation, originalRotation, elapsed / resetRotationDuration);
            yield return null;
        }

        organModel.rotation = originalRotation;
    }
}
