using UnityEngine;

namespace _Unity_Essentials.Scripts
{
    public class DayNightCycle : MonoBehaviour
    {
        [SerializeField] private float _dayDurationInSeconds = 120f;

        private void Update()
        {
            float rotationSpeed = 360f / _dayDurationInSeconds * Time.deltaTime;
            transform.Rotate(rotationSpeed, 0f, 0f);
        }
    }
}
