using UnityEngine;

public class PlayerController3D : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float rotationSpeed = 5f; // vitesse de rotation
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationY |
                         RigidbodyConstraints.FreezePositionZ;
    }

    void FixedUpdate()
    {
        // Entrées clavier
        float moveX = Input.GetAxis("Horizontal");  // Q / D
        float moveY = Input.GetAxis("Vertical");    // Z / S

        // Mouvement sur le plan X/Y
        Vector3 inputDir = new Vector3(moveX, moveY, 0f);

        // Applique la vélocité (déplacement linéaire)
        rb.linearVelocity = inputDir * moveSpeed;

        // Si on bouge, on oriente le vaisseau vers la direction du déplacement
        if (inputDir.sqrMagnitude > 0.01f)
        {
            // direction cible (vers où on veut pointer)
            Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, inputDir.normalized);

            // rotation fluide (interpolation)
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }
    }
}