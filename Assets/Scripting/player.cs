using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{
    [SerializeField] AudioClip GunShot, Reload;
    [SerializeField] float volume = 0.5f;

    public GameObject Bullet;
    public Transform Muzzle;

    public int ammo = 30;
    public float MoveSpeed = 10f, JumpVelocity = 5f, BulletSpeed = 200f;

    private float _vInput, _hInput;
    private bool _isShooting, _isJumping, _isGrounded;
    private Rigidbody _rb;
    private game _gameManager;


    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _gameManager = GameObject.Find("gameManager").GetComponent<game>();
    }

    void Update()
    {
        _isShooting |= Mouse.current.leftButton.isPressed;
        _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;

        if (Keyboard.current.rKey.wasPressedThisFrame && ammo < 30)
            ReloadWeapon();
    }

    void FixedUpdate()
    {
        if(_isShooting && ammo > 0)
            Shoot();

        _isShooting = false;

        if(_isJumping && _isGrounded)
            Jump();

        _isJumping = false;
        _isGrounded = false;

        Move();
    }

    void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();
        _vInput = move.y * MoveSpeed;
        _hInput = move.x * MoveSpeed;
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
                _isGrounded = true;
        }
    }

    void Move()
    {
        Vector3 movement = transform.forward * _vInput + transform.right * _hInput;
        _rb.MovePosition(_rb.position + movement * Time.fixedDeltaTime);
    }

    void Jump()
    {
        _rb.AddForce(Vector3.up * JumpVelocity, ForceMode.Impulse);
        _isJumping = false;
    }

    void Shoot()
    {
        GameObject newBullet = Instantiate(
            Bullet,
            Muzzle.position,
            Camera.main.transform.rotation
        );

        ammo -= 1;
        _gameManager.Ammo = ammo;

        Rigidbody bulletRB = newBullet.GetComponent<Rigidbody>();
        Collider bulletCollider = newBullet.GetComponent<Collider>();

        foreach (Collider playerCollider in GetComponentsInChildren<Collider>())
        {
            Physics.IgnoreCollision(bulletCollider, playerCollider);
        }

        bulletRB.linearVelocity = Camera.main.transform.forward * BulletSpeed;
        AudioSource.PlayClipAtPoint(GunShot, transform.position, volume);
    }

    void ReloadWeapon()
    {
        AudioSource.PlayClipAtPoint(Reload, transform.position, volume);
        ammo = 30;
        _gameManager.Ammo = ammo;
    }
}