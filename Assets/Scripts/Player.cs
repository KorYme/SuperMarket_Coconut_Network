using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private struct PredictedInputs
    {
        public uint InputIndex { get; set; }
        public PlayerStatePacketData State { get; set; }
    }
    
    public readonly int RunningBoolHash = Animator.StringToHash("isRunning");
    
    [Header("Rigidbody parameters")]
    [SerializeField] private Rigidbody rb;
    [SerializeField, Min(0f)] private float speed = 1;
    [SerializeField] private Animator animator;
    [SerializeField] private SkinnedMeshRenderer meshRenderer;
    [SerializeField] private LayerMask attackLayerMask;
    private GameObject item;
    private ItemSpawner.ItemType currentItemType;
    private float attackCooldown = 2.0f;
    private float lastAttackTime = -2.0f;

    private Vector3 moveDir;

    private uint inputIndex;
    private bool isBeingPredicted;
    private List<PredictedInputs> predictedInputs = new List<PredictedInputs>();

    #region PROPERTIES
    public uint PlayerID { get; set; }
    public string PlayerName { get; set; }
    public int Score { get; set; }
    
    private int skinMaterialId;
    public int SkinMaterialId 
    { 
        get => skinMaterialId; 
        set 
        {
            skinMaterialId = value;
            OnSkinMaterialIdChanged(value);
        }
    }
    public ItemSpawner.ItemType CurrentSpawnerType { get; set; }
    public ItemSpawner.ItemType CurrentItemType
    {
        get => currentItemType;
        set
        {
            currentItemType = value;
            OnCurrentItemTypeChanged(value);
        }
    }

    public bool AlreadyHasItem => CurrentItemType != ItemSpawner.ItemType.NONE;
    public uint CurrentCashRegisterId { get; set; }
    public bool IsInCashResgisterRange => CurrentCashRegisterId != 0;
    #endregion

    #region CLIENT_METHODS
    public void UpdateState(PlayerStatePacketData playerStatePacketData)
    {
        if (isBeingPredicted)
        {
            // We remove all inputs already treated by server
            while (predictedInputs.Count > 0 && predictedInputs[0].InputIndex < playerStatePacketData.InputIndex)
            {
                predictedInputs.RemoveAt(0);
            }
            PredictedInputs predictedInput = predictedInputs.Find(
                x => x.InputIndex == playerStatePacketData.InputIndex);
            // Check if it should be reconciliate
            if (predictedInput.InputIndex == default(uint) 
                || predictedInput.State.Compare(playerStatePacketData))
            {
                ApplyState(playerStatePacketData);
                foreach (PredictedInputs predictedState in predictedInputs)
                {
                    moveDir = predictedState.State.MoveDir;
                    ApplyMovement(NetworkConstants.PHYSICS_UPDATE_RATE);
                }
            }
        }
        else
        {
            ApplyState(playerStatePacketData);
        }
    }

    public void SetPlayerAsPredicted()
    {
        isBeingPredicted = true;
    }
    
    public void ApplyPredictionOnPlayer(PlayerInputPacketData data)
    {
        moveDir = new Vector3(data.Inputs.x, 0, data.Inputs.y).normalized;
        inputIndex = data.InputIndex;
    }
    #endregion
    
    #region SERVER_METHODS
    public void ApplyAllPlayerInputs(PlayerInputPacketData packet)
    {
        moveDir = new Vector3(packet.Inputs.x, 0, packet.Inputs.y).normalized;
        inputIndex = packet.InputIndex;

        if (packet.IsInteracting) // <--- Did not merge if statements to allow more interactions to be added
        {
            if (CurrentSpawnerType != ItemSpawner.ItemType.NONE)
            {
                ItemsManager.Instance.AddItemToPlayer(CurrentSpawnerType, PlayerID);
                CurrentSpawnerType = ItemSpawner.ItemType.NONE;
            }
            else if (IsInCashResgisterRange && AlreadyHasItem)
            {
                ItemsManager.Instance.TryDepositItem(CurrentCashRegisterId, PlayerID);
            }
        }

        if (packet.IsAttacking && Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time; // Update the last attack time
            float attackRadius = 0.7f;
            Collider[] hitColliders = new Collider[2];
            if (Physics.OverlapSphereNonAlloc(transform.position, attackRadius, hitColliders, attackLayerMask) <= 0) return;
            foreach (Collider hitCollider in hitColliders)
            {
                Player otherPlayer = hitCollider.GetComponent<Player>();
                if (otherPlayer && otherPlayer.PlayerID != PlayerID)
                {
                    PlayersManager.Instance.AttackPlayer(PlayerID, otherPlayer.PlayerID);
                    break;
                }
            }
        }
    }
        
    public PlayerSpawnPacketData GetPlayerSpawnData()
    {
        return new PlayerSpawnPacketData()
        {
            PlayerName = PlayerName,
            InitialState = GetPlayerStateData(),
            MaterialId = SkinMaterialId,
        };
    }

    public PlayerStatePacketData GetPlayerStateData()
    {
        return new PlayerStatePacketData()
        {
            PlayerId = PlayerID,
            Position = transform.position,
            Rotation = transform.rotation,
            MoveDir = moveDir,
            InputIndex = inputIndex,
        };
    }
    #endregion
    
    #region SHARED_METHODS
    public void MovePlayer(float deltaTime)
    {
        ApplyMovement(deltaTime);
        if (isBeingPredicted)
        {
            predictedInputs.Add(new PredictedInputs()
            {
                InputIndex = inputIndex,
                State = GetPlayerStateData(),
            });
        }
    }

    private void ApplyMovement(float deltaTime)
    {
        rb.Move(transform.position + speed * deltaTime * moveDir, 
            (moveDir != Vector3.zero) ? Quaternion.LookRotation(moveDir) : transform.rotation);
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;

        if (animator.GetBool(RunningBoolHash) != (moveDir != Vector3.zero))
        {
            animator.SetBool(RunningBoolHash, moveDir != Vector3.zero);
        }
    }

    private void ApplyState(PlayerStatePacketData data)
    {
        transform.position = data.Position;
        transform.rotation = data.Rotation;
        moveDir = data.MoveDir;
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;

        if (animator.GetBool(RunningBoolHash) != (moveDir != Vector3.zero))
        {
            animator.SetBool(RunningBoolHash, moveDir != Vector3.zero);
        }
    }
    
    private void OnSkinMaterialIdChanged(int newMaterialId)
    {
        meshRenderer.material = PlayersManager.Instance.PlayerSkinsMaterials[newMaterialId];
    }
    
    private void OnCurrentItemTypeChanged(ItemSpawner.ItemType newItem)
    {
        if (item != null)
        {
            Destroy(item);
        }

        if (newItem != ItemSpawner.ItemType.NONE)
        {
            Vector3 spawnOffset = new Vector3(0, 1, 0);
            item = Instantiate(ItemsManager.Instance.ItemsPrefabs[newItem], transform.position + spawnOffset, Quaternion.identity);
            item.tag = "Item";
            item.transform.SetParent(transform);
        }
    }
    #endregion

}
