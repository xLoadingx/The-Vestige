using ERROR.OuterWilds.Common.Modules;
using UnityEngine;
using static UnityEngine.Mathf;

namespace ERROR.OuterWilds.Common.Components;

// References Heliostudies' developer commentary system (very cool mod btw)
public class DeveloperCommentaryCrystal : MonoBehaviour
{
    private DeveloperCommentaryModule _module;

    public CharacterDialogueTree DialogueTree { get; private set; }
    [SerializeField] private Renderer _crystalRenderer;
    [SerializeField] private OWAudioSource _ambience;
    internal Vector3 _origAttentionPoint;
    
    [SerializeField] private string _signalName = "Developer Commentary";
    [SerializeField] private float _detectionRadius = 50f;

    [SerializeField] private float _fadeDuration = 2f;

    [SerializeField] private DeveloperCommentaryDemonstration[] _demonstrations;
    
    private float _targetFade;
    private float _fade;
    
    private Color _originalParticlesColor;
    private Color _originalLightColor;

    private AudioSignal _signal;
    
    private MaterialPropertyBlock _materialPropertyBlock;
    private static readonly int PARTICLES_COLOR_ID = Shader.PropertyToID("_ParticlesColor");
    private static readonly int INTERNAL_LIGHT_COLOR_ID = Shader.PropertyToID("_LightColor");

    public void Initialize(DeveloperCommentaryModule module)
    {
        _module = module;
        
        _signal = _module.NewHorizons.SpawnSignal(_module.Mod, transform.GetChild(0).gameObject, "", _signalName, _module.FrequencyName, sourceRadius: 1f, detectionRadius: _detectionRadius);
        _module.DeveloperFrequency = _signal._frequency;
        transform.GetChild(0).gameObject.SetActive(false);
        
        _module.CommentaryEntries.Add(this);
        
        _module.OnConfigChanged(_module.Mod.ModHelper.Config);
    }

    public void OnDestroy()
    {
        _module.CommentaryEntries.Remove(this);
    }
    
    public void Start()
    {
        _materialPropertyBlock = new MaterialPropertyBlock();
        
        DialogueTree ??= GetComponentInChildren<CharacterDialogueTree>(true);

        DialogueTree.OnEndConversation += OnEndConversation;
        DialogueTree.OnAdvancePage += OnAdvancePage;
        DialogueTree.OnStartConversation += OnStartConversation;
        
        _origAttentionPoint = DialogueTree._attentionPoint.transform.localPosition;
        
        _ambience.MakeVelocityUpdateDynamicOnPause(); // Allows it to fade on pause (such as when reading)
        
        if (_crystalRenderer == null) return;
        _originalParticlesColor = _crystalRenderer.sharedMaterial.GetColor(PARTICLES_COLOR_ID);
        _originalLightColor = _crystalRenderer.sharedMaterial.GetColor(INTERNAL_LIGHT_COLOR_ID);
    }

    public void OnEndConversation()
    {
        _signal.SetSignalActivation(false);
        _targetFade = 1f;
        _ambience.AssignAudioLibraryClip(AudioType.NomaiGravCrystalFlickerAmbient_LP);
        _ambience.FadeTo(1f, 2f);
        
        foreach (var demonstration in _demonstrations)
            demonstration.UpdateActivation(this, true);
    }

    public void OnAdvancePage(string nodeName, int pageIdx)
    {
        foreach (var demonstration in _demonstrations)
            demonstration.UpdateActivation(this);
    }

    public void OnStartConversation()
    {
        _ambience.FadeTo(0f, 2f);
        OnAdvancePage(null, -1);
    }

    public void Update()
    {
        if (_crystalRenderer == null) return;
        
        _fade = MoveTowards(_fade, _targetFade, Time.deltaTime / _fadeDuration);
        float t = SmoothStep(0, 1, _fade);
        
        _crystalRenderer.GetPropertyBlock(_materialPropertyBlock);

        _materialPropertyBlock.SetColor(PARTICLES_COLOR_ID, Color.Lerp(_originalParticlesColor, Color.black, t));
        _materialPropertyBlock.SetColor(INTERNAL_LIGHT_COLOR_ID, Color.Lerp(_originalLightColor, Color.black, t));
        
        _crystalRenderer.SetPropertyBlock(_materialPropertyBlock);
    }
}