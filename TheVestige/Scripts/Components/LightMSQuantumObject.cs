using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TheVestige.Scripts.Components;

[RequireComponent(typeof(QuantumState))]
public class LightQuantumState : MonoBehaviour
{
    public QuantumState state => GetComponent<QuantumState>();
    public OWLight[] lights;
}

public class LightMSQuantumObject : MultiStateQuantumObject
{
    [SerializeField] private float _fadeSeconds = 2f;

    private LightQuantumState[] _lightStates;

    public override void Start()
    {
        _lightStates = GetComponentsInChildren<LightQuantumState>(true);

        foreach (var lightState in _lightStates)
        {
            foreach (var light in lightState.lights)
                light.SetIntensity(0f);
        }
        
        base.Start();
    }

    public override bool ChangeQuantumState(bool skipInstantVisibilityCheck)
    {
        var prevIndex = _stateIndex;
        var prevState = prevIndex == -1 ? null : _states[prevIndex];
        var prevLightState = _lightStates.FirstOrDefault(s => s.state == prevState);
        
        // Only continues if successfully collapsed
        if (!base.ChangeQuantumState(skipInstantVisibilityCheck)) return false;

        // State didn't change
        if (prevIndex == _stateIndex) return true;

        if (prevLightState != null)
        {
            foreach (var prevLight in prevLightState.lights)
                prevLight?.FadeTo(0f, _fadeSeconds);
        }

        var currentState = _states[_stateIndex];
        var currentLightState = _lightStates.FirstOrDefault(s => s.state == currentState);

        if (currentLightState != null)
        {
            foreach (var light in currentLightState.lights)
                light?.FadeTo(1f, _fadeSeconds);
        }
        
        return true;
    }

    // DEBUG
    public void DebugResetQuantumState()
    {
        if (_stateIndex != -1)
            _states[_stateIndex].SetVisible(false);

        _stateIndex = -1;

        foreach (var lightState in _lightStates)
        {
            foreach (var light in lightState.lights)
                light.FadeTo(0f, _fadeSeconds);
        }
        
        SetActivation(true);
    }
}