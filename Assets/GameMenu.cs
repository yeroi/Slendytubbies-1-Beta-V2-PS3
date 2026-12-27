using UnityEngine;

public class GameMenu : MonoBehaviour
{
    public GameObject PlayerPrefab;
	public GameObject TinkyPrefab;
    public Transform Tinkyspawn;
    public static GameObject Enemy;
    void EnterForest(bool photon){
        if(!TinkyPrefab || Enemy)return;
        var point=Tinkyspawn ? Tinkyspawn:TinkyPrefab.transform;
        Enemy=(GameObject)Instantiate(TinkyPrefab,point.position,point.rotation);
        Enemy.SetActive(true);
        var net=Enemy.GetComponent<NetworkView>();
        if(net)net.stateSynchronization=NetworkStateSynchronization.Off;
        if(!photon && Network.isClient){
            foreach(var script in Enemy.GetComponents<MonoBehaviour>())if(script&&script.GetType().Name=="EnemyScript")script.enabled=false;
            var body=Enemy.GetComponent<Rigidbody>();if(body)body.isKinematic=true;
        }
        Debug.Log("Co-op enemy at "+Enemy.transform.position+" host="+Network.isServer);
    }
    void OnDestroy(){Enemy=null;}

	
	public void Awake()
	{
		Application.runInBackground = true;
        if (PhotonMenu.InGame){Begingame.Clear();EnterForest(true);gameObject.AddComponent<PhotonRound>();}
        else gameObject.AddComponent<RoomLobby>();
	}

    public void CreatePlayer()
    {
        Vector3 location=Player.SpawnPoint(transform);
        var g = PhotonMenu.InGame ? (GameObject)Instantiate(PlayerPrefab, location, transform.rotation) : (GameObject)Network.Instantiate(PlayerPrefab, location, transform.rotation, 1);
        Player.ActivateCamera(g, GetComponent<Camera>());
        if(!PhotonMenu.InGame)EnterForest(false);
  }
	
    void OnPlayerDisconnected(NetworkPlayer pl)
    {
        Network.RemoveRPCs(pl);
        Network.DestroyPlayerObjects(pl);
    }
}
