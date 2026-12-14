using UnityEngine;

public class GunnerStation : MonoBehaviour
{
    public float cannonFireRate; [SerializeField]
    float cannonDebounceTime;
    [SerializeField]
    float cannonSpread;
    [SerializeField]
    Transform cannon1SpawnPoint;
    [SerializeField]
    Transform cannon2SpawnPoint;
    [SerializeField]
    GameObject bulletPrefab;
    [SerializeField]
    float bulletspeed;
    [SerializeField]
    GameObject gun;
    [SerializeField]
    Plane target;
    [SerializeField] private float rotSpeed;
    [SerializeField] private float minDistPred;
    [SerializeField] private float maxTimePred;
    [SerializeField] private GameObject explosion;
    [SerializeField] private GameObject graphics;
    [SerializeField] bool canBeDamagedByBullets = false;
    [SerializeField] bool is4 = false;
    [SerializeField] private float maxHealth;
    [SerializeField] private float health;
    bool cannonFiring;
    float cannonDebounceTimer;
    float cannonFiringTimer;
    int canonCounter;
    private Vector3 sPred;

    void Start()
    {
        target = FindFirstObjectByType<Plane>();
        health = maxHealth;
    }

    void FixedUpdate()
    {
        Predict();
        Rotate();
        float fd = Time.fixedDeltaTime;
        UpdateWeapons(fd);
    }
    void Predict()
    {
        Vector3 gunPos = cannon1SpawnPoint.position;
        Vector3 targetPos = target.Rigidbody.position;
        Vector3 targetVelocity = target.Rigidbody.linearVelocity;

        Vector3 displacment = targetPos - gunPos;

        float a = Vector3.Dot(targetVelocity, targetVelocity) - bulletspeed * bulletspeed;
        float b = 2f * Vector3.Dot(displacment, targetVelocity);
        float c = Vector3.Dot(displacment, displacment);

        float discriminant = b * b - 4f * a * c;

        if (discriminant < 0)
        {
            sPred = targetPos;
            return;
        }

        float t1 = (-b - Mathf.Sqrt(discriminant)) / (2f * a);
        float t2 = (-b + Mathf.Sqrt(discriminant)) / (2f * a);

        float predTime = float.MaxValue;

        if (t1 > 0) predTime = t1;
        if (t2 > 0 && t2 < predTime) predTime = t2;

        if (predTime == float.MaxValue)
        {
            sPred = targetPos;
            return;
        }

        predTime = Mathf.Clamp(predTime, 0f, maxTimePred);

        sPred = targetPos + targetVelocity * predTime;
    }

    void Rotate()
    {
        var head = sPred - gun.transform.position;
        var rot = Quaternion.LookRotation(head);
        gun.transform.rotation = Quaternion.RotateTowards(gun.transform.rotation, rot, rotSpeed * Time.fixedDeltaTime);
    }
    void UpdateWeapons(float dt) {
        UpdateWeaponCooldown(dt);
        UpdateCannon(dt);
    }

    void UpdateWeaponCooldown(float dt) {
        cannonDebounceTimer = Mathf.Max(0, cannonDebounceTimer - dt);
        cannonFiringTimer = Mathf.Max(0, cannonFiringTimer - dt);
    }
    void UpdateCannon(float dt) {
        if (cannonFiring && cannonFiringTimer == 0) {
            cannonFiringTimer = 60f / cannonFireRate;

            var spread = Random.insideUnitCircle * cannonSpread;
            var cannonSpawnPoint = canon();
            var bulletGO = Instantiate(bulletPrefab, cannonSpawnPoint.position, cannonSpawnPoint.rotation * Quaternion.Euler(spread.x, spread.y, 0));
            var bullet = bulletGO.GetComponent<Bullet>();
            bullet.FireGunnerStation();
            canonCounter += 1;
            if(canonCounter == 2)
            {
                canonCounter = 0;
            }
        }
    }

    Transform canon()
    {
        if (canonCounter > 0)
        {
            return cannon2SpawnPoint;
        }
        else
        {
            return cannon1SpawnPoint;
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cannonFiring = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cannonFiring = false;
        }
    }
    public void ApplyDamage(float amount)
    {
        if(canBeDamagedByBullets == true)
        {
            health -= amount;
            if (health <= 0) Destroy();
        }
    }

    public void Destroy()
    {
        if(is4) graphics.SetActive(false);
        //BGM.targetAmount -= 1;
        Instantiate(explosion, transform.position, Quaternion.identity);
        health = maxHealth;
        gameObject.SetActive(false);
    }

    
    
}
