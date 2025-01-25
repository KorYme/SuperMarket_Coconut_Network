using UnityEngine;

/// <summary>
/// Class used to bind functions from the game to the ENetServer
/// These calls are not made in EnetServer to split network logic from game logic and keep the ENetServer as clear as possible
/// </summary>
public class ServerBinder : MonoBehaviour
{
    [SerializeField] private ENetServer server;

    private void OnEnable()
    {
        
    }
    
    private void OnDisable()
    {
    }
}
