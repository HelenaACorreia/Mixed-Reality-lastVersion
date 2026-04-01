using UnityEngine;
using System.Collections;
using UnityEngine;
using System;
using System.Linq;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

public class TestModel : MonoBehaviour
{

    private InferenceSession session;
    private string[] inputNames;
    private string[] outputNames;

    public string modelPath = "Assets/Models/smallbreast.onnx"; // Update the path to your model file

    void Start()
    {
        // Initialize ONNX Runtime session
        session = new InferenceSession(modelPath);
        inputNames = session.InputMetadata.Keys.ToArray();
        outputNames = session.OutputMetadata.Keys.ToArray();
    }

    public float[] RunInference(float[] inputData)
    {

        // Create tensor from input data
        var inputTensor = new DenseTensor<float>(inputData, new[] { 1, inputData.Length });

        // Create a named dictionary for inputs
        var inputs = new[] { NamedOnnxValue.CreateFromTensor(inputNames[0], inputTensor) };

        // Run inference
        using (var results = session.Run(inputs))
        {
            UnityEngine.Debug.Log("Helena");
            // Get the output tensor
            var outputTensor = results.First().AsTensor<float>();
            return outputTensor.ToArray();
        }
    }

    private void OnDestroy()
    {
        // Dispose the session to free resources
        session.Dispose();
    }

}
