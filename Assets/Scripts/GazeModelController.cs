using UnityEngine;

public class GazeModelController : MonoBehaviour
{
    public Animator animator;          // Assign your Animator here
    public GameObject uiPanel;         // Assign your info panel here
    public AudioSource audioSource;    // Assign AudioSource attached to this object

    private bool isOpen = false;
/*    private Renderer _myRenderer;
    public Material inactiveMaterial;
    public Material gazedAtMaterial;*/
    public Outline outLine;

    private void Start()
    {
        outLine = GetComponent<Outline>();
        SetOutline(false);

        if (uiPanel != null)
            uiPanel.SetActive(false);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void OnPointerEnter()
    {
        SetOutline(true);
    }

    public void OnPointerExit()
    {
        SetOutline(false);
    }

    public void OnPointerClick()
    {
        if (!isOpen)
        {
            animator.SetTrigger("Open");

            if (uiPanel != null)
                uiPanel.SetActive(true);

            if (audioSource != null && audioSource.clip != null)
            {
                audioSource.Stop();  // reset if playing
                audioSource.Play();
            }
        }
        else
        {
            animator.SetTrigger("Close");

            if (uiPanel != null)
                uiPanel.SetActive(false);

            if (audioSource != null && audioSource.isPlaying)
                audioSource.Stop();
        }

        isOpen = !isOpen;
    }

    private void SetOutline(bool gazedAt)
    {
        if (outLine != null)
        {
            outLine.enabled = gazedAt ? true : false;
        }
    }
}
