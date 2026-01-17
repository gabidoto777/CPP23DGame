using UnityEngine;

public class DropAfterDelay : MonoBehaviour
{
    public float delay = 2f;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        Invoke(nameof(Drop), delay);
    }

    void Drop()
    {
        rb.isKinematic = false;
    }
}

