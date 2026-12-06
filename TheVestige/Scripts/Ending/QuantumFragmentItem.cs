using TheVestige.Scripts.Modules;
using UnityEngine;
using static TheVestige.Scripts.TheVestige;

namespace TheVestige.Scripts.Ending;

public class QuantumFragmentItem : OWItem
{
    public override string GetDisplayName() => "Quantum Fragment";

    private float _flickerOutTime = float.PositiveInfinity;
    private bool _firstTimePickUp;

    public override void Awake()
    {
        base.Awake();
        _type = ItemType.Scroll;
    }

    public override void PickUpItem(Transform holdTranform)
    {
        base.PickUpItem(holdTranform);

        if (_firstTimePickUp) return;

        GetComponent<QuantumObject>().enabled = false;
        
        const float offTime = 1f;
        GlobalMessenger<float, float>.FireEvent("FlickerOffAndOn", offTime, 2.3f);
        _flickerOutTime = Time.time + offTime;
        
        _firstTimePickUp = true;
    }

    private void FixedUpdate()
    {
        if (Time.time < _flickerOutTime) return;

        _flickerOutTime = float.PositiveInfinity;
        
        Locator.GetPlayerBody().GetComponent<PlayerSpawner>().DebugWarp(
            eyeStateModule.TempestDunes_Root.GetComponentInChildren<SpawnPoint>()
        );
        
        GlobalMessenger<EyeState>.FireEvent("EyeStateChanged", EyeStateModule.PreviousUniverse);
    }
}