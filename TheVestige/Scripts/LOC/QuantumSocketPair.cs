using UnityEngine;

namespace TheVestige.Scripts.LOC;

public class QuantumSocketPair : MonoBehaviour
{
    [SerializeField] private QuantumSocket _socketA;
    [SerializeField] private QuantumSocket _socketB;

    public bool Swap()
    {
        var quantumA = _socketA.GetOccupant() as PairedQuantumObject;
        var quantumB = _socketB.GetOccupant() as PairedQuantumObject;

        if (quantumA == null || quantumB == null)
            return false;
        
        _socketA.ReleaseQuantumObject();
        _socketB.ReleaseQuantumObject();

        quantumA.MoveToSocket(_socketB);
        quantumB.MoveToSocket(_socketA);

        return true;
    }

    public PairedQuantumObject GetCounterpart(PairedQuantumObject caller)
    {
        if (_socketA.GetOccupant() == caller)
            return _socketB.GetOccupant() as PairedQuantumObject;
        
        if (_socketB.GetOccupant() == caller)
            return _socketA.GetOccupant() as PairedQuantumObject;

        return null;
    }
}