using System;
using System.Collections;
using UnityEngine;

namespace _Unity_Essentials.Scripts
{
    public class BallCollisionBehaviour : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _bounceAudioClip;
        [SerializeField] private AudioClip _hitAudioClip;
        
        [Header("Effects")]
        [SerializeField] private GameObject _hitEffect;
        
        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.CompareTag("Floor"))
            {
                _audioSource.PlayOneShot(_bounceAudioClip);
            }

            if (other.gameObject.CompareTag("Tower"))
            {
                Instantiate(_hitEffect, transform.position, transform.rotation);
                _audioSource.PlayOneShot(_hitAudioClip);
            }
        }
    }
}