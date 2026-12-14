using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.UI;
using Unity.VisualScripting;
using NUnit.Framework;

public class Plane : MonoBehaviour {
    [SerializeField] private GameManagerIt3 GM;
    [SerializeField] private Iteration4GmaeManager GM4;
    [SerializeField] private Lieration4DialogueManager LD;
    [SerializeField] private bool is4;
    [SerializeField] private Transform spawnPos;
    [SerializeField] float maxHealth; 
    [SerializeField]
    float health;
    [SerializeField]
    float thrust;
    [SerializeField]
    float maxThrust;
    [SerializeField]
    float throttleSpeed;
    [SerializeField]
    float gLimit;
    [SerializeField]
    float gLimitPitch;

    [Header("Lift")]
    [SerializeField]
    float liftPower;
    [SerializeField]
    AnimationCurve liftAOACurve;
    [SerializeField]
    float inducedDrag;
    [SerializeField]
    AnimationCurve inducedDragCurve;
    [SerializeField]
    float rudderPower;
    [SerializeField]
    AnimationCurve rudderAOACurve;
    [SerializeField]
    AnimationCurve rudderInducedDragCurve;
    [SerializeField]
    float flapsLiftPower;
    [SerializeField]
    float flapsAOABias;
    [SerializeField]
    float flapsDrag;
    [SerializeField]
    float flapsRetractSpeed;

    [Header("Steering")]
    [SerializeField]
    Vector3 centerOfMassOffset;
    [SerializeField]
    Vector3 turnSpeed;
    [SerializeField]
    Vector3 turnAcceleration;
    [SerializeField]
    AnimationCurve steeringCurve;

    [Header("Drag")]
    [SerializeField]
    AnimationCurve dragForward;
    [SerializeField]
    AnimationCurve dragBack;
    [SerializeField]
    AnimationCurve dragLeft;
    [SerializeField]
    AnimationCurve dragRight;
    [SerializeField]
    AnimationCurve dragTop;
    [SerializeField]
    AnimationCurve dragBottom;
    [SerializeField]
    Vector3 angularDrag;
    [SerializeField]
    float airbrakeDrag;

    [Header("Misc")]
    [SerializeField]
    List<Collider> landingGear;
    [SerializeField]
    PhysicsMaterial landingGearBrakesMaterial;
    [SerializeField]
    List<GameObject> graphics;
    [SerializeField]
    GameObject damageEffect;
    [SerializeField]
    GameObject deathEffect;
    [SerializeField]
    bool flapsDeployed;
    [SerializeField]
    float initialSpeed;
    [SerializeField]
    float radarAltimeterMaxDistance;
    [SerializeField]
    LayerMask radarAltMask;
    [SerializeField]
    float radarAltGroundedThreshold;

    [Header("Weapons")]
    [SerializeField]
    List<Transform> hardpoints;
    [SerializeField]
    Target target;
    [SerializeField]
    float lockRange;
    [SerializeField]
    float lockSpeed;
    [SerializeField]
    float lockAngle;
    [SerializeField]
    [Tooltip("Firing rate in Rounds Per Minute")]
    float cannonFireRate;
    [SerializeField]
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
    float exDamage;

    [Header("UI")] 
    [SerializeField] private TextMeshProUGUI gDisplay;
    [SerializeField] private TextMeshProUGUI altDisplay;
    [SerializeField] private TextMeshProUGUI altmultiplyer;
    [SerializeField] private TextMeshProUGUI speedDisplay;
    [SerializeField] private TextMeshProUGUI integrityDisplay;
    [SerializeField] private TextMeshProUGUI thrustDisplay;
    [SerializeField] private Image thrustDisplayImg;

    [SerializeField] private Image mainImage;
    [SerializeField] private TextMeshProUGUI lockedOnIndicator;
    [SerializeField] private TextMeshProUGUI EngineFailIndicator;
    public bool lockedOn;
    public bool canFly;
    public bool isRocket;
    


    //new PlaneAnimation animation;

    bool crashed;
    float throttleInput;
    Vector3 controlInput;
    float radarAlt;

    int canonCounter;
    float warningTimer;
    bool warningIndicatorVisible;

    float engineTimer;
    bool engineIndicatorVisible;

    Vector3 lastVelocity;
    PhysicsMaterial landingGearDefaultMaterial;

