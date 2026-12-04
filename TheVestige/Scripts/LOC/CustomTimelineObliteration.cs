using ERROR.OuterWilds.Common;
using UnityEngine;

namespace TheVestige.Scripts.LOC;

// Modified version of the TimelineObliterationController
public class CustomTimelineObliteration : MonoBehaviour
{
    public enum Effect
    {
        NONE = 0,
        VOID_SHADOW = 1,
        WORLD_CRACKS = 2,
        FILL_ROOM = 3,
    }
    
    [SerializeField] private TimelineObliterationEffect[] _voidCrackEffectList;
    
    [SerializeField] private float _timeToCrackEffect = 0.6f;
    [SerializeField] private float _timeToFillEffect = 8.7f;
    
    [SerializeField] private OWAudioSource _voidCrackAudioSource;

    private Effect[] _triggeredEffects = new Effect[3];

    internal bool _effectStarted;

    private float _totalEffectTime;
    private float _totalCrackTime;
    
    private int completedCracks;

    [SerializeField] private VoidShadowEffectController voidShadowEffect;
    
    public Material fillRoomMaterial;

    private bool _hasPlayedShadowAudio;
    private bool _hasPlayedCrackAudio;

    public AudioClip fillRoomClip;

    private void Start()
    {
        ResetTimelineObliteration();
    }

    private void Update()
    {
        if (_effectStarted)
        {
            _totalEffectTime += Time.unscaledDeltaTime;
                
            if (!_hasPlayedShadowAudio && _totalEffectTime >= 1f)
            {
                _voidCrackAudioSource.PlayOneShot(AudioType.TimelineEndEffect_Shadow);
                _hasPlayedShadowAudio = true;
            }
            if (!_hasPlayedCrackAudio && _totalEffectTime > _timeToCrackEffect + 2f)
            {
                _voidCrackAudioSource.PlayOneShot(AudioType.TimelineEndEffect_Cracks);
                _hasPlayedCrackAudio = true;
            }
            if (_totalEffectTime > _timeToCrackEffect && _triggeredEffects[1] == Effect.NONE)
            {
                TriggerCrackEffect();
            }
            if (_totalEffectTime > _timeToFillEffect)
            {
                if (_triggeredEffects[2] == Effect.NONE)
                {
                    _triggeredEffects[2] = Effect.FILL_ROOM;
                    _voidCrackAudioSource.PlayOneShot(fillRoomClip);
                }

                float elapsed = _totalEffectTime - (_timeToFillEffect + 0.6f);
                float progress = Mathf.Clamp01(elapsed / 0.2f);
                fillRoomMaterial.SetFloat("_Progression", progress);
            }
        }        
    }

    public void BeginTimelineObliteration()
    {
        _effectStarted = true;

        if (voidShadowEffect != null)
        {
            _triggeredEffects[0] = Effect.VOID_SHADOW;
            _voidCrackAudioSource.transform.parent = voidShadowEffect.transform;
            voidShadowEffect.PlayEffect();
            _voidCrackAudioSource.transform.localPosition = Vector3.zero;
            _voidCrackAudioSource.GetAudioSource().velocityUpdateMode = AudioVelocityUpdateMode.Dynamic;
        }
    }

    // Debug
    public void ResetTimelineObliteration()
    {
        _effectStarted = false;

        _totalEffectTime = 0f;
        _totalCrackTime = 0f;
        completedCracks = 0;

        _hasPlayedShadowAudio = false;
        _hasPlayedCrackAudio = false;

        for (int i = 0; i < _triggeredEffects.Length; i++)
            _triggeredEffects[i] = Effect.NONE;
        
        fillRoomMaterial.SetFloat("_Progression", 0f);

        foreach (var voidCrack in _voidCrackEffectList)
        {
            voidCrack.OnCrackEffectComplete -= OnCrackEffectComplete;

            voidCrack._isPlaying = false;
            voidCrack._isComplete = false;
            voidCrack._timer = 0f;
            voidCrack._renderer.material.SetFloat("_Progression", 0f);
        }

        voidShadowEffect._isPlaying = false;
        voidShadowEffect._isComplete = false;
        voidShadowEffect._effectStartTime = 0f;
        voidShadowEffect.Awake();
    }
    
    private void TriggerCrackEffect()
    {
        _triggeredEffects[1] = Effect.WORLD_CRACKS;
        completedCracks = 0;
        _totalCrackTime = 0f;
        
        foreach (var voidCrack in _voidCrackEffectList)
        {
            if (voidCrack.effectTime > _totalCrackTime)
            {
                _totalCrackTime = voidCrack.effectTime;
            }
        }
        
        foreach (var voidCrack in _voidCrackEffectList)
        {
            voidCrack.OnCrackEffectComplete += OnCrackEffectComplete;
            voidCrack.transform.SetParent(voidShadowEffect.transform);
            voidCrack.transform.localPosition = voidShadowEffect.voidCracksParentOffset;
            voidCrack.PlayEffect();
        }
    }

    private void OnCrackEffectComplete()
    {
        completedCracks++;
        if (completedCracks == _voidCrackEffectList.Length)
        {
            foreach (var voidCrack in _voidCrackEffectList)
            {
                voidCrack.OnCrackEffectComplete -= OnCrackEffectComplete;
            }
        }
    }
}
