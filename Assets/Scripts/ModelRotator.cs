/*
 * ------------------------------------------------------------
 * Author: Boddepalli Trikaran Tribhuvansai
 * LinkedIn: https://www.linkedin.com/in/trikaran-tribhuvansai-boddepalli/
 * GitHub:   https://github.com/Tribhuvan321
 * ------------------------------------------------------------
 * Script Name: ModelRotator.cs
 * Description:
 *     - Handles smooth rotation animations for the skeleton and individual organs.
 *     - Provides dedicated public methods for rotating each organ or skeleton.
 *     - Ensures only one rotation is performed at a time to prevent overlapping animations.
 * Usage:
 *     - Attach this script to a central GameObject in the anatomy scene (e.g., "RotationManager").
 *     - Assign references to the skeleton and each organ Transform in the Inspector.
 *     - Rotation is triggered via methods called from OrganAnimationController.
 * Dependencies:
 *     - OrganAnimationController.cs to call rotation functions based on organName.
 * ------------------------------------------------------------
 */

using UnityEngine;

public class ModelRotator : MonoBehaviour
{
    [Header("Skeleton Reference")]
    [Tooltip("The Transform reference for the skeleton model.")]
    public Transform skeletonModel;
    [Tooltip("Rotation duration in seconds for skeleton rotation.")]
    public float skeletonRotationDuration = 0.5f;

    [Header("Organ References")]
    [Tooltip("Transform for Liver model.")]
    public Transform liverModel;
    [Tooltip("Transform for Heart model.")]
    public Transform heartModel;
    [Tooltip("Transform for Lung model.")]
    public Transform lungModel;
    [Tooltip("Transform for Stomach model.")]
    public Transform stomachModel;
    [Tooltip("Transform for Kidney model.")]
    public Transform kidneyModel;
    [Tooltip("Rotation duration in seconds for organ rotation.")]
    public float organRotationDuration = 0.5f;

    // Tracks whether a rotation is currently in progress to avoid overlap
    private bool isRotating = false;

    // ----------- Skeleton Rotation (Y axis) -----------
    /// <summary>
    /// Rotates the skeleton by 180 degrees around the Y axis.
    /// </summary>
    public void RotateSkeleton180()
    {
        if (skeletonModel != null && !isRotating)
            StartCoroutine(RotateOverTime(skeletonModel, Vector3.up, 180f, skeletonRotationDuration));
    }

    // ----------- Organ Rotations (Z axis) -----------
    /// <summary>
    /// Rotates the liver by 90 degrees around the Z axis.
    /// </summary>
    public void RotateLiver90()
    {
        if (liverModel != null && !isRotating)
            StartCoroutine(RotateOverTime(liverModel, Vector3.forward, 90f, organRotationDuration));
    }

    /// <summary>
    /// Rotates the heart by 90 degrees around the Z axis.
    /// </summary>
    public void RotateHeart90()
    {
        if (heartModel != null && !isRotating)
            StartCoroutine(RotateOverTime(heartModel, Vector3.forward, 90f, organRotationDuration));
    }

    /// <summary>
    /// Rotates the lung by 90 degrees around the Z axis.
    /// </summary>
    public void RotateLung90()
    {
        if (lungModel != null && !isRotating)
            StartCoroutine(RotateOverTime(lungModel, Vector3.forward, 90f, organRotationDuration));
    }

    /// <summary>
    /// Rotates the stomach by 90 degrees around the Z axis.
    /// </summary>
    public void RotateStomach90()
    {
        if (stomachModel != null && !isRotating)
            StartCoroutine(RotateOverTime(stomachModel, Vector3.forward, 90f, organRotationDuration));
    }

    /// <summary>
    /// Rotates the kidney by 90 degrees around the Z axis.
    /// </summary>
    public void RotateKidney90()
    {
        if (kidneyModel != null && !isRotating)
            StartCoroutine(RotateOverTime(kidneyModel, Vector3.forward, 90f, organRotationDuration));
    }

    // ----------- Generic Rotation Coroutine -----------
    /// <summary>
    /// Rotates a target Transform smoothly over a given duration.
    /// </summary>
    /// <param name="target">The Transform to rotate.</param>
    /// <param name="axis">The axis of rotation.</param>
    /// <param name="angle">The angle to rotate by in degrees.</param>
    /// <param name="duration">The duration of the rotation in seconds.</param>
    private System.Collections.IEnumerator RotateOverTime(Transform target, Vector3 axis, float angle, float duration)
    {
        isRotating = true;

        Quaternion startRotation = target.rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(axis * angle);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            target.rotation = Quaternion.Slerp(startRotation, endRotation, elapsed / duration);
            yield return null;
        }

        target.rotation = endRotation;
        isRotating = false;
    }
}