    int missileIndex;
    List<float> missileReloadTimers;
    float missileDebounceTimer;
    Vector3 missileLockDirection;

    bool cannonFiring;
    float cannonDebounceTimer;
    float cannonFiringTimer;
    bool enginesDestroyed;

    public bool Dead { get; private set; }

    public Rigidbody Rigidbody { get; private set; }
    public float Throttle;
    public Vector3 EffectiveInput { get; private set; }
    public Vector3 Velocity { get; private set; }
    public Vector3 GForce { get; private set; }
    public Vector3 LocalVelocity { get; private set; }
    public Vector3 LocalGForce { get; private set; }

    /// <summary>
    /// Local Angular Velocity in radians/second
    /// </summary>
    public Vector3 LocalAngularVelocity { get; private set; }

    /// <summary>
    /// Pitch, yaw, and roll. Stored in X, Y, and Z respectively
    /// </summary>
    public Vector3 PitchYawRoll { get; private set; }

    public float AngleOfAttack { get; private set; }
    public float AngleOfAttackYaw { get; private set; }
    public bool AirbrakeDeployed { get; private set; }

    public bool FlapsDeployed {
        get {
            return flapsDeployed;
        }
        private set {
            flapsDeployed = value;

            foreach (var lg in landingGear) {
                lg.enabled = value;
            }
        }
    }

    public float RadarAltimeter {
        get {
            return radarAlt;
        }
    }

    public bool Grounded {
        get {
            return flapsDeployed && radarAlt < radarAltGroundedThreshold;
        }
    }

    public bool MissileLocked { get; private set; }
    public bool MissileTracking { get; private set; }
    public Target Target {
        get {
            return target;
        }
    }
    public Vector3 MissileLockDirection {
        get {
            return Rigidbody.rotation * missileLockDirection;
        }
    }

    void Start() {
        //animation = GetComponent<PlaneAnimation>();
        Rigidbody = GetComponent<Rigidbody>();

        if (landingGear.Count > 0) {
            landingGearDefaultMaterial = landingGear[0].sharedMaterial;
        }

        missileReloadTimers = new List<float>(hardpoints.Count);

        foreach (var h in hardpoints) {
            missileReloadTimers.Add(0);
        }

        missileLockDirection = Vector3.forward;

        Rigidbody.centerOfMass = centerOfMassOffset;
        Rigidbody.linearVelocity = Rigidbody.rotation * new Vector3(0, 0, initialSpeed);

        health = maxHealth;
    }

    public void Respawn()        //////////////////////////////////////////////////////////////////////////
    {
        MissileLocked = false;
        Rigidbody = GetComponent<Rigidbody>();
        Rigidbody.isKinematic = false;
        if (landingGear.Count > 0) {
            landingGearDefaultMaterial = landingGear[0].sharedMaterial;
        }

        missileLockDirection = Vector3.forward;

        Rigidbody.centerOfMass = centerOfMassOffset;
        Rigidbody.linearVelocity = Rigidbody.rotation * new Vector3(0, 0, initialSpeed);

        health = maxHealth;
        ApplyDamage(0);
        transform.position = spawnPos.position;
        transform.rotation = spawnPos.rotation;

        foreach (GameObject obj in graphics)
        {
            obj.SetActive(true);
        }
        enginesDestroyed = false;
        maxThrust = thrust;
        FlapsDeployed = true;
        Dead = false;
        health = maxHealth;
        //change cam and shi
    }
    
