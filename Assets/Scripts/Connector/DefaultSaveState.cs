using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#if !UNITY_WEBGL || UNITY_EDITOR
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.Runtime;
using System.IO;
using Amazon.CognitoIdentity;
using Amazon;
#endif

public class DefaultSaveState : MonoBehaviour, ISaveState {
#if !UNITY_WEBGL || UNITY_EDITOR
	private IAmazonS3 _s3Client;
	private AWSCredentials _credentials;

	private AWSCredentials Credentials
	{
		get
		{
			if (_credentials == null) {
				_credentials = new CognitoAWSCredentials (GameAssets.Instance.s3_IdentityPoolId, RegionEndpoint.GetBySystemName (GameAssets.Instance.s3_bucketRegion));
			}
			return _credentials;
		}
	}

	private IAmazonS3 Client
	{
		get
		{
			if (_s3Client == null)
			{
				_s3Client = new AmazonS3Client(Credentials, RegionEndpoint.GetBySystemName(GameAssets.Instance.s3_bucketRegion));
			}
			return _s3Client;
		}
	}

#if UNITY_ANDROID
        public void UsedOnlyForAOTCodeGeneration()
        {
            //Bug reported on github https://github.com/aws/aws-sdk-net/issues/477
            //IL2CPP restrictions: https://docs.unity3d.com/Manual/ScriptingRestrictions.html
            //Inspired workaround: https://docs.unity3d.com/ScriptReference/AndroidJavaObject.Get.html

            AndroidJavaObject jo = new AndroidJavaObject("android.os.Message");
            int valueString = jo.Get<int>("what");
        }
#endif

    private async void DownloadObjectFromBucketAsync(
            IAmazonS3 client,
            string bucketName,
            string objectName,
            Action<string> callBack) {
        // Create a GetObject request
        var request = new GetObjectRequest {
            BucketName = bucketName,
            Key = objectName,
        };

        // Issue request and remember to dispose of the response
        using GetObjectResponse responseObj = await client.GetObjectAsync(request);

        string data = "{}";
        Debug.Log("GetS3Object 1");
        try {
            Debug.Log("GetS3Object 2");
            if (responseObj.ResponseStream != null) {
                Debug.Log("GetS3Object 3");
                using (StreamReader reader = new StreamReader(responseObj.ResponseStream)) {
                    Debug.Log("GetS3Object 4");
                    data = reader.ReadToEnd();
                }
                Debug.Log("GetS3Object 5");
                try {
                    if (callBack != null) {
                        callBack(data);
                    }
                } catch (Exception e) {
                    Debug.Log("GetS3Object 6 - " + e.Message + " - " + e.StackTrace);
                }

                Debug.Log("GetS3Object 7 - " + data);
            }
        } catch (AmazonS3Exception ex) {
            Debug.Log("responseObj.Response is null");
            //					LogConntroller.Instance.Log("responseObj.Response is null," + responseObj.Exception.StackTrace);
            if (callBack != null) {
                callBack(data);
            }
        }
    }



    private async void GetS3Object(Action<string> callBack, string fileName) {
        Debug.Log(string.Format("Load File {0} from bucket {1}", fileName, GameAssets.Instance.s3_bucketName));
        Debug.Log("GetS3Object 0");
        DownloadObjectFromBucketAsync(Client, GameAssets.Instance.s3_bucketName, fileName, callBack);


    }

    private async void UploadFileAsync(
            IAmazonS3 client,
            string bucketName,
            string objectName,
            MemoryStream stream,
            Action<bool> callBack) {
        var request = new PutObjectRequest {
            BucketName = bucketName,
            Key = objectName,
            InputStream = stream
        };

        var response = await client.PutObjectAsync(request);
        if (response.HttpStatusCode == System.Net.HttpStatusCode.OK) {
            //LogConntroller.Instance.Log(string.Format("Save File {0} posted to bucket {1}", response..Request.Key, responseObj.Request.Bucket));
            callBack(true);
        } else {
            callBack(false);
            //LogConntroller.Instance.Log(string.Format("Fail to Saveing File {0} the result object", responseObj.Request.Key));
            //LogConntroller.Instance.Log(string.Format(" Message: {0}", response.Exception.Message));
            //					LogConntroller.Instance.Log(string.Format(" receieved error {0}", responseObj.Response.HttpStatusCode.ToString()));
            return;
        }
    }

    public void PostS3Object(Action<bool> callBack, string fileName, string json) {
        byte[] toBytes = System.Text.Encoding.UTF8.GetBytes(json);
        var stream = new MemoryStream(toBytes);
        UploadFileAsync(Client, GameAssets.Instance.s3_bucketName, fileName, stream, callBack);


    }


#endif
    /*
        void Start () { 

        }

        void Update () { }
    */



    public void init() {
		#if !UNITY_WEBGL || UNITY_EDITOR
		
		AWSCredentials AWS = Credentials;
		IAmazonS3 c = Client;
		#endif
	}

	public void getUserData (Action<string> callBack, string callBackGameObject, string callBackFunction, string fileName) {
		#if !UNITY_WEBGL || UNITY_EDITOR
		GetS3Object (callBack, fileName);
		#endif
	}

	public void setUserData (Action<bool> callBack, string callBackGameObject, string callBackFunction, string fileName, string json) {
		#if !UNITY_WEBGL || UNITY_EDITOR
		PostS3Object (callBack, fileName, json);
		#endif
	}		

}
