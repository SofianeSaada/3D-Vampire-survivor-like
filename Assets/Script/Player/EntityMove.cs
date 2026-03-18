using KevinIglesias;
using System;
using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{

    public static Player Instance { get; private set; }

    [SerializeField] InputActionProperty _move;
    [SerializeField] float _speed;
    [SerializeField] PlayerInput _playerInput;
    [SerializeField] float maxDistance;
    [SerializeField] HumanSoldierController _humanSoldierController;
    [SerializeField] GameObject _bullet;
    [Header("Grenade Info")]
    [SerializeField] GameObject _grenadePrefab;
    [SerializeField] float _throwForce;
    [SerializeField] int _grenadeCount;
    [SerializeField] AudioManager _audioManager;



    Coroutine shootRoutine;
    int currentGrenades;
    [SerializeField] private TextMeshProUGUI grenadeText;

    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] PlayerScore playerScore;

    Vector3 _direction;
    Vector3 _look;
    
    void Start()
    {
        currentGrenades = _grenadeCount;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (_playerInput != null)
        {
            _playerInput.actions["Move"].performed += StartMove;
            _playerInput.actions["Move"].canceled += StopMove;

            _playerInput.actions["Look"].performed += StartLook;
            _playerInput.actions["Look"].canceled += StopLook;

            _playerInput.actions["Attack"].performed += Shoot;
            _playerInput.actions["Attack"].canceled += StopShoot;

            _playerInput.actions["Grenade"].performed += ThrowGrenade;
        }
        else
        {
            _move.action.Enable();
            _move.action.performed += StartMove;
            _move.action.canceled += StopMove;
        }

        updateGrenadeText();
    }

    void OnDestroy()
    {
        _playerInput.actions["Move"].performed -= StartMove;
        _playerInput.actions["Move"].canceled -= StopMove;

        _playerInput.actions["Look"].performed -= StartLook;
        _playerInput.actions["Look"].canceled -= StopLook;

        _playerInput.actions["Attack"].performed -= Shoot;
        _playerInput.actions["Attack"].canceled -= StopShoot;

        _playerInput.actions["Grenade"].performed -= ThrowGrenade;

    }

    void StartMove(InputAction.CallbackContext ctx)
    {
        var d = ctx.ReadValue<Vector2>();
        _direction = new Vector3(d.x, 0, d.y);
        if(_humanSoldierController != null)
        {
            _humanSoldierController.ChangeMovement(SoldierMovement.Run);
        }
    }

    void StopMove(InputAction.CallbackContext ctx)
    {
        _direction= Vector3.zero;
        if (_humanSoldierController != null)
        {
            _humanSoldierController.ChangeMovement(SoldierMovement.NoMovement);
        }
    }

    void StartLook(InputAction.CallbackContext ctx)
    {
        var d = ctx.ReadValue<Vector2>();

        if (ctx.control.device is Mouse)
        {
            Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            d -= screenCenter;
        }
        _look = new Vector3(d.x, 0, d.y); 

    }

    void StopLook(InputAction.CallbackContext ctx)
    {
        _look = Vector3.zero;
    }

    void Shoot(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (shootRoutine == null)
                shootRoutine = StartCoroutine(ShootCoroutine());
        }
    }

    void StopShoot(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled && shootRoutine != null)
        {
            StopCoroutine(shootRoutine);
            shootRoutine = null;
        }
    }

    void ThrowGrenade(InputAction.CallbackContext ctx)
    {
        if (currentGrenades <= 0)
        {
            return;
        }

        GameObject grenade = Instantiate(_grenadePrefab, transform.position, Quaternion.identity);
        Rigidbody rb = grenade.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * _throwForce;
        }

        currentGrenades--;
        updateGrenadeText();

    }



    IEnumerator ShootCoroutine()
    {
        while (true)
        {
            Vector3 spawnPosition = transform.position + new Vector3(0, .5f, 0);
            Quaternion spawnRotation = transform.rotation;
            AudioManager.Instance.PlaySfX("gunshot");

            GameObject bullet = Instantiate(_bullet, spawnPosition, spawnRotation);
            Bullet b = bullet.GetComponent<Bullet>();
            b.MaxRange = maxDistance;

            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            rb.AddForce(transform.forward * 50f);

            yield return new WaitForSeconds(0.1f);
        }
    }

    void drawRaycast()
    {
        LineRenderer lr = GetComponent<LineRenderer>();
        RaycastHit hit;
        Vector3 start = transform.position;
        Vector3 end = start + transform.forward * maxDistance;
        if (Physics.Raycast(start, transform.forward, out hit, maxDistance))
        {
            end = hit.point;
        }
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        //Ray ray = new Ray(transform.position, _look);
        //if (Physics.Raycast(ray, out hit, maxDistance))
        //{
        //    Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.red, 0.1f);
        //}
        //else
        //{
        //    Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red, 0.1f);
        //}
    }

    void Update()
    {
        if (GameManager.Instance.IsGameOver)
        {
            _direction = Vector3.zero;
            _look = Vector3.zero;
            return;
        }
        Vector3 finalDirection = _direction;

        transform.Translate(finalDirection * _speed * Time.deltaTime, Space.World);

        transform.LookAt(transform.position + _look);
  
        drawRaycast();
    }

    public void Heal(int amount)
    {
        playerHealth.Heal(amount);
    }

    public void AddGrenade()
    {
        currentGrenades++;
        updateGrenadeText();
    }

    public bool Pay(int v)
    {
        if (playerScore.TryBuy(v)) return true;
        else return false;
    }

    private void updateGrenadeText()
    {
        if (grenadeText != null)
        {
            grenadeText.text = $"Grenades : {currentGrenades}";
        }
    }

}
