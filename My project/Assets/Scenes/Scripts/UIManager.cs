using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UIManager - Gestionnaire de l'interface utilisateur
/// Affiche le Dashboard et les panneaux d'informations
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Dashboard Panel")]
    public GameObject dashboardPanel;
    public TextMeshProUGUI vehicleCountText;
    public TextMeshProUGUI pedestrianCountText;
    public TextMeshProUGUI congestionText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI speedText;

    [Header("Selection Info Panel")]
    public GameObject selectionPanel;
    public TextMeshProUGUI selectionTitleText;
    public TextMeshProUGUI selectionInfoText;
    public Button followButton;
    public Button controlButton;

    [Header("Traffic Light Control Panel")]
    public GameObject trafficLightPanel;
    public Slider redDurationSlider;
    public Slider greenDurationSlider;
    public TextMeshProUGUI redDurationText;
    public TextMeshProUGUI greenDurationText;

    [Header("Feedback")]
    public GameObject feedbackPanel;
    public TextMeshProUGUI feedbackText;

    private GameObject selectedObject;
    private sonrakiHedef selectedTrafficLight;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Cacher les panneaux au démarrage
        if (selectionPanel != null) selectionPanel.SetActive(false);
        if (trafficLightPanel != null) trafficLightPanel.SetActive(false);
        if (feedbackPanel != null) feedbackPanel.SetActive(false);

        // Setup sliders
        if (redDurationSlider != null)
        {
            redDurationSlider.minValue = 5;
            redDurationSlider.maxValue = 30;
            redDurationSlider.value = 10;
            redDurationSlider.onValueChanged.AddListener(OnRedDurationChanged);
        }

        if (greenDurationSlider != null)
        {
            greenDurationSlider.minValue = 5;
            greenDurationSlider.maxValue = 30;
            greenDurationSlider.value = 10;
            greenDurationSlider.onValueChanged.AddListener(OnGreenDurationChanged);
        }
    }

    private void Update()
    {
        UpdateDashboard();
    }

    private void UpdateDashboard()
    {
        if (TrafficManager.Instance == null) return;

        var tm = TrafficManager.Instance;

        if (vehicleCountText != null)
            vehicleCountText.text = $"Vehicules: {tm.totalVehicles}";

        if (pedestrianCountText != null)
            pedestrianCountText.text = $"Pietons: {tm.totalPedestrians}";

        if (congestionText != null)
            congestionText.text = $"Congestion: {tm.congestionLevel:F0}%";

        if (timeText != null)
            timeText.text = $"Temps: {tm.GetFormattedTime()}";

        if (speedText != null)
            speedText.text = $"Vitesse: {tm.averageSpeed:F1} km/h";
    }

    public void ShowVehicleInfo(GameObject vehicle)
    {
        selectedObject = vehicle;
        
        if (selectionPanel != null)
        {
            selectionPanel.SetActive(true);
            if (trafficLightPanel != null) trafficLightPanel.SetActive(false);

            if (selectionTitleText != null)
            {
                string shortName = vehicle.name;
                if (shortName.Length > 15)
                    shortName = shortName.Substring(0, 12) + "...";
                selectionTitleText.text = shortName;
            }

            var rb = vehicle.GetComponent<Rigidbody>();
            float speed = rb != null ? rb.velocity.magnitude * 3.6f : 0f;
            string state = speed > 1f ? "Mouvement" : "Arrete";

            if (selectionInfoText != null)
                selectionInfoText.text = $"Vit: {speed:F0} km/h\nEtat: {state}";

            if (followButton != null)
            {
                followButton.onClick.RemoveAllListeners();
                followButton.onClick.AddListener(() => {
                    Debug.Log("[UIManager] Bouton Suivre clique!");
                    FollowVehicle(vehicle);
                });
            }
        }

        ShowFeedback($"Vehicule: {vehicle.name}");
    }

    public void ShowTrafficLightInfo(sonrakiHedef trafficLight)
    {
        selectedTrafficLight = trafficLight;

        if (trafficLightPanel != null)
        {
            trafficLightPanel.SetActive(true);
            if (selectionPanel != null) selectionPanel.SetActive(false);

            if (redDurationSlider != null)
                redDurationSlider.value = trafficLight.kirmiziIsikZamani;

            if (greenDurationSlider != null)
                greenDurationSlider.value = trafficLight.yesilIsikZamani;

            UpdateDurationTexts();
        }

        ShowFeedback("Feu de circulation sélectionné - Ajustez les durées");
    }

    private void OnRedDurationChanged(float value)
    {
        if (selectedTrafficLight != null)
        {
            selectedTrafficLight.kirmiziIsikZamani = value;
        }
        UpdateDurationTexts();
    }

    private void OnGreenDurationChanged(float value)
    {
        if (selectedTrafficLight != null)
        {
            selectedTrafficLight.yesilIsikZamani = value;
        }
        UpdateDurationTexts();
    }

    private void UpdateDurationTexts()
    {
        if (redDurationText != null && redDurationSlider != null)
            redDurationText.text = $"Rouge: {redDurationSlider.value:F0}s";

        if (greenDurationText != null && greenDurationSlider != null)
            greenDurationText.text = $"Vert: {greenDurationSlider.value:F0}s";
    }

    private void FollowVehicle(GameObject vehicle)
    {
        // Trouver le cameraSwitch
        cameraSwitch camSwitch = FindObjectOfType<cameraSwitch>();
        
        // Trouver une camera existante pour copier ses parametres
        Camera existingCam = Camera.main;
        if (existingCam == null)
        {
            Camera[] allCams = FindObjectsOfType<Camera>();
            if (allCams.Length > 0) existingCam = allCams[0];
        }
        
        // Creer une camera de suivi
        GameObject camObj = new GameObject("FollowCamera");
        camObj.transform.SetParent(vehicle.transform);
        camObj.transform.localPosition = new Vector3(0, 3, -6);
        camObj.transform.localRotation = Quaternion.Euler(15, 0, 0);
        Camera followCam = camObj.AddComponent<Camera>();
        followCam.tag = "MainCamera";
        
        // Copier les parametres de rendu de la camera existante
        if (existingCam != null)
        {
            followCam.clearFlags = existingCam.clearFlags;
            followCam.backgroundColor = existingCam.backgroundColor;
            followCam.fieldOfView = existingCam.fieldOfView;
            followCam.nearClipPlane = existingCam.nearClipPlane;
            followCam.farClipPlane = existingCam.farClipPlane;
            followCam.cullingMask = existingCam.cullingMask;
        }
        else
        {
            followCam.clearFlags = CameraClearFlags.Skybox;
            followCam.fieldOfView = 60f;
        }
        
        followCam.enabled = true;

        // Informer le cameraSwitch
        if (camSwitch != null)
        {
            camSwitch.SetFollowCamera(followCam);
        }
        else
        {
            // Si pas de cameraSwitch, desactiver les autres cameras manuellement
            Camera[] allCameras = FindObjectsOfType<Camera>();
            foreach (Camera cam in allCameras)
            {
                if (cam != followCam)
                {
                    cam.enabled = false;
                }
            }
        }

        ShowFeedback("Suivi actif - C pour quitter");
    }

    public void ShowFeedback(string message)
    {
        if (feedbackPanel != null && feedbackText != null)
        {
            feedbackPanel.SetActive(true);
            feedbackText.text = message;
            CancelInvoke(nameof(HideFeedback));
            Invoke(nameof(HideFeedback), 3f);
        }
    }

    private void HideFeedback()
    {
        if (feedbackPanel != null)
            feedbackPanel.SetActive(false);
    }

    public void ClearSelection()
    {
        selectedObject = null;
        selectedTrafficLight = null;
        if (selectionPanel != null) selectionPanel.SetActive(false);
        if (trafficLightPanel != null) trafficLightPanel.SetActive(false);
    }
}
