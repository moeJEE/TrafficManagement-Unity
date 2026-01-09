using UnityEngine;

/// <summary>
/// InteractionManager - Gestionnaire des interactions utilisateur
/// Détecte les clics et sélectionne les objets
/// </summary>
public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance { get; private set; }

    [Header("Settings")]
    public LayerMask vehicleLayer;
    public LayerMask trafficLightLayer;
    public Color highlightColor = Color.yellow;
    public float highlightIntensity = 2f;

    [Header("Current Selection")]
    public GameObject currentSelection;
    private Material originalMaterial;
    private Color originalColor;
    private Renderer selectedRenderer;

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

    private void Update()
    {
        HandleMouseInput();
        HandleKeyboardInput();
    }

    private void HandleMouseInput()
    {
        // Trouver la camera active (celle qui est enabled)
        Camera activeCam = Camera.main;
        if (activeCam == null || !activeCam.enabled)
        {
            foreach (var cam in Camera.allCameras)
            {
                if (cam.enabled)
                {
                    activeCam = cam;
                    break;
                }
            }
        }

        if (activeCam == null) return;
        
        // Clic gauche pour selectionner
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = activeCam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 1000f))
            {
                GameObject hitObject = hit.collider.gameObject;
                
                // Vérifier si c'est un véhicule
                hareketEt vehicle = hitObject.GetComponent<hareketEt>();
                if (vehicle == null)
                    vehicle = hitObject.GetComponentInParent<hareketEt>();

                if (vehicle != null)
                {
                    SelectObject(vehicle.gameObject);
                    UIManager.Instance?.ShowVehicleInfo(vehicle.gameObject);
                    return;
                }

                // Vérifier si c'est un feu de circulation
                sonrakiHedef trafficLight = hitObject.GetComponent<sonrakiHedef>();
                if (trafficLight == null)
                    trafficLight = hitObject.GetComponentInParent<sonrakiHedef>();

                if (trafficLight != null && trafficLight.trafikLambalari != null && trafficLight.trafikLambalari.Length > 0)
                {
                    SelectObject(trafficLight.gameObject);
                    UIManager.Instance?.ShowTrafficLightInfo(trafficLight);
                    return;
                }

                // Vérifier si c'est un piéton
                yayaHareket pedestrian = hitObject.GetComponent<yayaHareket>();
                if (pedestrian == null)
                    pedestrian = hitObject.GetComponentInParent<yayaHareket>();

                if (pedestrian != null)
                {
                    SelectObject(pedestrian.gameObject);
                    UIManager.Instance?.ShowFeedback($"Pieton: {pedestrian.gameObject.name}");
                    return;
                }
            }
        }

        // Clic droit pour désélectionner
        if (Input.GetMouseButtonDown(1))
        {
            ClearSelection();
            UIManager.Instance?.ClearSelection();
        }
    }

    private void HandleKeyboardInput()
    {
        // Touche Escape pour désélectionner
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ClearSelection();
            UIManager.Instance?.ClearSelection();
        }

        // Touche P pour pause/resume
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (TrafficManager.Instance != null)
            {
                TrafficManager.Instance.isRunning = !TrafficManager.Instance.isRunning;
                Time.timeScale = TrafficManager.Instance.isRunning ? 1f : 0f;
                string status = TrafficManager.Instance.isRunning ? "Reprise" : "Pause";
                UIManager.Instance?.ShowFeedback($"Simulation: {status}");
            }
        }

        // Touches +/- pour vitesse de simulation
        if (Input.GetKeyDown(KeyCode.Plus) || Input.GetKeyDown(KeyCode.KeypadPlus))
        {
            Time.timeScale = Mathf.Min(Time.timeScale + 0.5f, 3f);
            UIManager.Instance?.ShowFeedback($"Vitesse: {Time.timeScale}x");
        }

        if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus))
        {
            Time.timeScale = Mathf.Max(Time.timeScale - 0.5f, 0.5f);
            UIManager.Instance?.ShowFeedback($"Vitesse: {Time.timeScale}x");
        }
    }

    private void SelectObject(GameObject obj)
    {
        // Désélectionner l'objet précédent
        ClearSelection();

        currentSelection = obj;

        // Appliquer le highlight
        selectedRenderer = obj.GetComponentInChildren<Renderer>();
        if (selectedRenderer != null)
        {
            originalMaterial = selectedRenderer.material;
            originalColor = originalMaterial.color;
            
            // Créer un effet de highlight
            selectedRenderer.material.color = Color.Lerp(originalColor, highlightColor, 0.5f);
            if (selectedRenderer.material.HasProperty("_EmissionColor"))
            {
                selectedRenderer.material.EnableKeyword("_EMISSION");
                selectedRenderer.material.SetColor("_EmissionColor", highlightColor * highlightIntensity);
            }
        }

        Debug.Log($"[InteractionManager] Sélectionné: {obj.name}");
    }

    private void ClearSelection()
    {
        if (currentSelection != null && selectedRenderer != null)
        {
            // Restaurer l'apparence originale
            selectedRenderer.material.color = originalColor;
            if (selectedRenderer.material.HasProperty("_EmissionColor"))
            {
                selectedRenderer.material.SetColor("_EmissionColor", Color.black);
            }
        }

        currentSelection = null;
        selectedRenderer = null;
    }
}
