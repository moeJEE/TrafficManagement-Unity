using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// DataManager - Gestionnaire des données IoT simulées
/// Simule des capteurs et génère des données pour la visualisation
/// </summary>
public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    [Header("IoT Sensors Simulation")]
    public int sensorCount = 8;
    public float updateInterval = 2f;

    [Header("Simulated Data")]
    public List<SensorData> sensors = new List<SensorData>();
    public float totalTrafficFlow = 0f;
    public int incidentCount = 0;
    public float airQualityIndex = 85f;

    [System.Serializable]
    public class SensorData
    {
        public string sensorId;
        public string location;
        public float vehicleCount;
        public float averageSpeed;
        public float occupancy;
        public bool hasIncident;
        public float lastUpdate;

        public SensorData(string id, string loc)
        {
            sensorId = id;
            location = loc;
            vehicleCount = 0;
            averageSpeed = 50f;
            occupancy = 0f;
            hasIncident = false;
            lastUpdate = Time.time;
        }
    }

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
        InitializeSensors();
        InvokeRepeating(nameof(UpdateSensorData), 1f, updateInterval);
    }

    private void InitializeSensors()
    {
        string[] locations = {
            "Intersection Nord",
            "Intersection Sud",
            "Intersection Est",
            "Intersection Ouest",
            "Avenue Principale",
            "Boulevard Central",
            "Rue Commerce",
            "Zone Résidentielle"
        };

        for (int i = 0; i < sensorCount && i < locations.Length; i++)
        {
            sensors.Add(new SensorData($"SENSOR-{i + 1:D3}", locations[i]));
        }

        Debug.Log($"[DataManager] {sensors.Count} capteurs IoT initialisés");
    }

    private void UpdateSensorData()
    {
        if (TrafficManager.Instance == null) return;

        totalTrafficFlow = 0f;
        incidentCount = 0;

        foreach (var sensor in sensors)
        {
            // Simuler les données basées sur l'état réel du trafic
            float baseCount = TrafficManager.Instance.totalVehicles / (float)sensors.Count;
            sensor.vehicleCount = baseCount + Random.Range(-3f, 3f);
            sensor.averageSpeed = TrafficManager.Instance.averageSpeed + Random.Range(-10f, 10f);
            sensor.occupancy = TrafficManager.Instance.congestionLevel + Random.Range(-5f, 5f);
            sensor.occupancy = Mathf.Clamp(sensor.occupancy, 0f, 100f);

            // Probabilité d'incident basée sur la congestion
            sensor.hasIncident = Random.value < (TrafficManager.Instance.congestionLevel / 500f);
            if (sensor.hasIncident) incidentCount++;

            sensor.lastUpdate = Time.time;
            totalTrafficFlow += sensor.vehicleCount;
        }

        // Simuler la qualité de l'air (inversement proportionnelle à la congestion)
        airQualityIndex = 100f - (TrafficManager.Instance.congestionLevel * 0.5f) + Random.Range(-5f, 5f);
        airQualityIndex = Mathf.Clamp(airQualityIndex, 0f, 100f);
    }

    public SensorData GetSensorData(int index)
    {
        if (index >= 0 && index < sensors.Count)
            return sensors[index];
        return null;
    }

    public string GetDataSummary()
    {
        return $"📡 Capteurs: {sensors.Count}\n" +
               $"🚗 Flux total: {totalTrafficFlow:F0} véh/h\n" +
               $"⚠️ Incidents: {incidentCount}\n" +
               $"🌬️ Qualité air: {airQualityIndex:F0}%";
    }

    public string GetSensorReport(int sensorIndex)
    {
        var sensor = GetSensorData(sensorIndex);
        if (sensor == null) return "Capteur non trouvé";

        string status = sensor.hasIncident ? "⚠️ INCIDENT" : "✅ Normal";
        
        return $"📍 {sensor.location}\n" +
               $"ID: {sensor.sensorId}\n" +
               $"Véhicules: {sensor.vehicleCount:F0}\n" +
               $"Vitesse moy: {sensor.averageSpeed:F1} km/h\n" +
               $"Occupation: {sensor.occupancy:F0}%\n" +
               $"État: {status}";
    }
}
