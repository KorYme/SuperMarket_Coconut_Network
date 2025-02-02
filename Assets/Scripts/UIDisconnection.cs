using UnityEngine;
using UnityEngine.SceneManagement;

public class UIDisconnection : MonoBehaviour
{
    private ENetClient m_ENetClient;
    
    public void OnClickDisconnection()
    {
        m_ENetClient = FindFirstObjectByType<ENetClient>();
        if (m_ENetClient == null)
        {
            Debug.LogWarning("No ENetClient found, you must be the server.");
            return;
        }
        if (m_ENetClient.serverPeer.HasValue)
        {
            m_ENetClient.serverPeer.Value.DisconnectLater(0);
            Destroy(m_ENetClient.gameObject);
            SceneManager.LoadScene("MenuScene");
        }

        DiscordManager.Instance.UpdateIdleActivity();
    }
}
