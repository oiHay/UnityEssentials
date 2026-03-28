using System;
using UnityEngine;

    public class Collectable : MonoBehaviour
    {
        [SerializeField] private float _rotationSpeed;
        
        private void Update()
        {
            transform.Rotate(0,_rotationSpeed,0);
        }
    }

