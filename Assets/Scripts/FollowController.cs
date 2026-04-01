using UnityEngine;

public class FollowControllerMixedReality : MonoBehaviour
{
    public OVRInput.Controller controllerToFollow = OVRInput.Controller.RTouch; // Set the controller to follow (RTouch for right, LTouch for left)
    public Vector3 positionOffset = Vector3.zero; // Optional position offset
    public Vector3 rotationOffset = Vector3.zero; // Optional rotation offset

    private Transform centerEyeAnchor;

    void Start()
    {
        // Find the CenterEyeAnchor in the OVRCameraRig
        OVRCameraRig cameraRig = FindObjectOfType<OVRCameraRig>();
        if (cameraRig != null)
        {
            centerEyeAnchor = cameraRig.centerEyeAnchor;
        }
        else
        {
            Debug.LogError("OVRCameraRig not found in the scene.");
        }
    }

    void Update()
    {
        if (centerEyeAnchor == null) return;

        // Check if the controller is connected
        if (OVRInput.IsControllerConnected(controllerToFollow))
        {
            // Get the position and rotation of the controller
            Vector3 controllerPosition = OVRInput.GetLocalControllerPosition(controllerToFollow);
            Quaternion controllerRotation = OVRInput.GetLocalControllerRotation(controllerToFollow);

            // Apply the position and rotation offsets
            Vector3 newPosition = controllerPosition + positionOffset;
            Quaternion newRotation = controllerRotation * Quaternion.Euler(rotationOffset);

            // Update the camera's position and rotation to follow the controller
            centerEyeAnchor.position = newPosition;
            centerEyeAnchor.rotation = newRotation;
        }
    }
}