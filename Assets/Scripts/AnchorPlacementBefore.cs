using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Diagnostics;
using UnityEngine;
using Oculus.Platform;
using Oculus.Platform.Models;
using UnityEngine.UI;


public class AnchorPlacementBefore : MonoBehaviour
{

    [SerializeField] GameObject anchorPrefab;
    public RawImage rawImage;
    private Texture2D cameraTexture;
    private Transform centerEyeAnchor;

    private List<OVRSpatialAnchor> _savedAnchors = new();
    public List<OVRSpatialAnchor> anchors = new();
    private HashSet<Guid> _anchorUuids = new();
    private Action<bool, OVRSpatialAnchor.UnboundAnchor> _onLocalized;

    OVRCameraRig cameraRig;

    private Camera centerEyeCamera;
    private RenderTexture renderTexture;

    //public GameObject leftHandPrefab;
    //public GameObject rightHandPrefab;
    //private GameObject leftHand;
    //private GameObject rightHand;

    public OVRHand leftOVRHand;
    public OVRHand rightOVRHand;


    // Start is called before the first frame update
    void Start()
    {
        int width = 1280;
        int height = 720;

        cameraRig = FindObjectOfType<OVRCameraRig>();

        centerEyeCamera = cameraRig.centerEyeAnchor.GetComponent<Camera>();

        // Initialize RenderTexture
        renderTexture = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
        centerEyeCamera.targetTexture = renderTexture;

        // Initialize Texture2D
        cameraTexture = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false); //TextureFormat.RGB24 RGBA32

        //leftHand = Instantiate(leftHandPrefab);
        //rightHand = Instantiate(rightHandPrefab);

        //leftOVRHand = GameObject.Find("LeftHandAnchor").GetComponent<OVRHand>();
        //rightOVRHand = GameObject.Find("RightHandAnchor").GetComponent<OVRHand>();


        if (cameraRig != null)
        {
            centerEyeAnchor = cameraRig.centerEyeAnchor;

        }
        else
        {
            //Debug.LogError("OVRCameraRig not found in the scene!");
        }

        RunCommand();

    }

    void RunCommand()
    {
        // Create a new process
        Process process = new Process();

        // Set the process start information
        process.StartInfo.FileName = "cmd.exe";
        process.StartInfo.Arguments = $"/C scrcpy --crop 2064:2208:2064:100 -d --window-title 'AmbulancePOV'";
        process.StartInfo.WorkingDirectory = @"C:\Users\lenaa\Downloads\scrcpy-win64-v2.4\scrcpy-win64-v2.4";
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;
        process.StartInfo.CreateNoWindow = true;

        // Start the process
        process.Start();

        // Read the output from the command
        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();

        // Wait for the process to exit
        process.WaitForExit();
        // Log the output and error (if any)

        UnityEngine.Debug.Log(output);

        if (!string.IsNullOrEmpty(error))
        {
            UnityEngine.Debug.LogError(error);
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (leftOVRHand.IsTracked && centerEyeAnchor != null)
        {
            //Debug.Log("Is Tracking");

            (Vector3 relativePosition, Quaternion relativeRotation) = GetRelative6DoF(centerEyeAnchor, leftOVRHand);
            //Debug.Log("Headset position relative to anchor: " + relativePosition);
            //Debug.Log("Headset rotation relative to anchor: " + relativeRotation.eulerAngles);
        }
    }

    void UpdateHand(OVRHand ovrHand, GameObject handObject)
    {
        handObject.transform.position = ovrHand.transform.position;
        handObject.transform.rotation = ovrHand.transform.rotation;
    }

    public void CaptureFrame()
    {
        byte[] imageBytes = cameraTexture.EncodeToPNG();
        System.IO.File.WriteAllBytes("C:/Users/lenaa/cameraFrame.png", imageBytes);
        //Debug.Log("Captured frame saved to: " + "C:/Users/lenaa" + "/cameraFrame.png");
    }

    private async void SetupAnchorAsync(OVRSpatialAnchor anchor, bool saveAnchor)
    {
        
        while (!anchor.Created && !anchor.Localized)
        {
            await Task.Yield();
        }

        if (saveAnchor && (await anchor.SaveAnchorAsync()).Success)
        {

            _anchorUuids.Add(anchor.Uuid);
            _savedAnchors.Add(anchor);

            /*foreach (OVRSpatialAnchor anchorw in _savedAnchors)
            {

                (Vector3 relativePosition, Quaternion relativeRotation) = GetRelative6DoF(centerEyeAnchor, anchorw);
                Debug.Log("Headset position relative to anchor: " + relativePosition);
                Debug.Log("Headset rotation relative to anchor: " + relativeRotation.eulerAngles);
            }*/
        }
    }

    public OVRSpatialAnchor GetAnchorByUUID(string uuid)
    {
        return anchors.Find(anchor => anchor.Uuid.ToString() == uuid);
    }

    private (Vector3, Quaternion) GetRelative6DoF(Transform headset, OVRHand leftHand)
    {
        Vector3 relativePosition = headset.position - leftHand.transform.position;
        Quaternion relativeRotation = Quaternion.Inverse(leftHand.transform.rotation) * headset.rotation;
        return (relativePosition, relativeRotation);
    }

}
