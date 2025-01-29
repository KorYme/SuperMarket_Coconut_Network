using System;
using System.Linq;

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
    
    // States
    private WaitingForPlayersConnectionState waitingForPlayersConnectionState;
    private WaitingForPlayersReadyState waitingForPlayersReadyState;
    private LaunchingGameState launchingGameState;
    private GameRunningState gameRunningState;
    private GameEndedState gameEndedState;

    public ServerStateMachine(ENetServer server, ServerStateType initialState = ServerStateType.WaitingForPlayersConnection)
    {
        waitingForPlayersConnectionState = new WaitingForPlayersConnectionState(server, this);
        waitingForPlayersReadyState = new WaitingForPlayersReadyState(server, this);
        launchingGameState = new LaunchingGameState(server, this);
        gameRunningState = new GameRunningState(server, this);
        gameEndedState = new GameEndedState(server, this);
        
        StateType = initialState;
        GetState(StateType).StartState(StateType);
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
        GetState(StateType).StartState(oldState);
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
}

public abstract class ServerState
{
    protected ENetServer server;
    protected ServerStateMachine stateMachine;

    public abstract void StartState(ServerStateType previousState);

    public virtual void Update(float deltaTime){}

    public abstract void StopState(ServerStateType nextState);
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
        // Show UI for clients to ask the to wait for players to connect
    }

    public override void StopState(ServerStateType nextState)
    {
        server.OnClientConnected -= OnClientConnected;
        // Hide UI for clients to ask the to wait for players to connect
    }
    
    private void OnClientConnected()
    {
        if (server.Clients.Count > NetworkConstants.MINIMUM_PLAYERS_READY)
        {
            stateMachine.ChangeState(ServerStateType.WaitingForPlayersReady);
        }
    }
}

public class WaitingForPlayersReadyState : ServerState
{
    public WaitingForPlayersReadyState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        if (previousState == ServerStateType.WaitingForPlayersConnection)
        {
            // Display UI with ready button for all clients
        }
        if (previousState != ServerStateType.LaunchingGame)
        {
            foreach (var kvp in server.Clients)
            {
                kvp.Value.IsReadyToPlay = false;
            }
        }
        server.OnPlayerReadyPacketReceived += OnPlayerReadyPacketReceived;
    }

    public override void StopState(ServerStateType nextState)
    {
        if (nextState == ServerStateType.WaitingForPlayersConnection)
        {
            // Hide UI with ready button for all clients
        }
        server.OnPlayerReadyPacketReceived -= OnPlayerReadyPacketReceived;
    }
    
    private void OnPlayerReadyPacketReceived(PlayerReadyPacketData data)
    {
        if (!data.IsReady) return;
        if (server.Clients.Count > NetworkConstants.MINIMUM_PLAYERS_READY 
            && server.Clients.All(kvp => kvp.Value.IsReadyToPlay))
        {
            stateMachine.ChangeState(ServerStateType.LaunchingGame);
        }
    }
}

public class LaunchingGameState : ServerState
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
        timeElapsed = NetworkConstants.LAUNCHING_TIMER;
    }

    public override void Update(float deltaTime)
    {
        timeElapsed -= deltaTime;
        if (timeElapsed < 0)
        {
            stateMachine.ChangeState(ServerStateType.GameRunning);
        }
    }

    public override void StopState(ServerStateType nextState)
    {
        if (nextState == ServerStateType.GameRunning)
        {
            // Hide UI with ready button for all clients
        }
        server.OnClientDisconnected -= OnClientDisconnected;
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
    public GameRunningState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        // Spawn all players
        
    }

    public override void StopState(ServerStateType nextState)
    {
        // Despawn players
    }
}

public class GameEndedState : ServerState
{
    public GameEndedState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        // Show leaderboard
        if (server.Clients.Count < NetworkConstants.MINIMUM_PLAYERS_READY)
        {
            stateMachine.ChangeState(ServerStateType.WaitingForPlayersConnection);
        }
        else
        {
            stateMachine.ChangeState(ServerStateType.WaitingForPlayersReady);
        }
    }

    public override void StopState(ServerStateType nextState)
    {
        // Hide Leader board
    }
}