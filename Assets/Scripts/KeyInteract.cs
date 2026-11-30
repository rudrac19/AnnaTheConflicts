using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class KeyInteract : MonoBehaviour
{
    [SerializeField] private InputActionReference pickUpKeyAction;
    [SerializeField] private InputActionReference dropKeyAction;
    public LayerMask keyLayer;
    public LayerMask containerLayer;
    public Text keyText;

    public GameObject keyLookedAt = null;
    public GameObject containerLookedAt = null;
    public GameObject keyPicked = null;
    //[SerializeField] private Quaternion keyRotation= new Quaternion.Euler(250, -185, 60);
    public float maxRayDistance;
    public float offsetDistance;
    public int keysUnlocked = 0;
    public bool keyInHand = false;

    [SerializeField] List<Vector3> chestKeyProperties = new List<Vector3>(){
        new Vector3(0.35f, -0.15f, 0.5f),
        new Vector3(250f, -185f, 60f),
        new Vector3(3f, 3f, 3f)
    };
    [SerializeField] List<Vector3> colorKeyProperties; // works for all the color  keys
    [SerializeField] List<Vector3> crowbarKeyProperties;
    [SerializeField] List<Vector3> goldKeyProperties;

    [SerializeField] 
    [DictionaryDisplay(keyLabel = "Closed", valueLabel="Opened")]
    private Dictionary<GameObject, GameObject> containers = new Dictionary<GameObject, GameObject>();

    private List<GameObject> unlockedContainers = new List<GameObject>();

    void Update()
    {
        FireRaycast();
        //pick up key.
        if (keyLookedAt is not null && !keyInHand && pickUpKeyAction.action.WasPressedThisFrame()){
            List<Vector3> properties = keyLookedAt.tag switch {
                "Barrel"=> crowbarKeyProperties,
                "Chest" => chestKeyProperties,
                "Black Lock" or "Red Lock" or "Blue Lock" or "Green Lock" => colorKeyProperties,
                "Gold Lock" => goldKeyProperties
                
            };
            PickUpKey(keyLookedAt.GetComponent<Transform>(), keyLookedAt.GetComponent<MeshCollider>(),
                    keyLookedAt.GetComponent<Rigidbody>(), properties);
            keyPicked = keyLookedAt;
            keyInHand = true;
        }
        //drop key
        if (keyPicked is not null && keyInHand && dropKeyAction.action.WasPressedThisFrame()){
            DropKey(keyPicked.GetComponent<Transform>(), keyPicked.GetComponent<MeshCollider>(),
                    keyPicked.GetComponent<Rigidbody>());
            keyPicked = null;
            keyInHand = false;
        }
        // unl container
        if (containerLookedAt is not null && keyPicked is not null && pickUpKeyAction.action.WasPressedThisFrame()){
            if (containerLookedAt.tag == keyPicked.tag){
                if (containerLookedAt.tag == "Gold Lock"){
                    OpenContainer(containerLookedAt, null, keyPicked);
                }else {
                    OpenContainer(containerLookedAt, getOpenedModel(containerLookedAt), null);
                }
            }
        }

        if (keysUnlocked >= 4){
            SceneSwitch.LoadScene("State", "gamewon");
        }
    }

    void FireRaycast(){
        Vector3 direction = transform.forward;
        Vector3 orgin = transform.position + direction.normalized * offsetDistance;

        RaycastHit hit;

        Debug.DrawRay(orgin, direction * maxRayDistance, Color.red);

        if (Physics.Raycast(orgin, direction, out hit, maxRayDistance, keyLayer)){
            keyLookedAt = hit.collider.gameObject;
            containerLookedAt = null;
            keyText.text = keyLookedAt.GetComponent<MeshCollider>().name + " (E)";
        } else if (Physics.Raycast(orgin, direction, out hit, maxRayDistance, containerLayer)){
            containerLookedAt = hit.collider.gameObject;
            keyLookedAt = null;
            keyText.text = containerLookedAt.GetComponent<MeshCollider>().name;
        } else {
            keyLookedAt = null;
            containerLookedAt = null;
            keyText.text = "";
        }
    }

    private void PickUpKey(Transform keyPos, MeshCollider keyColl, Rigidbody keyRb, List<Vector3> properties){
        Debug.Log("Picked up key: " + keyColl.name);
        keyColl.enabled = false;
        keyPos.SetParent(transform);
        keyRb.useGravity = false;
        keyPos.localPosition = properties[0];
        keyPos.localEulerAngles = properties[1];
        keyPos.localScale = properties[2];
        keyRb.constraints  = RigidbodyConstraints.FreezeAll;
    }

    private void DropKey(Transform keyPos, MeshCollider keyColl, Rigidbody keyRb){
        keyRb.constraints  = RigidbodyConstraints.None;
        keyRb.useGravity = true;
        keyPos.SetParent(null);
        keyColl.enabled = true;
        Debug.Log("Dropped key: " + keyColl.name);
    }

    private void OpenContainer(GameObject closed, GameObject opened, GameObject key){
        closed.SetActive(false);
        if (opened is null){
            DropKey(key.GetComponent<Transform>(), key.GetComponent<MeshCollider>(),
                    key.GetComponent<Rigidbody>());
            Destroy(key);
            keysUnlocked++;
            keyInHand = false;
        } else {
            opened.SetActive(true);
        }
        switch (closed.tag){
            case "Blue Lock":
                Teleportation.blueEnabled = true;
                Teleportation.Teleport(closed.tag);
                break;
            
            case "Red Lock":
                Teleportation.redEnabled = true;
                Teleportation.Teleport(closed.tag);
                break;

            case "Black Lock":
                Teleportation.blackEnabled = true;
                Teleportation.Teleport(closed.tag);
                break;
            
            case "Green Lock":
                Teleportation.greenEnabled = true;
                Teleportation.Teleport(closed.tag);
                break;
        }
    }

    private GameObject getOpenedModel(GameObject closed){
        if (containers.TryGetValue(closed, out GameObject opened)){
            return opened;
        }
        Debug.Log("Can't Find Opened Model");
        return closed;
    }

}
