using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// TrafficManager - Gestionnaire principal du système de trafic
/// Architecture: Singleton Pattern pour accès global
/// </summary>
public class TrafficManager : MonoBehaviour
{
    public static TrafficManager Instance { get; private set; }

    [Header("Statistiques")]
    public int totalVehicles = 0;
    public int totalPedestrians = 0;
    public int totalTrafficLights = 0;
    public float averageSpeed = 0f;
    public float congestionLevel = 0f;

    [Header("Références")]
    public List<GameObject> vehicles = new List<GameObject>();
    public List<GameObject> pedestrians = new List<GameObject>();
    public List<sonrakiHedef> trafficLights = new List<sonrakiHedef>();

    [Header("Simulation")]
    public float simulationTime = 0f;
    public bool isRunning = true;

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
        // Trouver tous les véhicules (avec le script hareketEt)
        var vehicleScripts = FindObjectsOfType<hareketEt>();
        foreach (var v in vehicleScripts)
        {
            vehicles.Add(v.gameObject);
        }
        totalVehicles = vehicles.Count;

        // Trouver tous les piétons
        var pedestrianScripts = FindObjectsOfType<yayaHareket>();
        foreach (var p in pedestrianScripts)
        {
            pedestrians.Add(p.gameObject);
        }
        totalPedestrians = pedestrians.Count;

        // Trouver tous les feux de circulation
        var lights = FindObjectsOfType<sonrakiHedef>();
        foreach (var l in lights)
        {
            if (l.trafikLambalari != null && l.trafikLambalari.Length > 0)
            {
                trafficLights.Add(l);
            }
        }
        totalTrafficLights = trafficLights.Count;

        Debug.Log($"[TrafficManager] Initialisé: {totalVehicles} véhicules, {totalPedestrians} piétons, {totalTrafficLights} feux");
    }

    private void Update()
    {
        if (isRunning)
        {
            simulationTime += Time.deltaTime;
            UpdateStatistics();
        }
    }

    private void UpdateStatistics()
    {
        // Calculer la vitesse moyenne des véhicules
        float totalSpeed = 0f;
        int movingVehicles = 0;

        foreach (var vehicle in vehicles)
        {
            if (vehicle != null)
            {
                var rb = vehicle.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    float speed = rb.velocity.magnitude * 3.6f; // Convertir en km/h
                    totalSpeed += speed;
                    if (speed > 1f) movingVehicles++;
                }
            }
        }

        if (vehicles.Count > 0)
        {
            averageSpeed = totalSpeed / vehicles.Count;
            // Congestion = pourcentage de véhicules arrêtés
            congestionLevel = ((float)(vehicles.Count - movingVehicles) / vehicles.Count) * 100f;
        }
    }

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(simulationTime / 60f);
        int seconds = Mathf.FloorToInt(simulationTime % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
}
