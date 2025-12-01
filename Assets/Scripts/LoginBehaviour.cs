using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using TMPro;

public class LoginBehaviour : MonoBehaviour
{
    [SerializeField]
    public TMP_InputField username;
    [SerializeField]
    public TMP_InputField password;
    [SerializeField]
    public GameObject loginButton;
    [SerializeField]
    public TextMeshProUGUI debugText;

    public void OnSelectEntered()
    {
        if (ValidateCredentials(username.text, password.text))
        {
            Debug.Log("Login successful!");
            debugText.text = "Login successful!";
            debugText.color = Color.green;
            SceneManager.LoadScene("BasicScene 1");
        }
        else
        {
            Debug.Log("Missing Username or Password.");
            debugText.text = "Missing Username or Password.";
            debugText.color = Color.red;
        }
    }

    bool ValidateCredentials(string username, string password)
    {
        // Placeholder for actual validation logic
        return username != "" && password != "";
    }
}
