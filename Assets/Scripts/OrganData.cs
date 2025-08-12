/*
 * ------------------------------------------------------------
 * Author: Boddepalli Trikaran Tribhuvansai
 * LinkedIn: https://www.linkedin.com/in/trikaran-tribhuvansai-boddepolli/
 * GitHub:   https://github.com/Tribhuvan321
 * ------------------------------------------------------------
 * Script Name: OrganData.cs
 * Description:
 *     - Stores metadata and quiz data for a specific organ in the Medical XR project.
 *     - Created as a ScriptableObject to allow easy data management from Unity's Inspector.
 * Usage:
 *     - Create new instances via: Assets -> Create -> MedicalXR -> Organ Data
 *     - Assign organ name, description, audio clip, and quiz questions in Inspector.
 * Dependencies:
 *     - Referenced by UIManager, OrganInteractor, and QuizManager for displaying info and running quizzes.
 * ------------------------------------------------------------
 */

using UnityEngine;

[CreateAssetMenu(fileName = "NewOrganData", menuName = "MedicalXR/Organ Data")]
public class OrganData : ScriptableObject
{
    /// <summary>
    /// Display name of the organ (example: "Heart")
    /// </summary>
    public string organName;

    /// <summary>
    /// Detailed description of the organ's anatomy and function.
    /// Appears in the info panel in the VR app.
    /// </summary>
    [TextArea]
    public string description;

    /// <summary>
    /// Audio narration describing the organ (optional).
    /// Played when the organ info panel is opened.
    /// </summary>
    public AudioClip audioClip;

    // Uncomment if an organ image is to be displayed in future updates.
    // public Sprite organImage;

    /// <summary>
    /// Represents a single quiz question for the organ.
    /// </summary>
    [System.Serializable]
    public class QuizQuestion
    {
        /// <summary>
        /// The question text shown to the user.
        /// </summary>
        [TextArea]
        public string question;

        /// <summary>
        /// Possible answer options for the question (multiple choice).
        /// </summary>
        public string[] options;

        /// <summary>
        /// Index in 'options' array for the correct answer.
        /// </summary>
        public int correctIndex;

        /// <summary>
        /// If true, the question requires selecting the correct organ in 3D space.
        /// If false, it will be a multiple-choice question.
        /// </summary>
        public bool isOrganSelection;
    }

    /// <summary>
    /// List of quiz questions for this organ.
    /// Default size is set to 3 but can be modified in the Inspector.
    /// </summary>
    public QuizQuestion[] quizQuestions = new QuizQuestion[3];
}
