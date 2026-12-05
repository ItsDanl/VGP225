using UnityEngine;

public static class KinematicSteering
{
    public static Vector3 Seek(Vector3 position, Vector3 target, float maxSpeed)
    {
        return Flatten(target - position).normalized * maxSpeed;
    }

    public static Vector3 Flee(Vector3 position, Vector3 threat, float maxSpeed)
    {
        return Flatten(position - threat).normalized * maxSpeed;
    }

    public static Vector3 Arrive(Vector3 position, Vector3 target, float maxSpeed, float arriveRadius, float timeToTarget)
    {
        Vector3 toTarget = Flatten(target - position);
        if (toTarget.magnitude < arriveRadius) return Vector3.zero;
        return Vector3.ClampMagnitude(toTarget / timeToTarget, maxSpeed);
    }

    public static Vector3 SeekAndArrive(Vector3 position, Vector3 target, float maxSpeed, float slowRadius, float arriveRadius, float timeToTarget)
    {
        if (Flatten(target - position).magnitude > slowRadius) return Seek(position, target, maxSpeed);
        return Arrive(position, target, maxSpeed, arriveRadius, timeToTarget);
    }

    public static Vector3 Pursue(Vector3 position, Vector3 target, Vector3 targetVelocity, float maxSpeed, float maxPrediction)
    {
        float prediction = Mathf.Min(Flatten(target - position).magnitude / maxSpeed, maxPrediction);
        return Seek(position, target + targetVelocity * prediction, maxSpeed);
    }

    public static Vector3 Wander(ref float orientation, float maxSpeed, float maxRotation)
    {
        orientation += (Random.value - Random.value) * maxRotation * Time.deltaTime;
        return Quaternion.Euler(0f, orientation, 0f) * Vector3.forward * maxSpeed;
    }

    public static Vector3 Flatten(Vector3 v)
    {
        v.y = 0f;
        return v;
    }
}
