/*
 * ------------------------------------------------------------
 * Author: Boddepalli Trikaran Tribhuvansai
 * LinkedIn: https://www.linkedin.com/in/trikaran-tribhuvansai-boddepolli/
 * GitHub:   https://github.com/Tribhuvan321
 * ------------------------------------------------------------
 * Script Name: QuizManager.cs
 * Description:
 *     - Handles quiz logic for both organ-specific and cumulative quizzes.
 *     - Supports two quiz formats:
 *          1) Multiple-choice questions
 *          2) 3D organ selection questions
 *     - Tracks score, manages UI updates, and provides instant feedback.
 * Usage:
 *     - Attach to a GameObject in the scene.
 *     - Assign all UI references and list of OrganData ScriptableObjects.
 *     - Call StartOrganQuiz() or StartCumulativeQuiz() to begin.
 *     - CheckAnswer() methods are called either by UI buttons or from organ interactions.
 * Dependencies:
 *     - Requires OrganData ScriptableObjects for quiz content.
 *     - Needs TMP_Text components for question/feedback display.
 * ------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance;

    [Header("Quiz UI")]
    public GameObject quizPanel;              // Main quiz UI panel
    public TMP_Text questionText;             // Displays the current question
    public TMP_Text feedbackText;             // Displays feedback ("Correct!" or "Try again")
    public Transform optionsContainer;        // Parent for dynamically created answer buttons
    public Button optionButtonPrefab;         // Prefab for multiple-choice answer buttons

    [Header("Data References")]
    public List<OrganData> allOrgans;         // All ScriptableObjects containing organ data & quizzes

    private List<OrganData.QuizQuestion> currentQuestions; // Active quiz's question list
    private int currentIndex;                 // Index of current question
    private int score;                         // Player's score
    private bool quizActive;                   // Whether a quiz is currently active

    private void Awake()
    {
        // Ensure singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }

        // Hide quiz panel at start
        if (quizPanel != null)
            quizPanel.SetActive(false);
    }

    // -------------------------
    // START ORGAN QUIZ
    // -------------------------
    public void StartOrganQuiz(OrganData organ)
    {
        // Validate organ and its quiz data
        if (organ == null)
        {
            Debug.LogError("StartOrganQuiz ERROR: organ parameter is NULL");
            return;
        }
        if (organ.quizQuestions == null)
        {
            Debug.LogError($"StartOrganQuiz ERROR: quizQuestions array in {organ.organName} is NULL");
            return;
        }
        if (organ.quizQuestions.Length == 0)
        {
            Debug.LogError($"StartOrganQuiz ERROR: quizQuestions array in {organ.organName} is EMPTY");
            return;
        }

        quizActive = true;
        score = 0;
        currentIndex = 0;

        // Load organ's questions
        currentQuestions = new List<OrganData.QuizQuestion>(organ.quizQuestions);

        // Show first question
        quizPanel.SetActive(true);
        ShowQuestion();
    }

    // -------------------------
    // START CUMULATIVE QUIZ
    // -------------------------
    public void StartCumulativeQuiz()
    {
        quizActive = true;
        score = 0;
        currentIndex = 0;

        // Collect all multiple-choice questions from all organs
        currentQuestions = new List<OrganData.QuizQuestion>();
        foreach (var organ in allOrgans)
        {
            foreach (var q in organ.quizQuestions)
            {
                if (!q.isOrganSelection) // Exclude 3D selection type
                    currentQuestions.Add(q);
            }
        }

        // Shuffle questions
        for (int i = 0; i < currentQuestions.Count; i++)
        {
            var temp = currentQuestions[i];
            int rand = Random.Range(i, currentQuestions.Count);
            currentQuestions[i] = currentQuestions[rand];
            currentQuestions[rand] = temp;
        }

        // Show first question
        quizPanel.SetActive(true);
        ShowQuestion();
    }

    // -------------------------
    // DISPLAY CURRENT QUESTION
    // -------------------------
    private void ShowQuestion()
    {
        feedbackText.text = ""; // Clear old feedback
        var q = currentQuestions[currentIndex];
        questionText.text = q.question;

        // Clear old answer buttons
        foreach (Transform child in optionsContainer)
            Destroy(child.gameObject);

        if (q.isOrganSelection)
        {
            // No buttons needed — player answers by clicking organ in 3D
        }
        else
        {
            // Create buttons for each answer option
            for (int i = 0; i < q.options.Length; i++)
            {
                int index = i; // Local copy for lambda
                Button btn = Instantiate(optionButtonPrefab, optionsContainer);
                btn.GetComponentInChildren<TMP_Text>().text = q.options[i];
                btn.onClick.AddListener(() => CheckAnswer(index));
            }
        }
    }

    // -------------------------
    // CHECK MULTIPLE CHOICE ANSWER
    // -------------------------
    public void CheckAnswer(int selectedIndex)
    {
        var q = currentQuestions[currentIndex];
        bool correct = selectedIndex == q.correctIndex;
        feedbackText.text = correct ? "Correct!" : "Try again";

        if (correct)
        {
            score++;
            Invoke(nameof(NextQuestion), 2f); // Wait 2 seconds before next question
        }
        // If incorrect, player can try again
    }

    // -------------------------
    // CHECK ORGAN SELECTION ANSWER (3D)
    // -------------------------
    public void CheckAnswer(string organName)
    {
        var q = currentQuestions[currentIndex];
        bool correct = q.isOrganSelection && organName == q.options[q.correctIndex];
        feedbackText.text = correct ? "Correct!" : "Try again";

        if (correct)
        {
            score++;
            Invoke(nameof(NextQuestion), 2f);
        }
        // If incorrect, player can try again
    }

    // -------------------------
    // PROCEED TO NEXT QUESTION
    // -------------------------
    private void NextQuestion()
    {
        currentIndex++;
        if (currentIndex < currentQuestions.Count)
            ShowQuestion();
        else
            EndQuiz();
    }

    // -------------------------
    // QUIZ COMPLETE
    // -------------------------
    private void EndQuiz()
    {
        quizActive = false;
        questionText.text = $"Quiz Complete!\nScore: {score}/{currentQuestions.Count}";
        feedbackText.text = "";
        Invoke(nameof(CloseQuizPanel), 4f); // Close panel after 4 seconds
    }

    // -------------------------
    // CLOSE QUIZ PANEL
    // -------------------------
    private void CloseQuizPanel()
    {
        if (quizPanel != null)
            quizPanel.SetActive(false);
    }

    // Force-close quiz instantly (no feedback/score shown)
    public void ForceCloseQuiz()
    {
        quizActive = false;
        if (quizPanel != null)
            quizPanel.SetActive(false);
    }

    // Check if a quiz is active
    public bool IsQuizActive() => quizActive;
}
