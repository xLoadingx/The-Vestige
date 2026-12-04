using UnityEngine;
using UnityEngine.Events;

namespace ERROR.OuterWilds.Common.Components;

// Also based off of Heliostudies implementation
public class DeveloperCommentaryDemonstration : MonoBehaviour
{
    [SerializeField] private string _activationNode;
    [SerializeField] private int _activationPageIndex; // Zero-based

    [SerializeField] private string _deactivationNode;
    [Tooltip("If left blank, the demonstration will disable after the dialogue ends.")]
    [SerializeField] private int _deactivationPageIndex;

    [SerializeField] private UnityEvent _onActivation;
    [SerializeField] private UnityEvent _onDeactivation;
    
    [SerializeField] private Transform _attentionPoint;
    [SerializeField] private GameObject _activationRoot;
    [SerializeField] private OWAudioSource _audio;
    [SerializeField] private float _fadeDuration = 2f;

    private bool _isActive;

    public void Start()
    {
        _activationRoot?.SetActive(false);
        _audio?.MakeVelocityUpdateDynamicOnPause();
        _audio?.GetAudioSource().velocityUpdateMode = AudioVelocityUpdateMode.Dynamic;
    }

    public void UpdateActivation(DeveloperCommentaryCrystal entry, bool forceDeactivate = false)
    {
        if (string.IsNullOrEmpty(_activationNode)) return;

        var currentNode = entry.DialogueTree._currentNode;
        int currentPage = currentNode?.CurrentPage ?? -1;
        
        // Dialogue is on the activation page
        if (!_isActive && currentNode?.Name == _activationNode && currentNode?.CurrentPage == _activationPageIndex)
        {
            _isActive = true;
            
            if (_attentionPoint != null)
                entry.DialogueTree._attentionPoint.transform.position = _attentionPoint.transform.position;
            
            _activationRoot?.SetActive(true);
            _audio?.FadeIn(_fadeDuration);
            _onActivation?.Invoke();
        }
        
        if (forceDeactivate || _isActive && (currentPage == -1 || currentNode?.Name == _deactivationNode && currentNode?.CurrentPage == _deactivationPageIndex))
        {
            _isActive = false;
            
            if (_attentionPoint != null)
                entry.DialogueTree._attentionPoint.transform.localPosition = entry._origAttentionPoint;
            
            _onDeactivation?.Invoke();
            _activationRoot?.SetActive(false);
            _audio?.FadeOut(_fadeDuration);
        }
    }
}