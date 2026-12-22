using System.Collections;
using UnityEngine;

public class HouseDoorAnimation : MonoBehaviour, IDoorAnimation
{
    [Header("Animation settings:")]
    [SerializeField] float duration = 1.0f; // Time in seconds for the door to open/close
    [SerializeField] private Vector3 _openAngles;
    private Quaternion openRotation;
    //private Vector3 _closeAngles;
    //private Quaternion closedRotation;
    private Coroutine currentAnimation;


    public void OpenDoor()
    {
        openRotation = Quaternion.Euler(_openAngles);
        currentAnimation = StartCoroutine(OpenDoorFlow(openRotation));
    }

    private IEnumerator OpenDoorFlow(Quaternion targetRotation)
    {
        Quaternion startRotation = transform.localRotation;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            // Optional: SmoothStep makes the door accelerate and decelerate naturally
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, t);
            yield return null; // Wait for the next frame
        }

        // Ensure it lands on the exact final angle
        transform.localRotation = targetRotation;
        currentAnimation = null;
    }
}
