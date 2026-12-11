using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    Rigidbody bulletRigidbody;
    public float bulletSpeed = 10f;
    public Transform targetHitEffect;
    public Transform otherHitEffect;

    void Awake()
    {
        bulletRigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        bulletRigidbody.linearVelocity = transform.forward * bulletSpeed;
    }

    void OnCollisionEnter(Collision collision)
    {
        Transform ob;
        if(collision.gameObject.GetComponent<Target>() != null)
        {
            ob = Instantiate(targetHitEffect, transform.position, Quaternion.identity);
        }
        else
        {
            ob = Instantiate(otherHitEffect, transform.position, Quaternion.identity);
        }
        //collision.gameObject.GetComponent<Rigidbody>()?.AddForce(transform.forward * 10f, ForceMode.Impulse);
        Destroy(ob.gameObject, 2f);
        Destroy(gameObject);
    }
}
