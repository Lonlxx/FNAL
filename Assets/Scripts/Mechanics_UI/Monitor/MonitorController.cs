using UnityEngine;

public class MonitorController : MonoBehaviour {
    [Header("Referências")]
    public Transform mainCamera;

    [Header("Posições das câmaras")]
    private Vector3 N0_Position = new Vector3(36f, 35f, -10f);

    private Vector3 previousCameraPosition;

    public void OpenMonitor() {
        // Guarda a posição exata antes de abrir o monitor.
        previousCameraPosition = mainCamera.position;

        // Vai para a posição N0.
        mainCamera.position = N0_Position;
    }

    public void CloseMonitor() {
        // Regressa à posição guardada.
        mainCamera.position = previousCameraPosition;
    }
}