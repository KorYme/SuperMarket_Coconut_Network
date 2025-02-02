using System;
using System.Linq;
using System.Text;
using UnityEngine;
using Discord; // Ensure you have the Discord Game SDK package imported

/// <summary>
/// A Discord Manager that shows how to use join secrets in Discord Rich Presence
/// so that friends can join your game session via an invite.
/// </summary>
public class DiscordManager : MonoBehaviour
{
    public static DiscordManager Instance { get; private set; }
    private Discord.Discord discord;

    // Replace with your Discord application's client ID.
    [SerializeField]
    private long clientID = 1335279762280681597; // <-- Updated with your actual Client ID

    private int playerCount;

    // This variable stores the current join secret for your game session.
    private string currentJoinSecret = string.Empty;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeDiscord();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Initialize the Discord SDK and register callbacks.
    /// </summary>
    private void InitializeDiscord()
    {
        try
        {
            discord = new Discord.Discord(clientID, (ulong)CreateFlags.Default);
            Debug.Log("Discord SDK initialized.");

            var activityManager = discord.GetActivityManager();

            // Set an initial activity (if desired).
            UpdateIdleActivity();
            //StartGameSession();
        }
        catch (Exception ex)
        {
            Debug.LogError("Failed to initialize Discord SDK: " + ex.Message);
        }
    }

    private void Update()
    {
        // Run Discord callbacks every frame.
        discord?.RunCallbacks();
        // Debug.Log("Secret : " + currentJoinSecret);
    }

    public void UpdateActivityOnPlayerCountChange(ReadyPlayersCountPacketData packet = null)
    {
        if (packet != null)
        {
            playerCount = (int)packet.NumberOfPlayers;
        }
        var activityManager = discord.GetActivityManager();

        var activity = new Activity
        {
            State = "In Lobby",
            Details = "Waiting For Other Players",
            Timestamps = { Start = DateTimeOffset.Now.ToUnixTimeSeconds() },
            Party = {
                Id = "apagnan",
                Size = { CurrentSize = playerCount,
                 MaxSize = (int)NetworkConstants.MAX_PLAYERS_NUMBER }
            },
        };

        activityManager.UpdateActivity(activity, (result) =>
        {
            if (result == Result.Ok)
            {
                Debug.Log("play activity updated successfully!");
            }
            else
            {
                Debug.LogError("Failed to update play activity: " + result);
            }
        });
    }

    public void UpdateActivityOnGameStarted()
    {
        var activityManager = discord.GetActivityManager();
        var activity = new Activity
        {
            State = "In Game",
            Details = "Playing the game",
            Timestamps = { Start = DateTimeOffset.Now.ToUnixTimeSeconds() },
            Party = {
                Id = "apagnan",
                Size = { CurrentSize = playerCount,
                    MaxSize = (int)NetworkConstants.MAX_PLAYERS_NUMBER }
            },
        };

        activityManager.UpdateActivity(activity, (result) =>
        {
            if (result == Result.Ok)
            {
                Debug.Log("play activity updated successfully!");
            }
            else
            {
                Debug.LogError("Failed to update play activity: " + result);
            }
        });
    }

    /// <summary>
    /// Updates Discord Rich Presence with an idle activity.
    /// </summary>
    public void UpdateIdleActivity()
    {
        var activityManager = discord.GetActivityManager();

        var activity = new Activity
        {
            State = "Idle",
            Details = "Not in a game",
            Timestamps = { Start = DateTimeOffset.Now.ToUnixTimeSeconds() },
        };

        activityManager.UpdateActivity(activity, (result) =>
        {
            if (result == Result.Ok)
            {
                Debug.Log("Idle activity updated successfully!");
            }
            else
            {
                Debug.LogError("Failed to update idle activity: " + result);
            }
        });
    }

    /// <summary>
    /// Call this method when you start your game session (server).
    /// It will create a join secret and update the Discord activity so others can join.
    /// </summary>
    public void StartGameSession()
    {
        // Generate a unique join secret.
        // In a production scenario, you might generate a secure, unique token.
        LobbyManager lobbyManager = discord.GetLobbyManager();
        currentJoinSecret = Guid.NewGuid().ToString("N"); // e.g., "d9b2d63d3e4f4c1eb1a2a3f5e6d789ab"

        var activityManager = discord.GetActivityManager();
        var activity = new Activity
        {
            State = "In Lobby",
            Details = "Waiting For Other Players",
            Timestamps = { Start = DateTimeOffset.Now.ToUnixTimeSeconds() },
            Party = {
                Id = "party_" + Guid.NewGuid().ToString("N"),
                Size = { CurrentSize = 1, MaxSize = (int)NetworkConstants.MAX_PLAYERS_NUMBER }
            },
        };

        //CreateLobby();

        activityManager.UpdateActivity(activity, (result) =>
        {
            if (result == Result.Ok)
            {
                Debug.Log("Game session started and activity updated successfully! Join Secret: " + currentJoinSecret);
            }
            else
            {
                Debug.LogError("Failed to update activity for game session: " + result);
            }
        });
    }

    /// <summary>
    /// Call this method when your game session ends.
    /// It clears the current activity and resets the join secret.
    /// </summary>
    public void EndGameSession()
    {
        currentJoinSecret = string.Empty;
        var activityManager = discord.GetActivityManager();
        activityManager.ClearActivity((result) =>
        {
            if (result == Result.Ok)
            {
                Debug.Log("Game session ended and activity cleared.");
            }
            else
            {
                Debug.LogError("Failed to clear activity: " + result);
            }
        });
    }

    #region Discord Callback Handlers

    #endregion

    private void OnApplicationQuit()
    {
        // Dispose the Discord instance when the application quits.
        discord?.Dispose();
        discord = null;
    }

    /// <summary>
    /// Updates the user's activity for the game.
    /// </summary>
    /// <param name="discord">The Discord instance.</param>
    /// <param name="lobby">The lobby instance.</param>
    private void UpdateActivity(Discord.Discord discord)
    {
        var activityManager = discord.GetActivityManager();
        var lobbyManager = discord.GetLobbyManager();

        var activity = new Discord.Activity
        {
            State = "In Lobby",
            Details = "In a lobby : ",
            Timestamps =
            {
                Start = DateTimeOffset.Now.ToUnixTimeSeconds(),
            },
            Party = {
               Size = {
                    CurrentSize = 1,
                    MaxSize = 16,
                },
            },
            Instance = true,
        };

        activityManager.UpdateActivity(activity, result =>
        {
            Debug.Log("Update Activity " + result);
        });
    }
}