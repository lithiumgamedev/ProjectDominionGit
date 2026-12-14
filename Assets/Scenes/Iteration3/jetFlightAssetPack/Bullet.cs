using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour {
    [SerializeField]
    float damage;
    [SerializeField]
    float lifetime;
    [SerializeField]
    float xSpeed;
    [SerializeField]
    float ySpeed;
    [SerializeField]
    float zSpeed;
    [SerializeField]
    LayerMask collisionMask;
    [SerializeField]
    float width;

    Plane owner;
    new Rigidbody rigidbody;
    Vector3 lastPosition;
    float startTime;

    public void Fire(Plane owner) {
        this.owner = owner;
        rigidbody = GetComponent<Rigidbody>();
        startTime = Time.time;
        rigidbody.AddRelativeForce(new Vector3(xSpeed, ySpeed, zSpeed), ForceMode.VelocityChange);
        rigidbody.AddForce(owner.Rigidbody.linearVelocity, ForceMode.VelocityChange);
        lastPosition = rigidbody.position;
    }

    public void FireGunnerStation() {
        rigidbody = GetComponent<Rigidbody>();
        startTime = Time.time;

        rigidbody.AddRelativeForce(new Vector3(xSpeed, ySpeed, zSpeed), ForceMode.VelocityChange);
        lastPosition = rigidbody.position;
    }

    void FixedUpdate() {
        if (Time.time > startTime + lifetime) {
            Destroy(gameObject);
            return;
        }

        var diff = rigidbody.position - lastPosition;
        lastPosition = rigidbody.position;

        Ray ray = new Ray(lastPosition, diff.normalized);
        RaycastHit hit;

        if (Physics.SphereCast(ray, width, out hit, diff.magnitude, collisionMask.value, QueryTriggerInteraction.Ignore)) {
            Plane other = hit.collider.GetComponent<Plane>();
            HomingMissileAdvanced HMA = hit.collider.GetComponent<HomingMissileAdvanced>();
            TargetOutpost TO = hit.collider.GetComponent<TargetOutpost>();
            SmallBarrageSpawner SBS = hit.collider.GetComponent<SmallBarrageSpawner>();
            LongRangeInterceptor L = hit.collider.GetComponent<LongRangeInterceptor>();
            GunnerStation GS = hit.collider.GetComponent<GunnerStation>();

            if (other != null && other != owner) {
                other.ApplyDamage(damage);
            }
            if (HMA != null) {
                HMA.ApplyDamage(damage);
            }
            if (TO != null) {
                TO.ApplyDamage(damage);
            }
            if (GS != null) {
                    GS.ApplyDamage(damage);
                }
            if (SBS != null) {
                SBS.ApplyDamage(damage);
            }
            if (L != null) {
                L.ApplyDamage(damage);
            }
            //addtheBarrageShi

            Destroy(gameObject);
        }
    }
}
