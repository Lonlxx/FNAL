
using UnityEngine;

public class MonitorController : MonoBehaviour {
    [Header("Referências")]
    public Transform mainCamera;
    public GlitchAnimation_World glitch;

    [Header("Posições das câmaras")]
    private Vector3 N0_Position = new(37f, 34.1f, -10f);
    private Vector3 N1_Position = new(18f, 34.1f, -10f);
    private Vector3 N2_Position = new(-20f, 34.1f, -10f);
    private Vector3 N3_Position = new(-1f, 34.1f, -10f);
    private Vector3 N4_Position = new(-1f, 45f, -10f);
    private Vector3 N5_Position = new(-20f, 45f, -10f);
    private Vector3 N6_Position = new(-20f, 56.1f, -10f);
    private Vector3 N7_Position = new(18f, 45f, -10f);
    private Vector3 N8_Position = new(18f, 56.1f, -10f);
    private Vector3 N9_Position = new(37f, 45f, -10f);
    private Vector3 N10_Position = new(37f, 56.1f, -10f);
    private Vector3 O2_Position = new(-39f, 45f, -10f);

    private Vector3 previousCameraPosition;
    private string lastSelectedCamera = "N0";

    [Header("Navegação do monitor")]
    public GameObject navButtons;
    private CameraMapButton selectedButton;

    public void OpenMonitor() {
        // Guarda a posição exata antes de abrir o monitor.
        previousCameraPosition = mainCamera.position;

        if(glitch != null)
            glitch.StartGlitch();

        if(navButtons != null) {
            navButtons.SetActive(true);

            // Procura o botão da última câmara selecionada.
            CameraMapButton cameraButton = navButtons.transform
                .Find(lastSelectedCamera)
                .GetComponent<CameraMapButton>();

            SelectCamera(cameraButton);
        }
    }

    public void CloseMonitor() {
        // Regressa à posição guardada.
        mainCamera.position = previousCameraPosition;

        // Limpa a seleção atual.
        if(selectedButton != null) {
            selectedButton.SetSelected(false);
            selectedButton = null;
        }

        if(navButtons != null)
            navButtons.SetActive(false);


    }

    public void SelectCamera(CameraMapButton button) {
        if(selectedButton != null)
            selectedButton.SetSelected(false);

        selectedButton = button;

        selectedButton.SetSelected(true);

        // Guarda a última câmara selecionada.
        lastSelectedCamera = button.cameraName;

        // Navegar para a posição correspondente.
        mainCamera.position = GetCameraPosition(button.cameraName);

        // Reproduzir glitch.
        if(glitch != null)
            glitch.StartGlitch();
    }

    private Vector3 GetCameraPosition(string cameraName) {
        switch(cameraName) {
            case "N0":
                return N0_Position;
            case "N1":
                return N1_Position;
            case "N2":
                return N2_Position;
            case "N3":
                return N3_Position;
            case "N4":
                return N4_Position;
            case "N5":
                return N5_Position;
            case "N6":
                return N6_Position;
            case "N7":
                return N7_Position;
            case "N8":
                return N8_Position;
            case "N9":
                return N9_Position;
            case "N10":
                return N10_Position;
            case "O2":
                return O2_Position;

            default:
                Debug.LogWarning("Câmara não encontrada: " + cameraName);
                return mainCamera.position;
        }
    }
}
