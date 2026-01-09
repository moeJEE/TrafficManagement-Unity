using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// GameSetup - Script d'initialisation automatique
/// Crée les Managers et l'UI au démarrage
/// Attachez ce script à n'importe quel GameObject dans la scène
/// </summary>
public class GameSetup : MonoBehaviour
{
    [Header("Auto Setup")]
    public bool autoCreateUI = true;
    public bool autoCreateManagers = true;

    private void Awake()
    {
        if (autoCreateManagers)
        {
            CreateManagers();
        }
    }

    private void Start()
    {
        if (autoCreateUI)
        {
            CreateUI();
        }
    }

    private void CreateManagers()
    {
        // Créer TrafficManager
        if (TrafficManager.Instance == null)
        {
            GameObject tmObj = new GameObject("TrafficManager");
            tmObj.AddComponent<TrafficManager>();
        }

        // Créer InteractionManager
        if (InteractionManager.Instance == null)
        {
            GameObject imObj = new GameObject("InteractionManager");
            imObj.AddComponent<InteractionManager>();
        }

        // Créer DataManager
        if (DataManager.Instance == null)
        {
            GameObject dmObj = new GameObject("DataManager");
            dmObj.AddComponent<DataManager>();
        }

        Debug.Log("[GameSetup] Managers créés avec succès");
    }

    private void CreateUI()
    {
        // Créer EventSystem s'il n'existe pas
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // Créer le Canvas principal
        GameObject canvasObj = new GameObject("UI_Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.AddComponent<GraphicRaycaster>();

        // Créer UIManager
        UIManager uiManager = canvasObj.AddComponent<UIManager>();

        // ===== DASHBOARD PANEL (Haut) =====
        GameObject dashboardPanel = CreatePanel(canvasObj.transform, "DashboardPanel", 
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -5), new Vector2(650, 35));
        SetPanelBackground(dashboardPanel, new Color(0.1f, 0.1f, 0.2f, 0.85f));
        uiManager.dashboardPanel = dashboardPanel;

        // Textes du Dashboard - tout sur une ligne
        uiManager.vehicleCountText = CreateText(dashboardPanel.transform, "VehicleCount", 
            "Vehicules: 0", new Vector2(-270, 0), 12);
        uiManager.pedestrianCountText = CreateText(dashboardPanel.transform, "PedestrianCount", 
            "Pietons: 0", new Vector2(-130, 0), 12);
        uiManager.congestionText = CreateText(dashboardPanel.transform, "Congestion", 
            "Congestion: 0%", new Vector2(20, 0), 12);
        uiManager.timeText = CreateText(dashboardPanel.transform, "Time", 
            "Temps: 00:00", new Vector2(160, 0), 12);
        uiManager.speedText = CreateText(dashboardPanel.transform, "Speed", 
            "Vitesse: 0 km/h", new Vector2(300, 0), 12);

        // ===== SELECTION PANEL (Droite) =====
        GameObject selectionPanel = CreatePanel(canvasObj.transform, "SelectionPanel",
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-5, 0), new Vector2(200, 130));
        SetPanelBackground(selectionPanel, new Color(0.1f, 0.2f, 0.3f, 0.9f));
        uiManager.selectionPanel = selectionPanel;

        uiManager.selectionTitleText = CreateText(selectionPanel.transform, "SelectionTitle",
            "Vehicule", new Vector2(0, 45), 11, FontStyles.Bold);
        uiManager.selectionInfoText = CreateText(selectionPanel.transform, "SelectionInfo",
            "Vitesse: --\nEtat: --", new Vector2(0, 10), 10);

        // Bouton Suivre
        GameObject followBtnObj = CreateButton(selectionPanel.transform, "FollowButton", 
            "Suivre", new Vector2(0, -40), new Vector2(80, 25));
        uiManager.followButton = followBtnObj.GetComponent<Button>();

        selectionPanel.SetActive(false);

