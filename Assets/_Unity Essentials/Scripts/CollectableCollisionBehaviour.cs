using System.Collections;
using UnityEngine;

namespace _Unity_Essentials.Scripts
{
    public class CollectableCollisionBehaviour : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _collectSound;
        
        [Header("Collectible Effects")]
        [SerializeField] private GameObject _dirtCollectableEffect;
       
        private UpdateCollectibleCount _collectibleCount;
        private bool _isCollected = false;

        void Start()
        {
            _collectibleCount = FindObjectsByType<UpdateCollectibleCount>(FindObjectsSortMode.None)[0];
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player") && !_isCollected)
            {
                _isCollected = true;
                
                CollectableManager.Instance.Collect();
                Instantiate(_dirtCollectableEffect, transform.position, transform.rotation);
                _audioSource.PlayOneShot(_collectSound);
                StartCoroutine(DestroyAfterSound());
            }
        }

        private IEnumerator DestroyAfterSound()
        {
            yield return new WaitForSeconds(_collectSound.length);
            Destroy(gameObject);
        }
    }
}
