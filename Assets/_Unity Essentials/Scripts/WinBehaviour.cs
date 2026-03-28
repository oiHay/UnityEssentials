using UnityEngine;

public class WinBehaviour : MonoBehaviour
{
    [SerializeField] private GameObject _winEffect;
    [SerializeField] private AudioClip _winSound;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private float _effectDistance = 2f;
    
    private Transform _playerTransform;

    void Start()
    {
        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        CollectableManager.Instance.OnAllCollected += TriggerWin;
    }

    void OnDestroy()
    {
        CollectableManager.Instance.OnAllCollected -= TriggerWin;
    }

    private void TriggerWin()
    {
        Debug.Log("TriggerWin chamado!"); // ← verifica se o evento está disparando
    
        if(_playerTransform == null)
        {
            Debug.LogError("_playerTransform é null!");
            return;
        }
    
        Debug.Log($"Posição do spawn: {_playerTransform.position + _playerTransform.forward * _effectDistance}");
        Debug.Log($"_winEffect é null? {_winEffect == null}");
    
        Vector3 playerPos = _playerTransform.position + _playerTransform.forward * _effectDistance;
        _audioSource.PlayOneShot(_winSound);
        Instantiate(_winEffect, playerPos, _playerTransform.rotation);
    }
}
