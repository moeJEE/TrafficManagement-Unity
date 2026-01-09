# 🏙️ Smart City Traffic Simulation (Unity)

A comprehensive traffic simulation project built with Unity, featuring autonomous vehicles, pedestrians, traffic light systems, and simulated IoT data.

## 🌟 Features

### 🚗 Traffic System
- **Autonomous Vehicles**: AI-driven cars that follow waypoints and respect traffic rules.
- **Pedestrians**: Simulated crowd movement with waypoint navigation.
- **Traffic Lights**: Dynamic traffic light control system with adjustable timings.

### 📊 Management & UI
- **Dashboard**: Real-time statistics (Vehicle count, Pedestrian count, Congestion level, Average speed).
- **Interaction**: Click to select vehicles/pedestrians/traffic lights.
- **Follow Mode**: Camera tracking for individual vehicles.
- **IoT Simulation**: Background simulation of 8 IoT sensors collecting data (Flow, Speed, Air Quality, Incidents).

### 🎮 Controls

| Key / Action | Function |
|--------------|----------|
| **Left Click** | Select Object (Vehicle, Pedestrian, Traffic Light) |
| **Right Click** | Deselect |
| **C** | Switch Camera View |
| **P** | Pause / Resume Simulation |
| **+ / -** | Increase / Decrease Simulation Speed |

## 🛠️ Technical Architecture

The project uses a Manager-based architecture:

- **`GameSetup.cs`**: Auto-initializes the scene, creates Managers and UI.
- **`TrafficManager.cs`**: Central hub for traffic statistics and global state.
- **`InteractionManager.cs`**: Handles user input (Raycasting) and object selection.
- **`UIManager.cs`**: Manages the dashboard, panels, and visual feedback.
- **`DataManager.cs`**: Simulates IoT sensor data generation.
- **`cameraSwitch.cs`**: Handles multiple camera views and follow mode logic.

## 🚀 Getting Started

1. Open the project in **Unity 2022.3+**.
2. Open the scene `Assets/Scenes/trafikVeYayalar.unity`.
3. Ensure there is an empty GameObject named **GameController** with the `GameSetup` script attached.
4. Press **Play**.

## 📝 License

This project is open-source and available under the MIT License.
