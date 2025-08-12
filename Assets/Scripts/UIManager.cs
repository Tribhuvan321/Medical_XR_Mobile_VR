/*
 * ------------------------------------------------------------
 * Author: Boddepalli Trikaran Tribhuvansai
 * LinkedIn: https://www.linkedin.com/in/trikaran-tribhuvansai-boddepalli/
 * GitHub:   https://github.com/Tribhuvan321
 * ------------------------------------------------------------
 * Script Name: UIManager.cs
 * Description:
 *     - Centralized UI controller for displaying and managing organ information in the VR anatomy app.
 *     - Handles opening/closing of the Info Panel, playing/stopping organ audio narration,
 *       and triggering quizzes for selected organs.
 * Usage:
 *     - Attach this script to a persistent UI GameObject in the main anatomy scene.
 *     - Assign references for the Info Panel UI, title/description TMP_Text fields, and AudioSource.
 *     - Other scripts (e.g., OrganInteractor) call ToggleInfo() to show/hide organ details.
 * Dependencies:
 *     - OrganData.cs for organ metadata.
 *     - OrganAnimationController.cs for opening/closing animations.
 *     - QuizManager.cs for initiating quizzes.
 * ------------------------------------------------------------
 */

using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance; // Singleton instance for global access

    [Header("Info Panel Elements")]
    public GameObject infoPanel;          // UI panel displaying organ info
    public TMP_Text titleText;            // Organ name text
    public TMP_Text descriptionText;      // Organ description text
    public AudioSource audioSource;       // Audio source for narration

    private bool isPanelOpen = false;     // Tracks panel visibility
    public OrganData currentOrgan = null; // Currently selected organ's data
    private OrganAnimationController currentOrganAnimation = null; // Animation controller for selected organ

    private void Awake()
    {
        // Implement Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Ensure info panel is initially hidden
        if (infoPanel != null) infoPanel.SetActive(false);

        // Prevent audio from playing automatically
        if (audioSource != null) audioSource.playOnAwake = false;
    }

    /// <summary>
    /// Toggles the display of an organ's information panel.
    /// </summary>
    /// <param name="organ">Organ data to display.</param>
    /// <param name="organAnimation">Animation controller for the organ.</param>
    public void ToggleInfo(OrganData organ, OrganAnimationController organAnimation)
    {
        if (organ == null) return;

        // Show new organ info if panel is closed or organ is different
        if (!isPanelOpen || currentOrgan != organ)
        {
            // Close previously opened organ if different
            if (currentOrganAnimation != null && currentOrganAnimation != organAnimation)
                currentOrganAnimation.PlayClose();

            currentOrgan = organ;
            currentOrganAnimation = organAnimation;

            ShowInfo(organ);
            currentOrganAnimation?.PlayOpen();
        }
        else
        {
            // Same organ clicked -> close panel
            CloseInfo();
        }
    }

    /// <summary>
    /// Displays the selected organ's name, description, and narration.
    /// </summary>
    private void ShowInfo(OrganData organ)
    {
        // Set UI text fields
        if (titleText != null) titleText.text = organ.organName;
        if (descriptionText != null) descriptionText.text = organ.description;

        // Play narration if available
        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.clip = organ.audioClip;
            if (organ.audioClip != null) audioSource.Play();
        }

        // Show panel
        if (infoPanel != null) infoPanel.SetActive(true);
        isPanelOpen = true;
    }

    /// <summary>
    /// Closes the information panel, stops audio, and resets variables.
    /// </summary>
    public void CloseInfo()
    {
        if (currentOrganAnimation != null)
            currentOrganAnimation.PlayClose();

        if (audioSource != null) audioSource.Stop();
        if (infoPanel != null) infoPanel.SetActive(false);

        isPanelOpen = false;
        currentOrgan = null;
        currentOrganAnimation = null;
    }

    /// <summary>
    /// Starts the quiz for the currently selected organ.
    /// </summary>
    public void OnTakeQuizButton()
    {
        if (currentOrgan == null)
        {
            Debug.LogWarning("UIManager: No current organ selected for quiz.");
            return;
        }
        if (currentOrgan.quizQuestions == null || currentOrgan.quizQuestions.Length == 0)
        {
            Debug.LogWarning($"UIManager: {currentOrgan.organName} has no quiz questions set.");
            return;
        }

        OrganData organToQuiz = currentOrgan;
        CloseInfo();

        // Launch quiz via QuizManager
        if (QuizManager.Instance != null)
            QuizManager.Instance.StartOrganQuiz(organToQuiz);
        else
            Debug.LogWarning("UIManager: QuizManager not found in scene.");
    }

    /// <summary>
    /// Replays the narration audio for the currently selected organ.
    /// </summary>
    public void ReplayAudio()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Stop();
            audioSource.Play();
        }
    }
}
