using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    public AudioSource soundDoor;

    public GameObject leftDoor;
    public GameObject rightDoor;
    public float openSpeed = 3f;

    [Space]
    public Transform openPosLeftDoor;
    public Transform openPosRightDoor;

    [Space]
    public Transform closePosLeftDoor;
    public Transform closePosRightDoor;

    [Space]
    public Vector3 moveDirection = Vector3.right;

    private bool isOpen = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OpenDoor();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CloseDoor();
        }
    }

    private void OpenDoor()
    {
        if (!isOpen)
        {
            soundDoor.Play();

            LeanTween.move(leftDoor, openPosLeftDoor, openSpeed).setEaseInOutQuad();
            LeanTween.move(rightDoor, openPosRightDoor, openSpeed).setEaseInOutQuad();

            isOpen = true;
        }
    }

    private void CloseDoor()
    {
        if (isOpen)
        {
            soundDoor.Play();

            LeanTween.move(leftDoor, closePosLeftDoor, openSpeed).setEaseInOutQuad();
            LeanTween.move(rightDoor, closePosRightDoor, openSpeed).setEaseInOutQuad();

            isOpen = false;
        }
    }
}
