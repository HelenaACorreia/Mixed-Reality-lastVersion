using System;
using System.IO;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Diagnostics;
using System.Threading;
using UnityEngine;
using Oculus.Platform;
using Oculus.Platform.Models;
using UnityEngine.UI;


public class AnchorPlacement : MonoBehaviour
{

    OVRCameraRig cameraRig;
    private Camera centerEyeCamera;

    public Renderer leftTargetRenderer;

    public GameObject rightController;
    public GameObject leftController;

    public GameObject rightPlanePrefab;
    public GameObject leftPlanePrefab;

    public Vector3 positionOffset = new Vector3(0.0f, 0.0f, 0.0f);
    public GameObject Model;
    public MeshFilter meshFilter;

    public Transform cameraTransform;
    private Transform centerEyeAnchor;

    public Transform rightNewPivot;
    public Transform leftNewPivot;

    private Quaternion initialRotationDifference_rightController;
    private Quaternion initialRotationDifference_leftController;

    public string imagePath = "breast";

    private Transform firstChildPlaneRight;
    private Transform firstChildPlaneLeft;

    public LineRenderer lineRenderer;
    float anglePlan;
    float anglePoint;

    public Material greenMaterial;
    public Material yellowMaterial;
    public Material redMaterial;

    private DataReciever DataRec;
    private Thread DataRecThread;

    private long Completed, Failed, LastCompleted;

    Thread thread;
    public int connectionPort = 25001;
    TcpListener server;
    TcpClient client;
    bool running;

    private Texture2D receivedTexture;

