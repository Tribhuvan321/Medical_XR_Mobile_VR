/*
 * ------------------------------------------------------------
 * Author: Boddepalli Trikaran Tribhuvansai
 * LinkedIn: https://www.linkedin.com/in/trikaran-tribhuvansai-boddepalli/
 * GitHub:   https://github.com/Tribhuvan321
 * ------------------------------------------------------------
 * Script Name: SceneLoader.cs
 * Description:
 *     - Handles scene loading with fade-in and fade-out effects.
 *     - Uses a CanvasGroup for smooth alpha transitions.
 *     - Supports quitting the application (with Unity Editor compatibility).
 * Usage:
 *     - Attach to a persistent GameObject in your scene (e.g., UIManager or Loader).
 *     - Assign a CanvasGroup that covers the entire screen in the Inspector.
 *     - Call LoadSceneWithFade(sceneName) to transition scenes with fade effect.
 * Dependencies:
 *     - Requires a CanvasGroup UI element for fading visuals.
 * ------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    [Header("Fade Settings")]
    [Tooltip("CanvasGroup used to fade in/out between scenes.")]
    public CanvasGroup fadeCanvasGroup;

    [Tooltip("Duration in seconds for fade-in and fade-out effects.")]
    public float fadeDuration = 1f;

    private void Start()
    {
        // Ensure the fade starts with the canvas fully visible (alpha = 1)
        // and then smoothly fades into the scene.
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 1;
            StartCoroutine(FadeIn());
        }
    }

    /// <summary>
    /// Loads a new scene with a fade-out transition.
    /// </summary>
    /// <param name="sceneName">The name of the target scene to load.</param>
    public void LoadSceneWithFade(string sceneName)
    {
        // Ensure the object is active before starting coroutine
        if (!gameObject.activeInHierarchy)
            gameObject.SetActive(true);

        StartCoroutine(FadeAndLoad(sceneName));
    }

    /// <summary>
    /// Quits the application. Also stops play mode in the Unity Editor.
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    /// <summary>
    /// Handles the fade-in effect at the start of the scene.
    /// </summary>
    private IEnumerator FadeIn()
    {
        float t = fadeDuration;
        while (t > 0)
        {
            t -= Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }
    }

    /// <summary>
    /// Fades out the current scene and loads the new one.
    /// </summary>
    /// <param name="sceneName">The name of the target scene.</param>
    private IEnumerator FadeAndLoad(string sceneName)
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }
}
