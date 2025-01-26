using UnityEngine;

public abstract class TickingManager : MonoBehaviour
{
    protected float networkTickTimer;
    protected float physicsTickTimer;
    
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
}
