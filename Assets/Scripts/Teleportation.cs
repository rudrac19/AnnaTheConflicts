using UnityEngine;

public class Teleportation : MonoBehaviour
{
    [SerializeField]
    public static int floor = 1;
    public static CharacterController controller;
    public static Transform playerPos;

    [SerializeField]
    [Header("Blue")]
    public static bool blueEnabled = false;
    public static Vector3 blueFloor1 = new Vector3(91.6139984f,6.14499998f,44.8359985f);
    public static Vector3 blueFloor2 = new Vector3(86.2850037f,13.1940002f,53.7129974f);

    [SerializeField]
    [Header("Red")]
    public static bool redEnabled = false;
    public static Vector3 redFloor1 = new Vector3(90.8410034f,6.1880002f,14.4409981f);
    public static Vector3 redFloor2 = new Vector3(86.2850037f,13.1940002f,2.44300079f);

    [SerializeField]
    [Header("Green")]
    public static bool greenEnabled = false;
    public static Vector3 greenFloor1 = new Vector3(109.995003f,6.14499998f,47.9259987f);
    public static Vector3 greenFloor2 = new Vector3(117.555f,13.1940002f,53.2929993f);

    [SerializeField]
    [Header("Black")]
    public static bool blackEnabled = false;
    public static Vector3 blackFloor1 = new Vector3(113.093002f,5.5f,22.4869995f);
    public static Vector3 blackFloor2 = new Vector3(117.555f,13.1940002f,2.03300095f);


    private void Awake(){
        controller = GetComponent<CharacterController>();
        playerPos = transform;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit){
        if (LayerMask.LayerToName(hit.gameObject.layer) == "Container"){
            Teleport(hit.gameObject.tag);
        }
        
    }

    public static void Teleport(string lockTag){
        controller.enabled = false; 

        switch (lockTag, floor){
            case ("Blue Lock", 1):
                if (blueEnabled){
                    playerPos.position = blueFloor2;
                }
                floor++;
                break;
            
            case ("Blue Lock", 2):
                if (blueEnabled){
                    playerPos.position = blueFloor1;
                }
                floor--;
                break;

            case ("Red Lock", 1):
                if (redEnabled){
                    playerPos.position = redFloor2;
                }
                floor++;
                break;
            
            case ("Red Lock", 2):
                if (redEnabled){
                    playerPos.position = redFloor1;
                }
                floor--;
                break;
            
            case ("Green Lock", 1):
                if (greenEnabled){
                    playerPos.position = greenFloor2;
                }
                floor++;
                break;

            case ("Green Lock", 2):
                if (greenEnabled){
                    playerPos.position = greenFloor1;
                }
                floor--;
                break;

            case ("Black Lock", 1):
                if (blackEnabled){
                    playerPos.position = blackFloor2;
                }
                floor++;
                break;

            case ("Black Lock", 2):
                if (blackEnabled){
                    playerPos.position = blackFloor1;
                }
                floor--;
                break;
        }

        controller.enabled = true;
    }

}
