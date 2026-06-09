using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotateSpeed = 15f;

    [Header("Gravity")]
    public float gravity = -20f;
    public float groundStickForce = -2f;

    [Header("Targeting")]
    public float targetRange = 20f;

    [Header("References")]
    public VirtualJoystick joystick;

    [Header("Animators")]
    public Animator[] animators;

    [Header("Camera Follow")]
    public GameObject cameraObject;
    public Vector3 cameraOffset = new Vector3(0f, 10f, -8f);

    private CharacterController cc;
    private float verticalVelocity;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    private static readonly int IsShootingHash =
        Animator.StringToHash("IsShooting");

    void Start()
    {
        cc = GetComponent<CharacterController>();

        if (cameraObject == null)
            cameraObject = GameObject.Find("Camera");
    }

    void Update()
    {
        HandleMovement();
    }

    void LateUpdate()
    {
        FollowCamera();
    }

    void HandleMovement()
    {
        Vector2 input =
            joystick != null ? joystick.InputDirection : Vector2.zero;

        if (cameraObject == null)
            return;

        Vector3 camForward = cameraObject.transform.forward;
        Vector3 camRight = cameraObject.transform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir =
            camForward * input.y +
            camRight * input.x;

        moveDir.y = 0f;

        // =========================
        // GROUND CHECK + GRAVITY
        // =========================
        if (cc.isGrounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = groundStickForce;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        // =========================
        // MOVE
        // =========================
        Vector3 movement =
            moveDir.normalized * moveSpeed;

        movement.y = verticalVelocity;

        cc.Move(movement * Time.deltaTime);

        // =========================
        // ROTATION
        // =========================
        Transform nearestZombie = FindNearestZombie();

        Vector3 lookDir;

        if (nearestZombie != null)
        {
            lookDir = nearestZombie.position - transform.position;
        }
        else
        {
            lookDir = moveDir;
        }

        lookDir.y = 0f;

        if (lookDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot =
                Quaternion.LookRotation(lookDir.normalized);

            transform.rotation =
                Quaternion.Lerp(
                    transform.rotation,
                    targetRot,
                    rotateSpeed * Time.deltaTime);
        }

        // =========================
        // ANIMATION
        // =========================
        float speed = Mathf.Clamp01(input.magnitude);

        for (int i = 0; i < animators.Length; i++)
        {
            if (animators[i] == null)
                continue;

            animators[i].SetFloat(SpeedHash, speed);
        }
    }

    Transform FindNearestZombie()
    {
        GameObject[] zombies =
            GameObject.FindGameObjectsWithTag("Zombie");

        Transform nearest = null;
        float nearestDistance = targetRange;

        foreach (GameObject zombie in zombies)
        {
            if (!zombie.activeInHierarchy)
                continue;

            float distance =
                Vector3.Distance(transform.position, zombie.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = zombie.transform;
            }
        }

        return nearest;
    }

    void FollowCamera()
    {
        if (cameraObject == null)
            return;

        cameraObject.transform.position =
            transform.position + cameraOffset;
    }

    public void SetShooting(bool value)
    {
        for (int i = 0; i < animators.Length; i++)
        {
            if (animators[i] == null)
                continue;

            animators[i].SetBool(IsShootingHash, value);
        }
    }
}