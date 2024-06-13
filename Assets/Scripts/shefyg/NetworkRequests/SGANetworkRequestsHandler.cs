using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// version 0.0.1 22092020
/// </summary>

public class SGANetworkRequestsHandler : MonoBehaviour
{
    public static SGANetworkRequestsHandler instance = null;

    // Start is called before the first frame update
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }


    /// <summary>
    /// For now assuming request is Post
    /// </summary>
    /// <param name="urlStr"></param>
    /// <param name="data"></param>
    /// <param name="contentType"></param>

    public static void PreSendPostRequest(string urlStr, Dictionary<string, string> data,
        string contentType = "application/json", ISGANetReqHandlerClient client = null, Dictionary<string, object> clientData = null )
    {
        // Create string from data
        string dataStr = "{";
        bool isFirstPair = true;
        foreach(string k in data.Keys)
        {
            string v = data[k];
            if (isFirstPair)
            {
                isFirstPair = false;
            }
            else
            {
                dataStr += ", ";
            }
            dataStr += "\"" + k + "\":\"" + v + "\"";
        }

        dataStr += "}";

        // Creating the Request
        UnityWebRequest request = new UnityWebRequest(urlStr, "POST");



        // Encoding body
        byte[] bodyRaw =  Encoding.UTF8.GetBytes(dataStr);

        // Setting Request
        request.uploadHandler = (UploadHandler)new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        instance.StartCoroutine(instance.SendRequestPost(request, client, clientData));

    }

    public static void PreSendGetRequest(string urlStr, ISGANetReqHandlerClient client = null, Dictionary<string, object> clientData = null)
    {
       

        // Creating the Request
        UnityWebRequest request = new UnityWebRequest(urlStr, "GET");

        Debug.Log("SGANetworkRequestsHandler.instance 6 " + SGANetworkRequestsHandler.instance);
        instance.StartCoroutine(instance.SendRequestGet(request, client, clientData));

    }



    public IEnumerator SendRequestPost(UnityWebRequest request, ISGANetReqHandlerClient client, Dictionary<string, object> clientData = null)
    {
        yield return request.SendWebRequest();

        if (request.isNetworkError || request.isHttpError)

        {

            Debug.Log("[SGNNetReqHandler].SendRequest - Error: response code - " + request.responseCode);

        }

        else

        {

            Debug.Log("[SGNNetReqHandler].SendRequest - text of response: " + request.downloadHandler.text);

        }

        client.handleReqResponse(""+request.responseCode, request.downloadHandler.text, clientData);
    }

    public IEnumerator SendRequestGet(UnityWebRequest request, ISGANetReqHandlerClient client, Dictionary<string, object> clientData = null)
    {
        yield return request.SendWebRequest();

        if (request.isNetworkError || request.isHttpError)

        {

            Debug.Log("[SGNNetReqHandler].SendRequest - Error: response code - " + request.responseCode);

        }

        else

        {

            Debug.Log("[SGNNetReqHandler].SendRequest - text of Result: " + request.result);

        }

        client.handleReqResponse("" + request.responseCode, "true", clientData);
    }

}

public interface ISGANetReqHandlerClient
{
    void handleReqResponse(string respCode="", string respText="", Dictionary<string, object> clientData=null);
}