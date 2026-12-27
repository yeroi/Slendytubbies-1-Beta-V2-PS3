using UnityEngine;

// The six original gates also carry a keyboard hint and a scene NetworkView.
// Keep one scene view for the start signal. No player should hit a gate.
public class Begingame : MonoBehaviour {
    public static void Clear(){
        foreach(var gate in FindObjectsOfType<Begingame>())gate.gameObject.SetActive(false);
    }
    public static NetworkView PrepareLAN(){
        NetworkView signal=null;
        foreach(var gate in FindObjectsOfType<Begingame>()){
            var view=gate.GetComponent<NetworkView>();
            if(view&&(!signal||gate.transform.position.z>signal.transform.position.z))signal=view;
            foreach(var r in gate.GetComponents<Renderer>())r.enabled=false;
            foreach(var c in gate.GetComponents<Collider>())c.enabled=false;
            foreach(var script in gate.GetComponents<MonoBehaviour>())if(script&&script!=gate)script.enabled=false;
            if(view)view.stateSynchronization=NetworkStateSynchronization.Off;
        }
        foreach(var gate in FindObjectsOfType<Begingame>())
            if(!signal||gate.gameObject!=signal.gameObject)gate.gameObject.SetActive(false);
        return signal;
    }
    [RPC]
    void StartBetaRound(NetworkMessageInfo info){
        if(!Network.isClient||Network.connections.Length==0||info.sender!=Network.connections[0])return;
        RoomLobby.ReleaseGuest();
    }
}
