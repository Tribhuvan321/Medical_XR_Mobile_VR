/*
 * ------------------------------------------------------------
 * Author: Boddepalli Trikaran Tribhuvansai
 * LinkedIn: https://www.linkedin.com/in/trikaran-tribhuvansai-boddepalli/
 * GitHub:   https://github.com/Tribhuvan321
 * ------------------------------------------------------------
 * Script Name: OrganInteractor.cs
 * Description:
 *     - Handles interaction logic for a specific organ in the anatomy scene.
 *     - Manages highlighting on gaze and triggers actions when the organ is selected.
 *     - Integrates with both the anatomy info display and quiz answering systems.
 * Usage:
 *     - Attach this script to each organ GameObject in the anatomy scene.
 *     - Assign its OrganData ScriptableObject and corresponding OrganAnimationController.
 *     - Optionally assign an Outline component for highlighting.
 * Dependencies:
 *     - OrganData.cs for organ metadata and quiz data.
 *     - OrganAnimationController.cs for organ open/close animations.
 *     - UIManager.cs for displaying organ information.
 *     - QuizManager.cs for handling quiz answer validation.
 * ------------------------------------------------------------
 */

using UnityEngine;

public class OrganInteractor : MonoBehaviour
{
    [Header("Organ Data")]
    [Tooltip("ScriptableObject holding the name, description, audio, and quiz data for this organ.")]
    public OrganData organData;

    [Header("Animation Controller")]
    [Tooltip("Reference to the animation controller for this organ.")]
    public OrganAnimationController animationController;

    [Header("Highlight Settings")]
    [Tooltip("Outline component for highlighting the organ when gazed at.")]
    public Outline outline;

    private void Start()
    {
        // Ensure organ starts without highlight
        if (outline != null)
            outline.enabled = false;
    }

    /// <summary>
    /// Called when the gaze pointer enters this organ's collider.
    /// Enables outline highlighting if available.
    /// </summary>
    public void OnPointerEnter()
    {
        if (outline != null)
            outline.enabled = true;
    }

    /// <summary>
    /// Called when the gaze pointer exits this organ's collider.
    /// Disables outline highlighting if available.
    /// </summary>
    public void OnPointerExit()
    {
        if (outline != null)
            outline.enabled = false;
    }

    /// <summary>
    /// Called when the organ is clicked via gaze dwell or trigger press.
    /// - If a quiz is active, sends organ name as an answer.
    /// - Otherwise, opens the organ's info panel.
    /// </summary>
    public void OnPointerClick()
    {
        if (QuizManager.Instance != null && QuizManager.Instance.IsQuizActive())
        {
            // Quiz mode: check if this organ is the correct answer
            QuizManager.Instance.CheckAnswer(organData.organName);
        }
        else
        {
            // Exploration mode: toggle the info panel for this organ
            UIManager.Instance.ToggleInfo(organData, animationController);
        }
    }
}
