
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Windows;

public class GenericGun : MonoBehaviour
{

    InputSystem_Actions input;

    [Header("Weapon")]
    public int clipMax = 30;
    public int clipCurrent = 30;
    public bool automatic = true;

    [Min(1f / 60f)]
    public float fireRate = 0.1f;

    public float reloadTime = 0.5f;

    [Header("Firing")]
    public UnityEvent onFire;
    public Transform firePoint;
    public GameObject bullet;

    [Header("Animation")]
    public float positionRecover = 10f;
    public float rotationRecover = 10f;
    public Vector3 knockbackPosition;
    public Vector3 knockbackRotation;

    Vector3 originalPosition;
    Quaternion originalRotation;

    float nextFireTime;
    bool isReloading;

    Coroutine reloadCoroutine;

    private void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;

        clipCurrent = Mathf.Clamp(clipCurrent, 0, clipMax);

        input = new InputSystem_Actions();
        input.Enable();
    }

    private void Update()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, originalPosition, positionRecover * Time.deltaTime);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, originalRotation, rotationRecover * Time.deltaTime);

        if (input.Player.Attack.IsPressed())
        {
            Fire();
            Debug.Log("Disparo");
        }

    }

    public void Fire()
    {

        if (isReloading)
            return;


        if (Time.time < nextFireTime)
            return;

        if (clipCurrent <= 0)
        {
            Reload();
            return;
        }

        clipCurrent--;


        nextFireTime = Time.time + fireRate;

        GameObject newBullet = Instantiate(
            bullet,
            firePoint.position,
            firePoint.rotation
        );


        Destroy(newBullet, 10f);
        onFire?.Invoke();


        StartCoroutine(Knockback_Corutine());

        if (clipCurrent <= 0)
        {
            Reload();
        }
    }

    public void Reload()
    {
        if (isReloading)
            return;

        reloadCoroutine = StartCoroutine(Reload_Coroutine());
    }

    IEnumerator Reload_Coroutine()
    {
        isReloading = true;

        yield return new WaitForSeconds(reloadTime);

        clipCurrent = clipMax;

        isReloading = false;
        reloadCoroutine = null;
    }

    IEnumerator Knockback_Corutine()
    {
        yield return null;

        transform.localPosition -= new Vector3(Random.Range(-knockbackPosition.x, knockbackPosition.x), Random.Range(0, knockbackPosition.y), Random.Range(-knockbackPosition.z, -knockbackPosition.z * 0.5f));


        transform.localEulerAngles -= new Vector3(Random.Range(knockbackRotation.x * 0.5f, knockbackRotation.x), Random.Range(-knockbackRotation.y, knockbackRotation.y), Random.Range(-knockbackRotation.z, knockbackRotation.z));
    }
}
