
using System.Collections;
using UnityEngine;

public class CameraMapButton : MonoBehaviour {
    [Header("Referências")]
    public MonitorController monitorController;
    public SpriteRenderer buttonRenderer;

    [Header("Identificação")]
    public string cameraName;

    [Header("Efeito de piscar")]
    public float blinkInterval = 0.3f;

    [Header("Posição da câmara")]
    private Coroutine blinkCoroutine;

    void Awake() {
        if(buttonRenderer == null)
            buttonRenderer = GetComponent<SpriteRenderer>();

        // Começa invisível, mas mantém o collider ativo.
        buttonRenderer.enabled = false;
    }

    void OnMouseDown() {
        if(monitorController != null)
            monitorController.SelectCamera(this);
    }

    public void SetSelected(bool selected) {
        if(blinkCoroutine != null) {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }

        if(selected) {
            blinkCoroutine = StartCoroutine(Blink());
        } else {
            buttonRenderer.enabled = false;
        }
    }

    IEnumerator Blink() {
        while(true) {
            buttonRenderer.enabled = !buttonRenderer.enabled;

            yield return new WaitForSeconds(blinkInterval);
        }
    }
}
