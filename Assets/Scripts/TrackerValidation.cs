using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using System.Text;
using System.IO;
using System;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{

    private string filePath;
    private TcpClient client;
    private NetworkStream stream;
    private Thread clientThread;
    private bool isConnected = false;
    int a = 0;

    // Start is called before the first frame update
    void Start()
    {
        filePath = Path.Combine(Application.persistentDataPath, "ControllerData.txt");
        Debug.Log("File: " + filePath);
        CleanFile();

        /*Thread clientThread = new Thread(new ThreadStart(ConnectToServer));
        clientThread.IsBackground = true; // Permite que o thread feche junto com a aplicação
        clientThread.Start();*/

        //RequestMatrix();
    }

    // Update is called once per frame
    void Update()
    {

        if (OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.RTouch))
        {
            a = a + 1;
            filePath = Path.Combine(Application.persistentDataPath, "test" + a + ".txt");

            for (int i = 0; i < 10; i++)
            {
                Vector3 handLeftPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.LTouch);
                Quaternion handLeftRotation = OVRInput.GetLocalControllerRotation(OVRInput.Controller.LTouch);

                SaveData(handLeftPosition, handLeftRotation, filePath);
            }

            /*Debug.Log("A button pressed");
            Vector3 handRightPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);
            Quaternion handRightRotation = OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch);
            Debug.Log("Postition: " + handRightPosition);
            Debug.Log("Rotation: " + handRightRotation);

            SaveData(handRightPosition, handRightRotation);*/

            //RequestMatrix();

            //SendCommand("GET_MATRIX");
        }
    }

    void SaveData(Vector3 position, Quaternion rotation, string filePath)
    {
        float rx = rotation.x;
        float ry = rotation.y;
        float rz = rotation.z;
        float rw = rotation.w;

        float px = position.x;
        float py = position.y;
        float pz = position.z;

        using (StreamWriter writer = new StreamWriter(filePath, true))
        {
            //writer.WriteLine(rotation.ToString() + " " + position.ToString());
            writer.WriteLine("(" + rx + ", " + ry + ", " + rz + ", " + rw + ", " + px + ", " + py + ", " + pz + ")");
        }

        Debug.Log("Data saved to " + filePath);
    }

    void CleanFile()
    {
        // Abra o arquivo em modo de escrita para limpar o conteúdo
        using (StreamWriter writer = new StreamWriter(filePath, false))
        {
            // Apenas abra e feche para limpar o conteúdo
        }
        Debug.Log("File cleaned at " + filePath);
    }

    void SendCommand(string command)
    {
        try
        {
            if (stream != null && stream.CanWrite)
            {
                byte[] commandBytes = Encoding.UTF8.GetBytes(command);
                stream.Write(commandBytes, 0, commandBytes.Length);
                Debug.Log("Comando enviado: " + command);
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Erro ao enviar comando: " + e.Message);
        }
    }

    void OnApplicationQuit()
    {
        if (client != null)
        {
            if (stream != null)
            {
                stream.Close();
            }
            client.Close();
        }
        Debug.Log("Conexão encerrada.");
    }


    [Serializable]
    public class MatrixWrapper
    {
        public float[][] matrix;
    }

    void ConnectToServer()
    {
        string server = "192.168.0.113"; // Substitua pelo IP do servidor
        int port = 65432;

        try
        {
            client = new TcpClient(server, port);
            stream = client.GetStream();
            Debug.Log("Conectado ao servidor");
        }
        catch (Exception e)
        {
            Debug.LogError("Erro ao conectar ao servidor: " + e.Message);
        }
    }

}
