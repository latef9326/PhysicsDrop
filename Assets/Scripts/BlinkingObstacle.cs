using System.Collections;
using UnityEngine;

public class BlinkingObstacle : MonoBehaviour
{
    [Header("Timings")]
    public float visibleTime = 3f;   // ile sekund widać koło
    public float hiddenTime = 3f;    // ile sekund zniknięte

    [Header("Visuals")]
    public float rotationSpeed = 90f; // obrót wokół własnej osi
    public bool spinWhileVisible = true;

    [Header("Optional Effects")]
    public ParticleSystem appearEffect; // efekt pojawienia się (opcjonalnie)

    private MeshRenderer meshRenderer;
    private Collider col;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        col = GetComponent<Collider>();

        StartCoroutine(BlinkRoutine());
    }

    IEnumerator BlinkRoutine()
    {
        while (true)
        {
            // === POJAWIENIE SIĘ ===
            SetVisible(true);
            yield return new WaitForSeconds(visibleTime);

            // === ZNIKNIĘCIE ===
            SetVisible(false);
            yield return new WaitForSeconds(hiddenTime);
        }
    }

    void SetVisible(bool visible)
    {
        // Włącz/wyłącz widzialność i fizykę
        if (meshRenderer != null)
            meshRenderer.enabled = visible;

        if (col != null)
            col.enabled = visible;

        // Efekt particle przy pojawieniu
        if (visible && appearEffect != null)
            appearEffect.Play();
    }

    void Update()
    {
        // Obracaj tylko gdy jest widoczne
        if (spinWhileVisible && meshRenderer != null && meshRenderer.enabled)
        {
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
    }
}