using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    [SerializeField] AudioClip GunShot;
    [SerializeField] AudioClip Reload;
    [SerializeField] float volume = 0.5f;

    public GameObject Bullet;
    public Transform Muzzle;

    public int ammo = 30;
    public float BulletSpeed = 100f;
    private bool _isShooting;

    public float MoveSpeed = 10f;
    public float RotateSpeed = 75f;
    public float JumpVelocity = 5f;
    private bool _isJumping;

    private float _vInput;
    private float _hInput;


    void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();
        _vInput = move.y * MoveSpeed;
        _hInput = move.x * MoveSpeed;
    }

    void Update()
    {
        _isShooting |= Mouse.current.leftButton.isPressed;

        _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;

        if (Keyboard.current.rKey.wasPressedThisFrame && ammo < 30)
        {
            AudioSource.PlayClipAtPoint(Reload, transform.position, volume);
            ammo = 30;
            Debug.Log("Weapon Reloaded!");
        }

        transform.Translate(
            Vector3.forward * _vInput * Time.deltaTime);

        transform.Rotate(
            Vector3.up * _hInput * Time.deltaTime);
    }

    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        {
            if (_isShooting && ammo > 0)
            {
                GameObject newBullet = Instantiate(
                    Bullet,
                    Muzzle.position,
                    Camera.main.transform.rotation
                );
                ammo -= 1;


                if (ammo == 0)
                {
                    _isShooting = false;
                }
                Debug.LogFormat("Ammo Count: {0}", ammo);

                Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();

                foreach (Collider playerCollider in GetComponentsInChildren<Collider>())
                {
                    Physics.IgnoreCollision(
                        newBullet.GetComponent<Collider>(),
                        playerCollider
                    );
                }

                BulletRB.linearVelocity = Camera.main.transform.forward * BulletSpeed;
                AudioSource.PlayClipAtPoint(GunShot, transform.position, volume);
            }

            _isShooting = false;
            {
                if (_isJumping)
                {
                    _rb.AddForce(Vector3.up * JumpVelocity, ForceMode.Impulse);
                    _isJumping = false;
                }
            }
        }
        Vector3 movement = transform.forward * _vInput +
                   transform.right * _hInput;

        _rb.MovePosition(_rb.position + movement * Time.fixedDeltaTime);
    }
}