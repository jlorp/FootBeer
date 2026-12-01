using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NippleJiggle : MonoBehaviour
{
    public Transform driverTransform;
    public bool rightArm;
    float signedXAngle;
    float signedYAngle;
    Quaternion idleRotation;
    Vector3 idlePosition;

    public float xEffectMultiplier = .5f;
    public float yEffectMultiplier = .2f;

    [Header("Spring Settings")]
    public float stiffness = 150f;
    public float damping = 10f;

    private Vector3 angularVelocity;
    private Vector3 velocity;
    

    void Start()
    {
        idleRotation = transform.rotation;
        idlePosition = transform.position;
    }

    void Update()
    {
        UpdateSignedAngles();

        Quaternion targetRotation = Quaternion.AngleAxis(signedXAngle * xEffectMultiplier, Vector3.up) * idleRotation;

        Vector3 targetPosition = idlePosition + Vector3.forward * -signedXAngle * .00075f;
        if(rightArm) targetPosition = idlePosition + Vector3.forward * signedXAngle * .00075f;
        ApplySpring(targetRotation, targetPosition);
    }

    void ApplySpring(Quaternion _targetRotation, Vector3 _targetPosition)
    {
        Vector3 displacement = GetShortestRotation(_targetRotation.eulerAngles, transform.eulerAngles);
        Vector3 force = displacement * stiffness - angularVelocity * damping;

        angularVelocity += force * Time.deltaTime;
    
        transform.eulerAngles += angularVelocity * Time.deltaTime;

        Vector3 _displacement = _targetPosition - transform.position;
        Vector3 _force = _displacement * stiffness - velocity * damping;
        velocity += _force * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;

    }

    Vector3 GetShortestRotation(Vector3 _from, Vector3 _to)
    {
        Vector3 displacement = _from - _to;
        if(displacement.y > 180) displacement.y -= 360;
        if(displacement.x > 180) displacement.x -= 360;
        if(displacement.z > 180) displacement.z -= 360;
        if(displacement.x < -180) displacement.x += 360;
        if(displacement.y < -180) displacement.y += 360;
        if(displacement.z < -180) displacement.z += 360;
        return displacement;
    }

    void UpdateSignedAngles()
    {
        Vector3 xAngle = driverTransform.right;
        xAngle.y=0;
        xAngle = xAngle.normalized;

        if(rightArm) signedXAngle = Vector3.SignedAngle(Vector3.right, xAngle, Vector3.up);
        if(!rightArm) signedXAngle = Vector3.SignedAngle(Vector3.right, -xAngle, Vector3.up);

        float yAngle = driverTransform.right.y;
        yAngle = -yAngle;
        signedYAngle = Mathf.Lerp(-180, 180, (yAngle + 1)/2);
    }
}
