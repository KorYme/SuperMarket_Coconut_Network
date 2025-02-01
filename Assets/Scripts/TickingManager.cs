using ENet6;
using UnityEngine;

public abstract class TickingManager : MonoBehaviour
{
    protected float networkTickTimer;
    protected float physicsTickTimer;

    protected virtual void OnEnable()
    {
        foreach (BasicManager manager in BasicManager.AllManagers)
        {
            manager.OnPacketSend += OnPacketSend;
        }
    }

    protected virtual void FixedUpdate()
    {
        physicsTickTimer += Time.fixedDeltaTime;
        if (physicsTickTimer >= NetworkConstants.PHYSICS_UPDATE_RATE)
        {
            physicsTickTimer -= NetworkConstants.PHYSICS_UPDATE_RATE;
            
            // All physics ticks functions here
            PhysicsTick(NetworkConstants.PHYSICS_UPDATE_RATE);
        }
        
        networkTickTimer += Time.fixedDeltaTime;
        if (networkTickTimer >= NetworkConstants.NETWORK_UPDATE_RATE)
        {
            networkTickTimer -= NetworkConstants.NETWORK_UPDATE_RATE;
            
            // All network ticks functions here
            NetworkTick(NetworkConstants.NETWORK_UPDATE_RATE);
        }
    }
    
    protected abstract void PhysicsTick(float deltaTime);
    
    protected abstract void NetworkTick(float deltaTime);

    protected abstract void OnPacketSend(SerializablePacketData data, PacketFlags packetFlags = PacketFlags.Reliable);
}
