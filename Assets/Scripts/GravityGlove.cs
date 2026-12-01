using UnityEngine;
using UnityEngine.InputSystem;

public class GravityGlove : MonoBehaviour
{
    public Transform aimPoint;
    public Transform catchPoint;
    public Transform playerVR;
    public LineRenderer aimLine;
    private Rigidbody lockedObject;

    //Este Input es el que nos permite asignar el botón del XR
    public InputActionProperty pullAction;
    public LayerMask gravityLayer;
    public Color aimColor = Color.navajoWhite;
    public Color lockedColor = Color.hotPink;

    public float maxDistance = 10;
    public float travelTime = .5f;
    public float gestureThreshold = 600;
    private float angularSpeed;
    private Quaternion previousRotation;

    private Quaternion GetRelativeRotation()
    {
        return Quaternion.Inverse(playerVR.rotation) * aimPoint.rotation;
    }

    private void OnEnable()
    {
        previousRotation = GetRelativeRotation();
    }

    private void Update()
    {
        DetectMotion();

        if (pullAction.action.WasPressedThisFrame())
            LockObject();

        if (pullAction.action.WasReleasedThisFrame())
        {
            lockedObject = null;
        }

        else if (pullAction.action.IsPressed() && lockedObject != null)
        {
            if (angularSpeed >= gestureThreshold)
            {
                PullObject();
                lockedObject = null;
            }

        }

        UpdateAimLine();
    }

    void PullObject()
    {
        if (lockedObject == null || lockedObject.isKinematic)
        {
            return;
        }

        //Para que aunque apuntemos al centro del objeto, siempre lo atraigamos desde su centro de masa
        Vector3 displacement = catchPoint.position - lockedObject.worldCenterOfMass;
        Vector3 gravity = lockedObject.useGravity ? Physics.gravity : Vector3.zero;

        Vector3 velocity = displacement / travelTime - gravity * travelTime / 2f;
        lockedObject.linearVelocity = velocity;
    }

    void LockObject()
    {
        lockedObject = null;
        if (Physics.Raycast(aimPoint.position, aimPoint.forward, out RaycastHit hit, maxDistance, gravityLayer))
        {
            if (hit.rigidbody != null && !hit.rigidbody.isKinematic)
            {
                lockedObject = hit.rigidbody;
            }
        }
    }

    void UpdateAimLine()
    {
        Vector3 endPoint = aimPoint.position + aimPoint.forward * maxDistance;
        Color lineColor = aimColor;

        if(lockedObject != null)
        {
            endPoint = lockedObject.worldCenterOfMass;
            lineColor = lockedColor;
        }

        if (Physics.Raycast(aimPoint.position, aimPoint.forward, out RaycastHit hit, maxDistance, gravityLayer))
        {
            endPoint = hit.point;
        }

        aimLine.SetPosition(0, aimPoint.position);
        aimLine.SetPosition(1, endPoint);
        aimLine.startColor = lineColor;
        aimLine.endColor = lineColor;
    }

    void DetectMotion()
    {
        Quaternion currentRotation = GetRelativeRotation();

        float angle = Quaternion.Angle(previousRotation, currentRotation);
        angularSpeed = angle/Mathf.Max(Time.unscaledDeltaTime, .0001f);

        previousRotation = aimPoint.rotation;
    }
}
