using UnityEngine;
using Photon.Pun;

public class NetworkManager : MonoBehaviourPunCallbacks
{
    public static NetworkManager instance;
    //********************************************************************************************
    void Awake()
    {
        if(instance != null && instance != this)
        {
        gameObject.SetActive(false);
        }
        else{
            instance = this;
            DontDestroyOnLoad (gameObject);
        }
    }

    void Start ()
    {
        PhotonNetwork.ConnectUsingSettings();
    }


    //********************************************************************************************

    public void CreateRoom (string roomName)
    {
        PhotonNetwork.CreateRoom(roomName);
        Debug.Log("Room Created");
    }

    public void JoinRoom (string roomName)
    {
        PhotonNetwork.JoinRoom(roomName);
        Debug.Log("Room Joined");
    }
    
    public void ChangeScene(string sceneName)
    {
        PhotonNetwork.LoadLevel(sceneName);
        Debug.Log("Scene Changed");
    }

     //********************************************************************************************


     public override void OnConnectedToMaster ()
     {
        CreateRoom("testroom");
     }

     public override void OnCreatedRoom ()
     {
        Debug.Log("Created room for " + PhotonNetwork.CurrentRoom.Name);
     }
}
