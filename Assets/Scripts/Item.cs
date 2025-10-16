using System;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float levitationSpeed = 4f;

    public static event Action<Item> OnItemPicked;

    void Start()
    {
        LeanTween.rotateAround(gameObject, Vector3.up, 360f, rotationSpeed)
            .setLoopClamp();

        LeanTween.moveY(gameObject, gameObject.transform.position.y + 0.3f, levitationSpeed)
            .setLoopPingPong();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnItemPicked?.Invoke(this);
        }
    }

    public void Collect()
    {
        LeanTween.scale(gameObject, Vector3.zero, 0.3f)
            .setEaseInBack()
            .setOnComplete(() => Destroy(gameObject));
    }
}