    void Start()
    {

        if (UnityMainThreadDispatcher.Instance() == null)
        {
            UnityEngine.Debug.LogError("UnityMainThreadDispatcher não foi inicializado. Certifique-se de que ele está adicionado à cena.");
            return;
        }

        ThreadStart ts = new ThreadStart(GetData);
        thread = new Thread(ts);
        thread.Start();

        //ConnectToServer();

        cameraRig = FindObjectOfType<OVRCameraRig>();
        centerEyeCamera = cameraRig.centerEyeAnchor.GetComponent<Camera>();

        Quaternion rightControllerRotation= rightController.transform.rotation;
        initialRotationDifference_rightController = rightControllerRotation;
        initialRotationDifference_rightController.x = rightControllerRotation.x + 90;
        initialRotationDifference_rightController.y = rightControllerRotation.y + 90;
        initialRotationDifference_rightController.z = rightControllerRotation.z + 180;
        initialRotationDifference_rightController = Quaternion.Inverse(initialRotationDifference_rightController) * rightControllerRotation;
        initialRotationDifference_rightController.z = rightControllerRotation.z + 90;


        Quaternion leftControllerRotation= leftController.transform.rotation;
        initialRotationDifference_leftController = leftControllerRotation;
        initialRotationDifference_leftController.x = leftControllerRotation.x + 90;
        initialRotationDifference_leftController.y = leftControllerRotation.y - 90;
        initialRotationDifference_leftController.z = leftControllerRotation.z - 100;
        initialRotationDifference_leftController = Quaternion.Inverse(initialRotationDifference_leftController) * leftControllerRotation;

        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.002f;
        lineRenderer.endWidth = 0.002f; 

        if (cameraRig != null)
        {
            centerEyeAnchor = cameraRig.centerEyeAnchor;
            //RunCommand();

        }
        else
        {
            UnityEngine.Debug.LogError("OVRCameraRig not found in the scene!");
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (centerEyeAnchor != null)
        {
            UnityEngine.Debug.Log("Is Tracking");

            VectorLeftController();

            VectorRightController();

            //Plane plane = GetClipPlane(centerEyeAnchor);
            //PositionVisualPlane(relativePosition, relativeRotation);

            //Vector3 normal = relativeRotation * Vector3.forward;
            //Plane plane1 = new Plane(normal, relativePosition);

            //CutObject(plane1);
            //meshFilter.mesh = cutMesh;

        }
    }

    void GetData()
    {
        // Create the server
        server = new TcpListener(IPAddress.Any, connectionPort);
        server.Start();
        UnityEngine.Debug.Log("Servidor iniciado na porta " + connectionPort);

        // Start listening
        running = true;
        while (running)
        {
            client = server.AcceptTcpClient();
            UnityEngine.Debug.Log("Cliente conectado");

            Thread clientThread = new Thread(() => HandleClient(client));
            clientThread.Start();

            //Connection();
        }
        server.Stop();
    }

    private void HandleClient(TcpClient client)
    {
        using (NetworkStream stream = client.GetStream())
        {
            // Receive the size of the image
            byte[] sizeBuffer = new byte[4];
            stream.Read(sizeBuffer, 0, sizeBuffer.Length);
            int imageSize = BitConverter.ToInt32(sizeBuffer, 0);
            UnityEngine.Debug.Log("imageSize " + imageSize);

            // Receive the image data
            byte[] imageData = new byte[imageSize];
            int totalBytesRead = 0;
            while (totalBytesRead < imageSize)
            {
                int bytesRead = stream.Read(imageData, totalBytesRead, imageSize - totalBytesRead);
                if (bytesRead == 0) break;
                totalBytesRead += bytesRead;
                UnityEngine.Debug.Log("bytes " + imageData);
            }

            // Enqueue the UI update on the main thread
            UnityMainThreadDispatcher.Instance().Enqueue(() => UpdateImage(imageData));
        }

        client.Close();
    }

    void Connection()
    {
        NetworkStream nwStream = client.GetStream();

        byte[] sizeBuffer = new byte[4];
        nwStream.Read(sizeBuffer, 0, sizeBuffer.Length);
        int imageSize = BitConverter.ToInt32(sizeBuffer, 0);

        UnityEngine.Debug.Log("imageSize " + imageSize);

        // Recebe os dados da imagem
        byte[] imageData = new byte[imageSize];
        int totalBytesRead = 0;
        while (totalBytesRead < imageSize)
        {
            int bytesRead = nwStream.Read(imageData, totalBytesRead, imageSize - totalBytesRead);
            if (bytesRead == 0) break;
            totalBytesRead += bytesRead;
            UnityEngine.Debug.Log("bytes " + imageData);
        }

        UnityMainThreadDispatcher.Instance().Enqueue(() => UpdateImage(imageData));

        // Converte os bytes da imagem para Texture2D
        //Texture2D texture = new Texture2D(2, 2);
        //texture.LoadImage(imageData);

        // Atualiza a UI na thread principal
        //UpdateImage(texture);
        //leftTargetRenderer.material.mainTexture = texture;



        // Read data from the network stream
        /*NetworkStream nwStream = client.GetStream();
        byte[] buffer = new byte[client.ReceiveBufferSize];
        int bytesRead = nwStream.Read(buffer, 0, client.ReceiveBufferSize);

        // Decode the bytes into a string
        string dataReceived = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        // Make sure we're not getting an empty string
        //dataReceived.Trim();
        if (dataReceived != null && dataReceived != "")
        {
            // Convert the received string of data to the format we are using
            UnityEngine.Debug.Log("DataReceived" + dataReceived);
        }*/
    }

    void UpdateImage(byte[] imageData)
    {
        // Converte os bytes da imagem para Texture2D
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(imageData);

        // Atualiza o componente RawImage
        leftTargetRenderer.material.mainTexture = texture;
        UnityEngine.Debug.Log("Imagem recebida e exibida.");
    }

    void VectorRightController()
    {
        Texture2D texture = Resources.Load<Texture2D>(imagePath);
        if (texture != null)
        {
            if (rightController != null && rightPlanePrefab != null)
            {

                Vector3 leftControllerPosition = leftController.transform.position;
                Vector3 rightControllerPosition = rightController.transform.position;
                Quaternion rightControllerRotation = rightController.transform.rotation;
                UnityEngine.Debug.Log("Tracking Right Controller: " + rightControllerRotation);

                rightPlanePrefab.transform.rotation = rightControllerRotation * initialRotationDifference_rightController;
                rightPlanePrefab.transform.position = rightControllerPosition;
                rightPlanePrefab.transform.rotation = rightPlanePrefab.transform.rotation;

                Transform firstChildPlaneRight = rightPlanePrefab.transform.GetChild(0);
                Transform secondChildPlaneRight = rightPlanePrefab.transform.GetChild(1);
                Transform firstChildPlaneLeft = leftTargetRenderer.transform.GetChild(0);

                Vector3 firstChildPositionRight = firstChildPlaneRight.transform.position;
                Vector3 secondChildPositionRight = secondChildPlaneRight.transform.position;
                Vector3 firstChildPositionLeft = firstChildPlaneLeft.transform.position;

                lineRenderer.SetPosition(0, firstChildPositionRight);
                lineRenderer.SetPosition(1, firstChildPositionLeft);    

                anglePlan = AngleIntersection(firstChildPositionLeft - firstChildPositionRight, leftTargetRenderer.transform.forward);
                anglePoint = AngleIntersection(firstChildPositionRight - secondChildPositionRight, firstChildPositionLeft - secondChildPositionRight);
                UnityEngine.Debug.Log("angle: " + anglePoint);

                if (anglePlan > 86 && anglePlan < 94){

                    //lineRenderer.startColor = Color.yellow;
                    //lineRenderer.endColor = Color.yellow;
                    lineRenderer.material = yellowMaterial;

                    if (anglePoint > 0 && anglePoint < 4)
                    {
                        //lineRenderer.startColor = Color.green;
                        //lineRenderer.endColor = Color.green;
                        lineRenderer.material = greenMaterial;
                    }
                }
                else{

                    //lineRenderer.startColor = Color.red;
                    //lineRenderer.endColor = Color.red;
                    lineRenderer.material = redMaterial;
                }
            }
        }
        else
        {
            UnityEngine.Debug.LogError("Failed to load texture from path: " + imagePath);
        }
    }

    void VectorLeftController()
    {
        Texture2D texture = Resources.Load<Texture2D>(imagePath);
        if (texture != null)
        {
            if (leftController != null && leftPlanePrefab != null)
            {

                Vector3 leftControllerPosition = leftController.transform.position;
                Quaternion leftControllerRotation = leftController.transform.rotation;
                UnityEngine.Debug.Log("Tracking Left Controller: " + leftControllerRotation);

                leftPlanePrefab.transform.rotation = leftControllerRotation * initialRotationDifference_leftController;
                leftPlanePrefab.transform.position = leftControllerPosition;

                Vector3 leftPlanePosition = leftPlanePrefab.transform.position;
                Quaternion leftPlaneRotation = leftPlanePrefab.transform.rotation;

                leftTargetRenderer.material.mainTexture = texture;
                leftNewPivot.transform.position = leftPlanePosition;
                leftNewPivot.transform.rotation = leftPlaneRotation;

            }
        }
        else
        {
            UnityEngine.Debug.LogError("Failed to load texture from path: " + imagePath);
        }
    }

    public float AngleIntersection(Vector3 LineVector, Vector3 planeNormal)
        {
            return Vector3.Angle(LineVector, planeNormal);
        }


    bool IsPointAlignedWithVector(Vector3 startPoint, Vector3 endPoint, Vector3 targetPoint)
    {
        // Calcula os vetores
        Vector3 vector = endPoint - startPoint;
        Vector3 toTarget = targetPoint - startPoint;

        float angle2 = AngleIntersection(vector, toTarget);
        UnityEngine.Debug.Log("angle: " + angle2);

        // Verifica se toTarget é um múltiplo escalar de vector
        if (Vector3.Cross(vector, toTarget) == Vector3.zero)
        {
            // Verifica se o ponto de interseção está entre startPoint e endPoint
            float dotProduct = Vector3.Dot(toTarget, vector.normalized);
            UnityEngine.Debug.Log("angle: " + dotProduct);
            return dotProduct >= 0 && dotProduct <= vector.magnitude;
        }

        return false;
    }


    public void PositionVisualPlane(Vector3 relativePosition, Quaternion relativeRotation)
    {
        leftPlanePrefab.transform.position = Model.transform.position;
        leftPlanePrefab.transform.rotation = relativeRotation;
    }

    void RunCommand()
    {
        // Create a new process
        Process process = new Process();

        // Set the process start information
        process.StartInfo.FileName = "cmd.exe";
        process.StartInfo.Arguments = $"/C scrcpy --crop 2064:2208:2064:100 -e --window-title 'AmbulancePOV' --no-audio --record=file.mp4";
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
        //process.WaitForExit();
        // Log the output and error (if any)

        UnityEngine.Debug.Log(output);

        if (!string.IsNullOrEmpty(error))
        {
            UnityEngine.Debug.LogError(error);
        }
    }

    private (Vector3, Quaternion) GetRelative6DoF(Transform headset)
    {

        Vector3 rightControllerPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);
        Quaternion rightControllerRotation = OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch);

