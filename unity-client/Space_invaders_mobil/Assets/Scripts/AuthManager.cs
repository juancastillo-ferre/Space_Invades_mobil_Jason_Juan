using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class AuthManager : MonoBehaviour
{
    [Header("Backend Spring boot")]
    [SerializeField] private string backUrl = "http://localhost:8080/api/auth";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Referencias ui")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private Button submitButton;
    [SerializeField] private TMP_Text submitButtonText;
    [SerializeField] private Button toggleModeButton;
    [SerializeField] private TMP_Text toggleButtonText;

    private bool isRegisterMode = false;

    [Serializable]
    private class AuthRequest
    {
        public string username;
        public string email;
        public string password;
    }

    [Serializable]
    private class AuthResponse 
    {
        public string token;
    }

    // Start is called before the first frame update
    void Start()
    {
        feedbackText.text = "";
        submitButton.onClick.AddListener(OnSubmitClicked);
        toggleModeButton.onClick.AddListener(OnToggleClicked);
        UpdateFormUI();
    }

    private void OnToggleClicked()
    {
        isRegisterMode = !isRegisterMode;
        feedbackText.text = "";
        UpdateFormUI();
    }

    private void UpdateFormUI()
    {
        emailInput.gameObject.SetActive(isRegisterMode);
        titleText.text = isRegisterMode ? "Registro" : "Iniciar sesion";
        submitButtonText.text = isRegisterMode ? "Crear cuenta" : "Entrar";
        toggleButtonText.text = isRegisterMode ? "Ya tengo cuenta" : "¿No tienes cuenta? Regístrate";
    }

    private void OnSubmitClicked()
    {
        feedbackText.text = "";

        string user = usernameInput.text.Trim();
        string email = emailInput.text;
        string pswd = passwordInput.text.Trim();

        if (string.IsNullOrEmpty(user)||string.IsNullOrEmpty(pswd) 
            || isRegisterMode && string.IsNullOrEmpty(email))
        {
            feedbackText.text = "Completa todos los campos obligatorios.";
            return;
        }

        string endpoint = isRegisterMode ? $"{backUrl}/register" : $"{backUrl}/login";
        var payload = new AuthRequest 
        {
            username = user,
            email =  isRegisterMode ? email : null,
            password = pswd
        };

        StartCoroutine(SendAuthRequest(endpoint, JsonUtility.ToJson(payload)));
    }

    private IEnumerator SendAuthRequest(string url, string body)
    {
        submitButton.interactable = false;
        toggleModeButton.interactable = false;

        using var request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-type", "application/json");
        request.timeout = 10;

        yield return request.SendWebRequest();

        submitButton.interactable = true;
        toggleModeButton.interactable = true;



        if(request.result == UnityWebRequest.Result.Success && request.responseCode == 200)
        {
            AuthResponse data = JsonUtility.FromJson<AuthResponse>(request.downloadHandler.text);
            if(data != null && !string.IsNullOrEmpty(data.token))
            {
                SessionMemory.SetToken(data.token);
                SceneManager.LoadScene(mainMenuSceneName);
            }
            else
            {
                feedbackText.text = "Respuesta inválida del servidor (sin token).";
            }
            else if (request.result == UnityWebRequest.Result.ConnectionError)
            {
                feedbackText.text = "No se pudo conectar con el servidor. Revisa la conexión.";
            }
            else
            {
                feedbackText.text = isRegisterMode
                ? "No se pudo completar el registro. Revisa los datos."
                : "Usuario o contraseña incorrectos.";
            }
        }
    }
}
