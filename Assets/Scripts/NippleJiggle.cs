using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NippleJiggle : MonoBehaviour
{
    public Transform driverTransform;
    public bool rightArm;
    float signedXAngle;
    float signedYangle;
    Quaternion idleRotation;

    public float xEffectMultiplier = .5f;

    [Header("Spring Settings")]
    public float stiffness = 150f;
    public float damping = 10f;

    private Vector3 velocity;
    

    void Start()
    {
        idleRotation = transform.rotation;
    }

    void Update()
    {
        UpdateSignedAngles();

        Quaternion targetRotation = Quaternion.AngleAxis(signedXAngle * xEffectMultiplier, Vector3.up) * idleRotation;

        ApplySpring(targetRotation);
    }

    void ApplySpring(Quaternion _targetRotation)
    {
        Vector3 displacement = _targetRotation.eulerAngles - transform.eulerAngles;

        if(displacement.y > 180) displacement.y -= 360;
        if(displacement.x > 180) displacement.x -= 360;
        if(displacement.z > 180) displacement.z -= 360;
        if(displacement.x < -180) displacement.x += 360;
        if(displacement.y < -180) displacement.y += 360;
        if(displacement.z < -180) displacement.z += 360;

        Debug.Log(displacement);

        Vector3 force = displacement * stiffness - velocity * damping;

        velocity += force * Time.deltaTime;
    
        transform.eulerAngles += velocity * Time.deltaTime;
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
        signedYangle = Mathf.Lerp(-180, 180, (yAngle + 1)/2);
    }
}
