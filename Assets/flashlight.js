var flashlight : GameObject;
var switchsound : AudioClip;

private var myLight : Light;
function Start() {
    myLight = GetComponent.<Light>();
    if (!myLight && flashlight) myLight = flashlight.GetComponent.<Light>();
    if (!myLight || myLight.type == LightType.Point) enabled = false;
}
function Update()
{
    if (ConsolePad.Blocked) return;
    // The local view remains the owner even when playing without a Unity server.
    var view = transform.parent.GetComponent.<Camera>();
    if (!view || !view.enabled || !myLight) return;

    if (Input.GetKeyDown("f") || ConsolePad.Flash || Input.GetMouseButtonDown(1)) {
        myLight.enabled = !myLight.enabled;
        if (switchsound && GetComponent.<AudioSource>()) GetComponent.<AudioSource>().PlayOneShot(switchsound);
    }
}
