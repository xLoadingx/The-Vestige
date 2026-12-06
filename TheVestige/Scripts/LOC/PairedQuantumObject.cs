using ERROR.OuterWilds.Common;
using UnityEngine;
using static TheVestige.Scripts.TheVestige;

namespace TheVestige.Scripts.LOC;

public class PairedQuantumObject : QuantumObject
{
    [SerializeField] private QuantumSocketPair _socketPair;
    [SerializeField] private Vector3 _localOffset;
    [SerializeField] private QuantumSocket _initSocket;

    private QuantumSocket _currentSocket;

    public override void Awake()
    {
        base.Awake();
        MoveToSocket(_initSocket);
    }

    public override bool ChangeQuantumState(bool skipInstantVisibilityCheck)
    {
        var counterpart = _socketPair.GetCounterpart(this);
        
        if (counterpart.IsLockedByProbeSnapshot())
            return false;

        if (counterpart.IsLockedByActiveCamera())
            return false;

        if (counterpart.IsPlayerEntangled())
            return false;

        if (Time.time < counterpart._lastCollapseTime + 0.5f) // constant quantum cooldown time
            return false;

        Log.Info(Instance, $"QUANTUM HALLWAY CHANGE STATE: {this.name}");
        
        return _socketPair.Swap();
    }

    public void MoveToSocket(QuantumSocket socket)
    {
        if (socket == null)
            return;
        
        _currentSocket = socket;
        _currentSocket.SetQuantumObject(this);
        transform.position = socket.transform.TransformPoint(_localOffset);
        transform.rotation = socket.transform.rotation;
        
        if (!Physics.autoSyncTransforms)
            Physics.SyncTransforms();
    }
}