    void Update()
    {
        if(canFly != true)
        {
            Rigidbody.isKinematic = true;
        }
        else
        {
            Rigidbody.isKinematic = false;
        }
        gDisplay.text = "G: " + (LocalGForce.y).ToString("F0");
        speedDisplay.text = (LocalVelocity.z * 20f).ToString("F0") + " km/h";

        if(enginesDestroyed) 
        {
            maxThrust = 0;
        }
        if (enginesDestroyed)
        {
            engineTimer -= Time.deltaTime;
            if (engineTimer <= 0f)
            {
                engineIndicatorVisible = !engineIndicatorVisible;
                if (engineIndicatorVisible)
                {
                    EngineFailIndicator.text = "ENGINE FAILURE";
                }
                else
                {
                    EngineFailIndicator.text = "";
                }
                engineTimer = 0.34f;
            }
        }
        else
        {
            if (engineIndicatorVisible)
            {
                engineIndicatorVisible = false;
                EngineFailIndicator.text = "";
            }
            engineTimer = 0f;
        }
        var integrity = Mathf.InverseLerp(maxHealth/3, 300f, health);
        integrityDisplay.text = "Integrity: " + (integrity * 100).ToString("F0") + "%";
        
        var c = mainImage.color;
        var a = Mathf.Lerp(0f, 0.4f, integrity * 0.4f);
        c.a = a;
        mainImage.color = c;

        if(enginesDestroyed)
        {
            thrustDisplay.text = "0%";
            thrustDisplayImg.fillAmount = 0;
        }
        else
        {
            var amount = Mathf.Clamp01(Throttle);
            thrustDisplayImg.fillAmount = amount;
            thrustDisplay.text = (amount * 100).ToString("F0") + "%";
        }

        altDisplay. text = "alt: " + Rigidbody.transform.position.y.ToString("F0") + "m";

        if (lockedOn)
        {
            warningTimer -= Time.deltaTime;
            if (warningTimer <= 0f)
            {
                warningIndicatorVisible = !warningIndicatorVisible;
                if (warningIndicatorVisible)
                {
                    lockedOnIndicator.text = "MISSILE LOCK";
                }
                else
                {
                    lockedOnIndicator.text = "";
                }
                warningTimer = 0.34f;
            }
        }
        else
        {
            if (warningIndicatorVisible)
            {
                warningIndicatorVisible = false;
                lockedOnIndicator.text = "";
            }
            warningTimer = 0f;
        }
    }

    public void SetThrottleInput(float input) {
        if (Dead) return;
        throttleInput = input;
    }

    public void SetControlInput(Vector3 input) {
        if (Dead) return;
        controlInput = Vector3.ClampMagnitude(input, 1);
    }

    public void SetCannonInput(bool input) {
        if (Dead) return;
        cannonFiring = input;
    }

    public void ToggleFlaps() {
        if (LocalVelocity.z < flapsRetractSpeed) {
            FlapsDeployed = !FlapsDeployed;
        }
    }

    public void ApplyDamage(float damage) 
    {
        health -= damage;

        if(health <= maxHealth/3)
        {
            enginesDestroyed = true;
        }
        if(health <= 0)
        {
            Die(true);
        }
    }

    void Die(bool explode) 
    {
        if (Dead == true) return;
        if(isRocket && LD.ended == false)
        {
            LD.StartCoroutine(LD.Crashed());
            return;
        }
        Dead = true;
        health = 0f;
        throttleInput = 0;
        Throttle = 0;
        
        cannonFiring = false;
        Rigidbody.isKinematic = true;

        foreach (GameObject graphic in graphics)
        {
            graphic.SetActive(false);
        }

        if(explode)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
            Collider[] colliders = Physics.OverlapSphere(transform.position, 50, Physics.AllLayers, QueryTriggerInteraction.Ignore);

            foreach (Collider col in colliders)
            {
                HomingMissileAdvanced HMA = col.gameObject.GetComponent<HomingMissileAdvanced>();
                TargetOutpost TO = col.gameObject.GetComponent<TargetOutpost>();
                SmallBarrageSpawner SBS = col.gameObject.GetComponent<SmallBarrageSpawner>();
                LongRangeInterceptor L = col.gameObject.GetComponent<LongRangeInterceptor>();
                GunnerStation GS = col.gameObject.GetComponent<GunnerStation>();
                Reactor R = col.gameObject.GetComponent<Reactor>();

                if (HMA != null) {
                    HMA.ApplyDamage(exDamage);
                }
                if (TO != null) {
                    TO.ApplyDamage(exDamage);
                }
                if (SBS != null) {
                    SBS.ApplyDamage(exDamage);
                }
                if (L != null) {
                    L.ApplyDamage(exDamage);
                }
                if (GS != null) {
                    GS.Destroy();
                }
                if (R != null) {
                    R.Destroy();
                }
            }
        }
        else
        {
            //no explosion so like only water
        }

        if(is4)
        {
            GM4.Died();
        }
        else
        {
            GM.Died();
        }
        

