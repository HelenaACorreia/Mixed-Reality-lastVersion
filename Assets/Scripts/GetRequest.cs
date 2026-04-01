using UnityEngine;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

public class GetRequest : MonoBehaviour
{
    private static readonly HttpClient client = new HttpClient();

    // URL of the PC server to which the GET request will be made
    private string url = "https://9850-37-189-223-22.ngrok-free.app/test/";

    // Start is called before the first frame update
    void Start()
    {
        // Perform the GET request
        GetRequestFromServer();
    }

    async void GetRequestFromServer()
    {
        try
        {
            // Send a GET request to the specified URL
            HttpResponseMessage response = await client.GetAsync(url);

            // Ensure the request was successful
            response.EnsureSuccessStatusCode();

            // Read the response content as a string
            string responseBody = await response.Content.ReadAsStringAsync();

            // Log the response body to the console
            Debug.Log("Response" + responseBody);
        }
        catch (HttpRequestException e)
        {
            // Log any exceptions that occur
            Debug.LogError($"Request error: {e.Message}");
        }
    }

    async void PostDataToServer()
    {
        // Example data to send
        var data = new
        {
            message = "Hello from Oculus Quest 3!",
            timestamp = System.DateTime.UtcNow
        };

        // Serialize the data to JSON
        string jsonData = JsonConvert.SerializeObject(data);

        try
        {
            // Create the content to send
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // Send a POST request to the specified URL
            HttpResponseMessage response = await client.PostAsync(url, content);

            // Ensure the request was successful
            response.EnsureSuccessStatusCode();

            // Read the response content as a string
            string responseBody = await response.Content.ReadAsStringAsync();

            // Log the response body to the console
            Debug.Log("Response: " + responseBody);
        }
        catch (HttpRequestException e)
        {
            // Log any exceptions that occur
            Debug.LogError($"Request error: {e.Message}");
        }
    }
}
