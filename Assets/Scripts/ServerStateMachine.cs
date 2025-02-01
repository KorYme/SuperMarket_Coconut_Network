using System;
using System.Collections.Generic;
using System.Linq;
using ENet6;
using UnityEngine;
using static ENetServer;

// This enum must have a maximum of 16 possibilities (for serialization purpose)
public enum ServerStateType : byte
{
    WaitingForPlayersConnection, // Not enough players connected to launch a game
    WaitingForPlayersReady, // Waiting for all players to send a ReadyPacket (launch after some time not to wait disconnected player ?)(still need to determine this packet)
    LaunchingGame, // Simple timer sent to clients with the moment the game will be launched
    GameRunning, // Players connected at the beginning of this phase are playing, others are waiting for the game to end
    GameEnded, // Send Leaderboard to all players and play next state in X seconds
}


public class ServerStateMachine
{
    public ServerStateType StateType { get; private set; }
    private ENetServer server;
    
    public event Action<ServerStateType, ServerStateType> OnStateChanged;
    
    // States
    private WaitingForPlayersConnectionState waitingForPlayersConnectionState;
    private WaitingForPlayersReadyState waitingForPlayersReadyState;
    private LaunchingGameState launchingGameState;
    private GameRunningState gameRunningState;
    private GameEndedState gameEndedState;

    public ServerStateMachine(ENetServer server, ServerStateType initialState = ServerStateType.WaitingForPlayersConnection)
    {
        this.server = server;
        
        waitingForPlayersConnectionState = new WaitingForPlayersConnectionState(server, this);
        waitingForPlayersReadyState = new WaitingForPlayersReadyState(server, this);
        launchingGameState = new LaunchingGameState(server, this);
        gameRunningState = new GameRunningState(server, this);
        gameEndedState = new GameEndedState(server, this);
        
        StateType = initialState;
        GetState(StateType).StartState(StateType);
        Debug.Log($"Server state init at {StateType}.");
    }

    public void Update(float deltaTime)
    {
        GetState(StateType).Update(deltaTime);
    }

    public void ChangeState(ServerStateType newState)
    {
        if (newState == StateType) return;
        GetState(StateType).StopState(newState);
        ServerStateType oldState = StateType;
        StateType = newState;
        server.SendPacketToAllPeers(new ServerStateChangePacketData()
        {
            PreviousServerState = oldState,
            CurrentServerState = StateType,
        }, PacketFlags.Reliable);
        OnStateChanged?.Invoke(oldState, StateType);
        GetState(StateType).StartState(oldState);
        Debug.Log($"Server state changed from {oldState} to {StateType}.");
    }

    private ServerState GetState(ServerStateType state)
    {
        return state switch
        {
            ServerStateType.WaitingForPlayersConnection => waitingForPlayersConnectionState,
            ServerStateType.WaitingForPlayersReady => waitingForPlayersReadyState,
            ServerStateType.LaunchingGame => launchingGameState,
            ServerStateType.GameRunning => gameRunningState,
            ServerStateType.GameEnded => gameEndedState,
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
        };
    }

    public void Stop()
    {
        OnStateChanged = null;
    }
}

public abstract class ServerState
{
    protected ENetServer server;
    protected ServerStateMachine stateMachine;

    public abstract void StartState(ServerStateType previousState);

    public virtual void Update(float deltaTime){}

    public abstract void StopState(ServerStateType nextState);
}

public abstract class ServerPlayerReadyState : ServerState
{
    public override void StartState(ServerStateType previousState)
    {
        server.OnClientConnected += UpdateClientsReadyCount;
        server.OnClientDisconnected += UpdateClientsReadyCount;
        server.OnPlayerReadyPacketReceived += UpdateClientsReadyCount;
    }

    public override void StopState(ServerStateType nextState)
    {
        server.OnClientConnected -= UpdateClientsReadyCount;
        server.OnClientDisconnected -= UpdateClientsReadyCount;
        server.OnPlayerReadyPacketReceived -= UpdateClientsReadyCount;
    }

    protected void UpdateClientsReadyCount(PlayerReadyPacketData _) => UpdateClientsReadyCount();
    
    protected void UpdateClientsReadyCount()
    {
        ReadyPlayersCountPacketData playersReadyPacketData = new ReadyPlayersCountPacketData()
        {
            NumberOfPlayers = (uint)server.Clients.Count,
            NumberOfReadyPlayers = (uint)server.Clients.Sum(kvp => kvp.Value.IsReadyToPlay ? 1 : 0),
        };
        server.SendPacketToAllPeers(playersReadyPacketData, PacketFlags.Reliable);
    }
}