        //damageEffect.GetComponent<ParticleSystem>().Pause();
        //deathEffect.SetActive(true);
    }

    void UpdateThrottle(float dt) {
        float target = 0;
        if (throttleInput > 0) target = 1;

        //throttle input is [-1, 1]
        //throttle is [0, 1]
        Throttle = Mathf.MoveTowards(Throttle, target, throttleSpeed * Mathf.Abs(throttleInput) * dt);

        AirbrakeDeployed = Throttle == 0 && throttleInput == -1;

        if (AirbrakeDeployed) {
            foreach (var lg in landingGear) {
                lg.sharedMaterial = landingGearBrakesMaterial;
            }
        } else {
            foreach (var lg in landingGear) {
                lg.sharedMaterial = landingGearDefaultMaterial;
            }
        }
    }

    void UpdateFlaps() {
        if (LocalVelocity.z > flapsRetractSpeed) {
            FlapsDeployed = false;
        }
    }

    void CalculateAngleOfAttack() {
        if (LocalVelocity.sqrMagnitude < 0.1f) {
            AngleOfAttack = 0;
            AngleOfAttackYaw = 0;
            return;
        }

        AngleOfAttack = Mathf.Atan2(-LocalVelocity.y, LocalVelocity.z);
        AngleOfAttackYaw = Mathf.Atan2(LocalVelocity.x, LocalVelocity.z);
    }

    static float MapAngleTo180(float angle) {
        return Mathf.DeltaAngle(0f, angle);
    }

    void CalculatePitchYawRoll() {
        Vector3 euler = Rigidbody.rotation.eulerAngles;
        euler.x = -MapAngleTo180(euler.x);
        euler.y = MapAngleTo180(euler.y);
        euler.z = -MapAngleTo180(euler.z);

        PitchYawRoll = euler;
    }

    void CalculateGForce(float dt) {
        var invRotation = Quaternion.Inverse(Rigidbody.rotation);
        var acceleration = (Velocity - lastVelocity) / dt;
        GForce = acceleration / 9.81f;
        LocalGForce = invRotation * acceleration;
        lastVelocity = Velocity;
    }

    void CalculateState(float dt) {
        var invRotation = Quaternion.Inverse(Rigidbody.rotation);
        Velocity = Rigidbody.linearVelocity;
        LocalVelocity = invRotation * Velocity;  //transform world velocity into local space
        LocalAngularVelocity = invRotation * Rigidbody.angularVelocity;  //transform into local space

        CalculateAngleOfAttack();
        CalculatePitchYawRoll();
    }

    void UpdateThrust() {
        Rigidbody.AddRelativeForce(Throttle * maxThrust * Vector3.forward);
    }

    static Vector3 Scale6(Vector3 input, float right, float left, float top, float bottom, float forward, float back) {
        return new Vector3(
            input.x * (input.x >= 0f ? right : left),
            input.y * (input.y >= 0f ? top : bottom),
            input.z * (input.z >= 0f ? forward : back)
        );
    }

    void UpdateDrag() {
        var lv = LocalVelocity;
        var lv2 = lv.sqrMagnitude;  //velocity squared

        float airbrakeDrag = AirbrakeDeployed ? this.airbrakeDrag : 0;
        float flapsDrag = FlapsDeployed ? this.flapsDrag : 0;

        //calculate coefficient of drag depending on direction on velocity
        var coefficient = Scale6(
            lv.normalized,
            dragRight.Evaluate(Mathf.Abs(lv.x)), dragLeft.Evaluate(Mathf.Abs(lv.x)),
            dragTop.Evaluate(Mathf.Abs(lv.y)), dragBottom.Evaluate(Mathf.Abs(lv.y)),
            dragForward.Evaluate(Mathf.Abs(lv.z)) + airbrakeDrag + flapsDrag,   //include extra drag for forward coefficient
            dragBack.Evaluate(Mathf.Abs(lv.z))
        );

        var drag = coefficient.magnitude * lv2 * -lv.normalized;    //drag is opposite direction of velocity

        Rigidbody.AddRelativeForce(drag);
    }

    Vector3 CalculateLift(float angleOfAttack, Vector3 rightAxis, float liftPower, AnimationCurve aoaCurve, AnimationCurve inducedDragCurve) {
        var liftVelocity = Vector3.ProjectOnPlane(LocalVelocity, rightAxis);    //project velocity onto YZ plane
        var v2 = liftVelocity.sqrMagnitude;                                     //square of velocity

        //lift = velocity^2 * coefficient * liftPower
        //coefficient varies with AOA
        var liftCoefficient = aoaCurve.Evaluate(angleOfAttack * Mathf.Rad2Deg);
        var liftForce = v2 * liftCoefficient * liftPower;

        //lift is perpendicular to velocity
        var liftDirection = Vector3.Cross(liftVelocity.normalized, rightAxis);
        var lift = liftDirection * liftForce;

        //induced drag varies with square of lift coefficient
        var dragForce = liftCoefficient * liftCoefficient;
        var dragDirection = -liftVelocity.normalized;
        var inducedDrag = dragDirection * v2 * dragForce * this.inducedDrag * inducedDragCurve.Evaluate(Mathf.Max(0, LocalVelocity.z));

        return lift + inducedDrag;
    }

    void UpdateLift() {
        if (LocalVelocity.sqrMagnitude < 1f) return;

        float flapsLiftPower = FlapsDeployed ? this.flapsLiftPower : 0;
        float flapsAOABias = FlapsDeployed ? this.flapsAOABias : 0;

        var liftForce = CalculateLift(
            AngleOfAttack + (flapsAOABias * Mathf.Deg2Rad), Vector3.right,
            liftPower + flapsLiftPower,
            liftAOACurve,
            inducedDragCurve
        );

        var yawForce = CalculateLift(AngleOfAttackYaw, Vector3.up, rudderPower, rudderAOACurve, rudderInducedDragCurve);

        Rigidbody.AddRelativeForce(liftForce);
        Rigidbody.AddRelativeForce(yawForce);
    }

    void UpdateAngularDrag() {
        var av = LocalAngularVelocity;
        var drag = av.sqrMagnitude * -av.normalized;    //squared, opposite direction of angular velocity
        Rigidbody.AddRelativeTorque(Vector3.Scale(drag, angularDrag), ForceMode.Acceleration);  //ignore rigidbody mass
    }

    Vector3 CalculateGForce(Vector3 angularVelocity, Vector3 velocity) {
        //estiamte G Force from angular velocity and velocity
        //Velocity = AngularVelocity * Radius
        //G = Velocity^2 / R
        //G = (Velocity * AngularVelocity * Radius) / Radius
        //G = Velocity * AngularVelocity
        //G = V cross A
        return Vector3.Cross(angularVelocity, velocity);
    }

    Vector3 CalculateGForceLimit(Vector3 input) {
        return Scale6(input,
            gLimit, gLimitPitch,    //pitch down, pitch up
            gLimit, gLimit,         //yaw
            gLimit, gLimit          //roll
        ) * 9.81f;
    }

    float CalculateGLimiter(Vector3 controlInput, Vector3 maxAngularVelocity) {
        if (controlInput.magnitude < 0.01f) {
            return 1;
        }

        //if the player gives input with magnitude less than 1, scale up their input so that magnitude == 1
        var maxInput = controlInput.normalized;

        var limit = CalculateGForceLimit(maxInput);
        var maxGForce = CalculateGForce(Vector3.Scale(maxInput, maxAngularVelocity), LocalVelocity);

        if (maxGForce.magnitude > limit.magnitude) {
            //example:
            //maxGForce = 16G, limit = 8G
            //so this is 8 / 16 or 0.5
            return limit.magnitude / maxGForce.magnitude;
        }

        return 1;
    }

    float CalculateSteering(float dt, float angularVelocity, float targetVelocity, float acceleration) {
        var error = targetVelocity - angularVelocity;
        var accel = acceleration * dt;
        return Mathf.Clamp(error, -accel, accel);
    }

    void UpdateSteering(float dt) {
        var speed = Mathf.Abs(LocalVelocity.z);
        var steeringPower = steeringCurve.Evaluate(speed);

        var gForceScaling = CalculateGLimiter(controlInput, turnSpeed * Mathf.Deg2Rad * steeringPower);

        var targetAV = Vector3.Scale(controlInput, turnSpeed * steeringPower * gForceScaling);
        var av = LocalAngularVelocity * Mathf.Rad2Deg;

        var correction = new Vector3(
            CalculateSteering(dt, av.x, targetAV.x, turnAcceleration.x * steeringPower),
            CalculateSteering(dt, av.y, targetAV.y, turnAcceleration.y * steeringPower),
            CalculateSteering(dt, av.z, targetAV.z, turnAcceleration.z * steeringPower)
        );

        Rigidbody.AddRelativeTorque(correction * Mathf.Deg2Rad, ForceMode.VelocityChange);    //ignore rigidbody mass

        var correctionInput = new Vector3(
            Mathf.Clamp((targetAV.x - av.x) / turnAcceleration.x, -1, 1),
            Mathf.Clamp((targetAV.y - av.y) / turnAcceleration.y, -1, 1),
            Mathf.Clamp((targetAV.z - av.z) / turnAcceleration.z, -1, 1)
        );

        var effectiveInput = (correctionInput + controlInput) * gForceScaling;

        EffectiveInput = new Vector3(
            Mathf.Clamp(effectiveInput.x, -1, 1),
            Mathf.Clamp(effectiveInput.y, -1, 1),
            Mathf.Clamp(effectiveInput.z, -1, 1)
        );
    }

    void UpdateWeapons(float dt) {
        UpdateWeaponCooldown(dt);
        UpdateCannon(dt);
    }

    void UpdateWeaponCooldown(float dt) {
        cannonDebounceTimer = Mathf.Max(0, cannonDebounceTimer - dt);
        cannonFiringTimer = Mathf.Max(0, cannonFiringTimer - dt);

        for (int i = 0; i < missileReloadTimers.Count; i++) {
            missileReloadTimers[i] = Mathf.Max(0, missileReloadTimers[i] - dt);

            if (missileReloadTimers[i] == 0) {
                //animation.ShowMissileGraphic(i, true);
            }
        }
    }


    void UpdateCannon(float dt) {
        if (cannonFiring && cannonFiringTimer == 0) {
            cannonFiringTimer = 60f / cannonFireRate;

            var spread = Random.insideUnitCircle * cannonSpread;
            var cannonSpawnPoint = canon();
            var bulletGO = Instantiate(bulletPrefab, cannonSpawnPoint.position, cannonSpawnPoint.rotation * Quaternion.Euler(spread.x, spread.y, 0));
            var bullet = bulletGO.GetComponent<Bullet>();
            bullet.Fire(this);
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

    void UpdateRadarAltimeter() {
        Vector3 pos = Rigidbody.position;
        Vector3 dir = Vector3.down;

        Ray ray = new Ray(pos, dir);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, radarAltimeterMaxDistance, radarAltMask)) {
            radarAlt = hit.distance;
        } else {
            radarAlt = float.PositiveInfinity;
        }
    }

    void FixedUpdate() {
        float dt = Time.fixedDeltaTime;

        //calculate at start, to capture any changes that happened externally
        CalculateState(dt);
        CalculateGForce(dt);
        UpdateFlaps();

        //handle user input
        UpdateThrottle(dt);

        if (!Dead) {
            //apply updates
            UpdateThrust();
            UpdateLift();
            UpdateSteering(dt);
        } else {
            Vector3 vel = Rigidbody.linearVelocity;

            if (!crashed && vel.sqrMagnitude > 1) {
                //align with velocity
                Vector3 up = Rigidbody.rotation * Vector3.up;
                Vector3 forward = vel.normalized;
                Rigidbody.rotation = Quaternion.LookRotation(forward, up);
            }
        }

        UpdateDrag();
        UpdateAngularDrag();

        //calculate again, so that other systems can read this plane's state
        CalculateState(dt);

        //update weapon state
        UpdateWeapons(dt);

        UpdateRadarAltimeter();
    }

    void OnCollisionEnter(Collision collision) 
    {
        if(isRocket)
        {
            if(collision.gameObject.CompareTag("ground") && LD.ended == false)
            {
                LD.StartCoroutine(LD.Crashed());
                return;
            }
            if(collision.gameObject.CompareTag("mainTower") && LD.ended == false)
            {
                LD.StartCoroutine(LD.DestroyedTheCity());
                return;
            }
            if(collision.gameObject.CompareTag("dataStation") && LD.ended == false)
            {
                LD.StartCoroutine(LD.DestroyedItself());
                //Rigidbody.isKinematic = true;

                return;
            }
        }
        if(collision.gameObject.CompareTag("ground") || collision.gameObject.CompareTag("mainTower"))
        {
            if(enginesDestroyed)
            {
                Die(true);
            }
            else
            {
                ApplyDamage(100);
            }
            
        }

        if(collision.gameObject.CompareTag("water"))
        {
            Die(false);
        }

        if(collision.gameObject.CompareTag("outpost"))
        {
            Die(true);
        }
    }

}
