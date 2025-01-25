using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkInitializer : MonoBehaviour
{
    [SerializeField] private ENetClient netClient;
    [SerializeField] private ENetServer netServer;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private string menuSceneName;
    [SerializeField] private string gameSceneName;

    private void Awake()
    {
        SceneManager.LoadScene(gameSceneName, LoadSceneMode.Additive);
    }

    public void StartClient()
    {
        ENetClient client = Instantiate(netClient);
        if (client.Connect(inputField.text))
        {
            DontDestroyOnLoad(client.gameObject);
            SceneManager.UnloadSceneAsync(menuSceneName);
        }
        else
        {
            Destroy(client.gameObject);
        }
    }

    public void StartServer()
    {
        ENetServer server = Instantiate(netServer);
        if (server.StartServer())
        {
            DontDestroyOnLoad(server.gameObject);
            SceneManager.UnloadSceneAsync(menuSceneName);
        }
        else
        {
            Destroy(server.gameObject);
        }
    }
}
