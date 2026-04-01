using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowRightController : MonoBehaviour
{
    public OVRInput.Controller controllerToFollow = OVRInput.Controller.RTouch; // Controlador direito
    public Vector3 positionOffset = new Vector3(0.1f, 0.1f, 0.1f); // Offset de posição

    void Update()
    {
        // Verificar se o controlador está conectado
        if (OVRInput.IsControllerConnected(controllerToFollow))
        {
            // Obter a posição do controlador
            Vector3 rightControllerPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);
            Quaternion rightControllerRotation = OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch);
            UnityEngine.Debug.Log("Right Control2: " + rightControllerPosition);

            // Calcular a nova posição com o offset
            Vector3 newPosition = rightControllerPosition + positionOffset;

            // Atualizar a posição do objeto
            transform.position = newPosition;
        }
    }
}
