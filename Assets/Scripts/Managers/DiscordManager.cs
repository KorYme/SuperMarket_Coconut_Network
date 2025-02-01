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

            // Register callbacks for join and spectate events.
            activityManager.OnActivityJoin += OnActivityJoin;
            activityManager.OnActivitySpectate += OnActivitySpectate;
            activityManager.OnActivityJoinRequest += OnActivityJoinRequest;

            // Set an initial activity (if desired).
            //UpdateIdleActivity();
            StartGameSession();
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
            //Assets = {
            //    LargeImage = "game_logo",  // Ensure this matches an asset uploaded to Discord.
            //    LargeText = "My Unity Game"
            //}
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
        currentJoinSecret = Guid.NewGuid().ToString("N"); // e.g., "d9b2d63d3e4f4c1eb1a2a3f5e6d789ab"

        var activityManager = discord.GetActivityManager();
        var activity = new Activity
        {
            State = "In Lobby",
            Details = "Hosting a game session",
            Timestamps = { Start = DateTimeOffset.Now.ToUnixTimeSeconds() },
            //Assets = {
            //    LargeImage = "game_logo",
            //    LargeText = "My Unity Game"
            //},
            // Party details allow Discord to show group size info.
            Party = {
                Id = "party_" + Guid.NewGuid().ToString("N"),
                Size = { CurrentSize = 1, MaxSize = (int)NetworkConstants.MAX_PLAYERS_NUMBER }
            },
            // Secrets allow others to join your game via Discord.
            Secrets = {
                Join = currentJoinSecret,
                // Optionally, you can also specify a spectate secret.
                Spectate = "spectate_" + Guid.NewGuid().ToString("N")
            }
        };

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

    /// <summary>
    /// Called when a user clicks the join invite in Discord.
    /// </summary>
    /// <param name="secret">The join secret passed from Discord.</param>
    private void OnActivityJoin(string secret)
    {
        #region OLDCODE
        //Debug.Log("Received join request with secret: " + secret);
        //// Check if the secret matches your current game session.
        //if (!string.IsNullOrEmpty(secret))
        //{
        //    User user = discord.GetUserManager().GetCurrentUser();
        //    Debug.Log("User " + user.Username + " is trying to join the game session.");
        //    // TODO: Implement logic to connect the friend to your running game session.
        //    var activityManager = discord.GetActivityManager();
        //    activityManager.SendRequestReply(user.Id, ActivityJoinRequestReply.Yes, (result) => {
        //        if (result == Result.Ok)
        //        {
        //            Debug.Log("Accepted join request from " + user.Username);
        //            // Optionally send additional connection data back to the joining client via your network.
        //        }
        //        else
        //        {
        //            Debug.LogError("Failed to accept join request: " + result);
        //        }
        //    });

        //    Debug.Log("Join secret valid. Connecting user to the game session...");
        //    // For example: NetworkManager.Instance.ConnectToSession(serverInfo);
        //}
        //else
        //{
        //    Debug.LogWarning("Received join secret does not match any active game session.");
        //}
        #endregion

        var lobbyManager = discord.GetLobbyManager();
        lobbyManager.ConnectLobbyWithActivitySecret(secret, (Result result, ref Lobby lobby) =>
        {
            if (result == Result.Ok)
            {
                Debug.Log("Connected to lobby " + lobby.Id);
                UpdateActivity(discord, lobby);
            }
            else
            {
                Debug.LogError("Failed to connect to lobby: " + result);
            }
        });
    }

    /// <summary>
    /// Called when a user clicks the spectate invite in Discord.
    /// </summary>
    /// <param name="secret">The spectate secret passed from Discord.</param>
    private void OnActivitySpectate(string secret)
    {
        Debug.Log("Received spectate request with secret: " + secret);
        // TODO: Implement spectate logic (e.g., connect as a spectator).
    }

    /// <summary>
    /// Called when another user sends a join request.
    /// </summary>
    /// <param name="user">The user requesting to join.</param>
    private void OnActivityJoinRequest(ref User user)
    {
        string username = user.Username + "#" + user.Discriminator;
        Debug.Log($"Join request received from {user.Username}#{user.Discriminator}");
        // Optionally, automatically accept the join request.
        var activityManager = discord.GetActivityManager();
        activityManager.SendRequestReply(user.Id, ActivityJoinRequestReply.Yes, (result) =>
        {
            if (result == Result.Ok)
            {
                Debug.Log("Accepted join request from " + username);
            }
            else
            {
                Debug.LogError("Failed to accept join request: " + result);
            }
        });
    }

    #endregion

    private void OnApplicationQuit()
    {
        // Dispose the Discord instance when the application quits.
        discord?.Dispose();
        discord = null;
    }

    /// <summary>
    /// Fetches the avatar of a user.
    /// </summary>
    /// <param name="imageManager">The image manager instance.</param>
    /// <param name="userID">The user ID.</param>
    private void FetchAvatar(Discord.ImageManager imageManager, long userID)
    {
        imageManager.Fetch(Discord.ImageHandle.User(userID), (result, handle) =>
        {
            if (result == Discord.Result.Ok)
            {
                // You can also use GetTexture2D within Unity.
                // These return raw RGBA.
                var data = imageManager.GetData(handle);
                Debug.Log("Image updated " + handle.Id + " " + data.Length);
            }
            else
            {
                Debug.LogError("Image error " + handle.Id);
            }
        });
    }

    /// <summary>
    /// Updates the user's activity for the game.
    /// </summary>
    /// <param name="discord">The Discord instance.</param>
    /// <param name="lobby">The lobby instance.</param>
    private void UpdateActivity(Discord.Discord discord, Discord.Lobby lobby)
    {
        var activityManager = discord.GetActivityManager();
        var lobbyManager = discord.GetLobbyManager();

        var activity = new Discord.Activity
        {
            State = "In Lobby",
            Details = "In a lobby : " + lobby.OwnerId,
            Timestamps =
            {
                Start = 5,
                End = 6,
            },
            Party = {
               Id = lobby.Id.ToString(),
               Size = {
                    CurrentSize = lobbyManager.MemberCount(lobby.Id),
                    MaxSize = (int)lobby.Capacity,
                },
            },
            Secrets = {
                Join = lobbyManager.GetLobbyActivitySecret(lobby.Id),
            },
            Instance = true,
        };

        activityManager.UpdateActivity(activity, result =>
        {
            Debug.Log("Update Activity " + result);

            // Send an invite to another user for this activity.
            // Receiver should see an invite in their DM.
            // Use a relationship user's ID for this.
            // activityManager
            //   .SendInvite(
            //       364843917537050624,
            //       Discord.ActivityActionType.Join,
            //       "",
            //       inviteResult =>
            //       {
            //           Debug.Log("Invite " + inviteResult);
            //       }
            //   );
        });
    }
}
