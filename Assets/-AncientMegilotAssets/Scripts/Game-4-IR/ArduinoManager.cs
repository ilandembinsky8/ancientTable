using System;
using System.IO;
using System.IO.Ports;
using UnityEngine;

public class ArduinoManager : MonoBehaviour
{
    [Header("Serial Port Settings")]
    [SerializeField] private int potentiometerValue;
    [SerializeField] private string fallbackPortName = "COM9";
    [SerializeField] private string activePortName;

    //properties
    public static ArduinoManager Instance { get; private set; }// Singleton instance
    public int PotentiometerValue => potentiometerValue;
    public float NormalizedValue => potentiometerValue / 1023f;
    public bool HasReading { get; private set; }

    //private variables
    private SerialPort _port;
    private string _receivedText = "";

    [Serializable]
    private class ArduinoSettings
    {
        public string portName;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        //DontDestroyOnLoad(gameObject);//it's on comment because it will all be on the same scene for now.
    }

    private void OnEnable()
    {
        HasReading = false;
        _receivedText = "";

        activePortName = LoadPortName();

        try
        {
            _port = new SerialPort(activePortName, 9600);
            _port.Open();
            Debug.Log($"Arduino connected on {activePortName}.", this);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Could not connect to {activePortName}: {exception.Message}", this);
            enabled = false;
        }
    }

    private void OnDisable()
    {
        if (_port == null)
            return;

        HasReading = false;

        try
        {
            _port.Dispose();
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Could not close serial port: " + exception.Message);
        }
        finally
        {
            _port = null;
        }
    }

    private void Update()
    {
        if (_port == null || !_port.IsOpen)
            return;

        try
        {
            _receivedText += _port.ReadExisting();

            int newlineIndex;

            while ((newlineIndex = _receivedText.IndexOf('\n')) >= 0)
            {
                string line = _receivedText.Substring(0, newlineIndex).Trim();
                _receivedText = _receivedText.Substring(newlineIndex + 1);

                if (int.TryParse(line, out int value) && value >= 0 && value <= 1023)
                {
                    potentiometerValue = value;
                    HasReading = true;
                }
            }
        }
        catch (Exception exception)
        {
            Debug.LogError("Arduino read failed: " + exception.Message);
            enabled = false;
        }
    }

    private string LoadPortName()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "arduino.json");

        if (!File.Exists(path))
            return fallbackPortName;

        try
        {
            var settings = JsonDataLoader.Parse<ArduinoSettings>(File.ReadAllText(path), path);
            return string.IsNullOrWhiteSpace(settings.portName) ? fallbackPortName : settings.portName.Trim();
        }
        catch (IOException exception)
        {
            Debug.LogWarning($"Could not read Arduino settings. Using {fallbackPortName}. {exception.Message}", this);
            return fallbackPortName;
        }
        catch (UnauthorizedAccessException exception)
        {
            Debug.LogWarning($"Could not access Arduino settings. Using {fallbackPortName}. {exception.Message}", this);
            return fallbackPortName;
        }
    }
}