        // ===== TRAFFIC LIGHT PANEL (Droite) =====
        GameObject trafficLightPanel = CreatePanel(canvasObj.transform, "TrafficLightPanel",
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-5, 0), new Vector2(180, 150));
        SetPanelBackground(trafficLightPanel, new Color(0.2f, 0.1f, 0.1f, 0.85f));
        uiManager.trafficLightPanel = trafficLightPanel;

        CreateText(trafficLightPanel.transform, "TLTitle",
            "Feu de Circulation", new Vector2(0, 60), 11, FontStyles.Bold);

        // Slider Rouge
        uiManager.redDurationText = CreateText(trafficLightPanel.transform, "RedText",
            "Rouge: 10s", new Vector2(0, 30), 10);
        GameObject redSlider = CreateSlider(trafficLightPanel.transform, "RedSlider", new Vector2(0, 10));
        uiManager.redDurationSlider = redSlider.GetComponent<Slider>();

        // Slider Vert
        uiManager.greenDurationText = CreateText(trafficLightPanel.transform, "GreenText",
            "Vert: 10s", new Vector2(0, -20), 10);
        GameObject greenSlider = CreateSlider(trafficLightPanel.transform, "GreenSlider", new Vector2(0, -40));
        uiManager.greenDurationSlider = greenSlider.GetComponent<Slider>();

        trafficLightPanel.SetActive(false);

        // ===== FEEDBACK PANEL (Bas) =====
        GameObject feedbackPanel = CreatePanel(canvasObj.transform, "FeedbackPanel",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 30), new Vector2(250, 30));
        SetPanelBackground(feedbackPanel, new Color(0.1f, 0.3f, 0.1f, 0.85f));
        uiManager.feedbackPanel = feedbackPanel;

        uiManager.feedbackText = CreateText(feedbackPanel.transform, "FeedbackText",
            "OK", new Vector2(0, 0), 11);

        // ===== HELP PANEL (Bas gauche) =====
        GameObject helpPanel = CreatePanel(canvasObj.transform, "HelpPanel",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(5, 5), new Vector2(120, 40));
        SetPanelBackground(helpPanel, new Color(0.05f, 0.05f, 0.1f, 0.7f));

        CreateText(helpPanel.transform, "HelpText",
            "C=Cam P=Pause",
            new Vector2(0, 0), 9, FontStyles.Normal, TextAlignmentOptions.Center);

        Debug.Log("[GameSetup] UI créée avec succès");
    }

    private GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, 
        Vector2 anchoredPos, Vector2 size)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        
        RectTransform rt = panel.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        return panel;
    }

    private void SetPanelBackground(GameObject panel, Color color)
    {
        Image img = panel.AddComponent<Image>();
        img.color = color;
        
        // Ajouter un contour
        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color(1f, 1f, 1f, 0.3f);
        outline.effectDistance = new Vector2(2, 2);
    }

    private TextMeshProUGUI CreateText(Transform parent, string name, string text, Vector2 pos, 
        int fontSize, FontStyles style = FontStyles.Normal, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);

        RectTransform rt = textObj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(260, 80);

        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.alignment = alignment;
        tmp.color = Color.white;

        return tmp;
    }

    private GameObject CreateButton(Transform parent, string name, string text, Vector2 pos, Vector2 size)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.2f, 0.4f, 0.6f, 1f);

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.highlightedColor = new Color(0.3f, 0.5f, 0.7f, 1f);
        colors.pressedColor = new Color(0.1f, 0.3f, 0.5f, 1f);
        btn.colors = colors;

        // Texte du bouton
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;

        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 14;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return btnObj;
    }

    private GameObject CreateSlider(Transform parent, string name, Vector2 pos)
    {
        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(parent, false);

        RectTransform rt = sliderObj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(200, 20);

        // Background
        GameObject background = new GameObject("Background");
        background.transform.SetParent(sliderObj.transform, false);
        RectTransform bgRt = background.AddComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.sizeDelta = Vector2.zero;
        Image bgImg = background.AddComponent<Image>();
        bgImg.color = new Color(0.3f, 0.3f, 0.3f, 1f);

        // Fill Area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRt = fillArea.AddComponent<RectTransform>();
        fillAreaRt.anchorMin = new Vector2(0, 0.25f);
        fillAreaRt.anchorMax = new Vector2(1, 0.75f);
        fillAreaRt.sizeDelta = new Vector2(-20, 0);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRt = fill.AddComponent<RectTransform>();
        fillRt.sizeDelta = Vector2.zero;
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(0.4f, 0.7f, 1f, 1f);

        // Handle
        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderObj.transform, false);
        RectTransform handleAreaRt = handleArea.AddComponent<RectTransform>();
        handleAreaRt.anchorMin = Vector2.zero;
        handleAreaRt.anchorMax = Vector2.one;
        handleAreaRt.sizeDelta = new Vector2(-20, 0);

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform handleRt = handle.AddComponent<RectTransform>();
        handleRt.sizeDelta = new Vector2(20, 0);
        Image handleImg = handle.AddComponent<Image>();
        handleImg.color = Color.white;

        // Slider component
        Slider slider = sliderObj.AddComponent<Slider>();
        slider.fillRect = fillRt;
        slider.handleRect = handleRt;
        slider.targetGraphic = handleImg;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 5;
        slider.maxValue = 30;
        slider.value = 10;
        slider.wholeNumbers = true;

        return sliderObj;
    }
}