        Vector3 newPosition = rightControllerPosition + positionOffset;
        Model.transform.position = newPosition;
        Model.transform.rotation = rightControllerRotation;

        Vector3 relativePosition = headset.position - rightControllerPosition;
        Quaternion relativeRotation = rightControllerRotation * headset.rotation;

        return (relativePosition, relativeRotation);
    }

    public Plane GetClipPlane(Transform headset)
    {

        Vector3 rightControllerPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);

        Vector3 cameraPosition = headset.position;
        Vector3 cameraDirection = (rightControllerPosition - cameraPosition);
        UnityEngine.Debug.Log("Camera Direction: " + cameraDirection);

        Vector3 planePoint = rightControllerPosition;
        Vector3 planeNormal = cameraDirection;

        return new Plane(planeNormal, planePoint);
    }

    private void CutObject(Plane cutPlane)
    {
        MeshFilter objectMeshFilter = Model.GetComponent<MeshFilter>();
        if (objectMeshFilter == null)
        {
            UnityEngine.Debug.Log("Object to cut must have a MeshFilter component.");
            return;
        }

        // Obter o mesh do objeto
        Mesh objectMesh = objectMeshFilter.mesh;

        // Array para armazenar os vértices do novo mesh
        Vector3[] vertices = objectMesh.vertices;

        // Loop através dos vértices para determinar quais pertencem à parte visível e à parte invisível
        for (int i = 0; i < vertices.Length; i++)
        {
            // Verificar se o vértice está na parte visível da câmera
            if (cutPlane.GetSide(Model.transform.TransformPoint(vertices[i])))
            {
                // Se o vértice está na parte visível, ajuste sua posição para estar no plano de corte
                vertices[i] = cutPlane.ClosestPointOnPlane(Model.transform.TransformPoint(vertices[i]));
            }
            else
            {
                // Se o vértice está na parte invisível, mova-o para uma posição atrás do plano de corte
                vertices[i] = cutPlane.ClosestPointOnPlane(Model.transform.TransformPoint(vertices[i])) - cutPlane.normal * 0.01f;
            }
        }

        // Aplicar os vértices modificados ao mesh do objeto
        objectMesh.vertices = vertices;
        objectMesh.RecalculateBounds();
        objectMesh.RecalculateNormals();
    }

}