public class WaitingForPlayersConnectionState : ServerState
{
    public WaitingForPlayersConnectionState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        server.OnClientConnected += OnClientConnected;
    }

    public override void StopState(ServerStateType nextState)
    {
        server.OnClientConnected -= OnClientConnected;
    }
    
    private void OnClientConnected()
    {
        if (server.Clients.Count >= NetworkConstants.MINIMUM_PLAYERS_READY)
        {
            stateMachine.ChangeState(ServerStateType.WaitingForPlayersReady);
        }
    }
}

public class WaitingForPlayersReadyState : ServerPlayerReadyState
{
    public WaitingForPlayersReadyState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        server.OnClientDisconnected += OnClientDisconnected;
        server.OnPlayerReadyPacketReceived += OnPlayerReadyPacketReceived;
    }

    public override void StopState(ServerStateType nextState)
    {
        server.OnClientDisconnected -= OnClientDisconnected;
        server.OnPlayerReadyPacketReceived -= OnPlayerReadyPacketReceived;
    }
    
    private void OnPlayerReadyPacketReceived(PlayerReadyPacketData data)
    {
        if (!data.IsReady)
        {
            // PlaySoundOnAllClients(SoundManager.SoundType.PlayerUnreadySound, false);
            return;
        }
        // PlaySoundOnAllClients(SoundManager.SoundType.PlayerReadySound, false);

        if (server.Clients.Count >= NetworkConstants.MINIMUM_PLAYERS_READY 
            && server.Clients.All(kvp => kvp.Value.IsReadyToPlay || (kvp.Key == data.PlayerId && data.IsReady)))
        {
            stateMachine.ChangeState(ServerStateType.LaunchingGame);
        }
    }
    
    private void OnClientDisconnected()
    {
        if (server.Clients.Count < NetworkConstants.MINIMUM_PLAYERS_READY)
        {
            stateMachine.ChangeState(ServerStateType.WaitingForPlayersConnection);
        }
    }
}

public class LaunchingGameState : ServerPlayerReadyState
{
    private float timeElapsed;
    
    public LaunchingGameState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        server.OnClientDisconnected += OnClientDisconnected;
        server.OnPlayerReadyPacketReceived += OnPlayerReadyPacket;
        timeElapsed = NetworkConstants.LAUNCHING_TIME_SECONDS;
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        timeElapsed -= deltaTime;
        if (timeElapsed < 0)
        {
            stateMachine.ChangeState(ServerStateType.GameRunning);
        }
    }

    public override void StopState(ServerStateType nextState)
    {
        server.OnClientDisconnected -= OnClientDisconnected;
        server.OnPlayerReadyPacketReceived -= OnPlayerReadyPacket;
    }
    
    private void OnClientDisconnected()
    {
        if (server.Clients.Count < NetworkConstants.MINIMUM_PLAYERS_READY)
        {
            stateMachine.ChangeState(ServerStateType.WaitingForPlayersConnection);
        }
    }

    private void OnPlayerReadyPacket(PlayerReadyPacketData data)
    {
        if (!data.IsReady)
        {
            stateMachine.ChangeState(ServerStateType.WaitingForPlayersReady);
        }
    }
}

public class GameRunningState : ServerState
{
    private float timeElapsed;
    
    public GameRunningState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        // Spawn all players
        foreach (KeyValuePair<uint, ClientData> kvp in server.Clients)
        {
            Player player = PlayersManager.Instance.AddNewPlayer(kvp.Key, kvp.Value.PlayerName);
            if (player)
            {
                PlayerSpawnPacketData data = new PlayerSpawnPacketData()
                {
                    InitialState = player.GetPlayerState(),
                    PlayerName = kvp.Value.PlayerName,
                };
                server.SendPacketToAllPeers(data, PacketFlags.Reliable);
            }
        }
        timeElapsed = NetworkConstants.GAME_TIME_SECONDS;
        ItemsManager.Instance.AddCashRegisterItemDependingOnPlayersNumber();
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        timeElapsed -= deltaTime;
        if (timeElapsed < 0)
        {
            stateMachine.ChangeState(ServerStateType.GameEnded);
        }
    }

    public override void StopState(ServerStateType nextState)
    {
    }
}

public class GameEndedState : ServerState
{
    private float timeElapsed;
    
    public GameEndedState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        PlayersManager.Instance.SendLeaderboardData();
        PlayersManager.Instance.DespawnAllPlayers();
        timeElapsed = NetworkConstants.END_GAME_TIME_SECONDS;
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        timeElapsed -= deltaTime;
        if (timeElapsed <= 0)
        {
            if (server.Clients.Count < NetworkConstants.MINIMUM_PLAYERS_READY)
            {
                stateMachine.ChangeState(ServerStateType.WaitingForPlayersConnection);
            }
            else
            {
                stateMachine.ChangeState(ServerStateType.WaitingForPlayersReady);
            }
        }
    }

    public override void StopState(ServerStateType nextState)
    {
    }
}