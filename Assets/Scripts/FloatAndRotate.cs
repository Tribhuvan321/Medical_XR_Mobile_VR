using UnityEngine;

/*
 * Author: Boddepalli Trikaran Tribhuvansai
 * LinkedIn: https://www.linkedin.com/in/trikaran-tribhuvansai-boddepalli/
 * GitHub:   https://github.com/Tribhuvan321
 * ----------------------------------------
 * Description:
 *     Makes any object float weightlessly and rotate
 *     around a random axis at a random speed.
 */

public class FloatAndRotateRandom : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float minRotationSpeed = 10f;  // Minimum rotation speed
    public float maxRotationSpeed = 50f;  // Maximum rotation speed

    [Header("Float Settings")]
    public float floatAmplitude = 0.25f;  // Height of floating motion
    public float floatFrequency = 1f;     // Speed of floating motion

    private Vector3 startPos;
    private Vector3 randomRotationAxis;
    private float randomRotationSpeed;

    private void Start()
    {
        // Store initial position
        startPos = transform.position;

        // Pick a random normalized axis for rotation
        randomRotationAxis = Random.onUnitSphere; // Random 3D direction

        // Assign a random rotation speed for this object
        randomRotationSpeed = Random.Range(minRotationSpeed, maxRotationSpeed);
    }

    private void Update()
    {
        // Rotate object around its random axis at its random speed
        transform.Rotate(randomRotationAxis * randomRotationSpeed * Time.deltaTime, Space.Self);

        // Floating motion (up and down on Y-axis)
        float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
