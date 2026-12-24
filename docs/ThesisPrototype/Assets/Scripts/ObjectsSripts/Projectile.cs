using UnityEngine;

public class Projectile : MonoBehaviour
{
    private int damage;
    private float speed;
    private Vector3 velocity;
    private float gravity = 9.81f;
    private bool hasHit = false;

    private Vector3 lastPosition;
    [SerializeField] LayerMask hitLayers;
    [SerializeField] bool poisonous = false;

    public void Launch(int incomingDamage, float launchForce)
    {
        damage = incomingDamage;
        velocity = transform.forward * launchForce;
        Destroy(gameObject, 10f);
    }

    private void Update()
    {
        if (hasHit)
        {
            return;
        }

        velocity.y -= gravity * 2f * Time.deltaTime;
        Vector3 displacement = velocity * Time.deltaTime;
        float distance = displacement.magnitude;
        Vector3 direction = displacement.normalized;

        Debug.DrawLine(transform.position, transform.position + displacement, Color.red);

        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, distance + 0.1f, hitLayers))
        {
            ProcessHit(hit);
            return;
        }
        MoveForward(displacement);
    }

    private void MoveForward(Vector3 step)
    {
        transform.position += step;

        if (velocity != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(velocity);
        }
    }

    private void ProcessHit(RaycastHit hit)
    {
        hasHit = true;

        Transform player = GameObject.FindGameObjectWithTag("Player").transform;

        transform.position = hit.point;

        transform.SetParent(hit.transform);

        if (hit.transform.TryGetComponent(out BoarBehaviour boar))
        {
            boar.TakeDamage(damage, poisonous);
        }
        if (hit.transform.TryGetComponent(out SquirrelBehaviour squirrel))
        {
            squirrel.Die();
        }

        Debug.Log($"Projectile hit {hit.collider.name} for {damage} damage.");

        this.enabled = false;

        Destroy(gameObject, 15f);
    }
}
