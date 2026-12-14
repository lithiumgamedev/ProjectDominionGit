using UnityEditor;
using UnityEngine;

public class PlaneController : MonoBehaviour
{
    public Plane plane;
    public Camera cam;
    public Transform camPosFront;
    public Transform camPosBack;
    public bool cameraForward;
    public bool allowShooting = true;
    public float maxMouseOffset;
    public float deadZone;
    //public float steeringSens;
    public float controllSmoothness;
    public GameObject cursor;
    public GameObject gunRPos1;
    public GameObject gunRPos2;
    public GameObject gunLPos1;
    public GameObject gunLPos2;
    public GameObject gunLPos;
    public GameObject gunRPos;
    public bool is4;
    public bool isRocket;

    private Vector3 currentInput;
    private Vector3 inputVelocity;
    void Start()
    {
        
        cameraForward = true;
    }

    void Update()
    {
        if(plane.canFly == false) return;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
        cursor.transform.position = Input.mousePosition;

        Vector2 mouseOffset = new Vector2(Input.mousePosition.x - Screen.width * 0.5f, Input.mousePosition.y - Screen.height * 0.5f);
        Vector2 normoffset = new Vector2(-mouseOffset.x / maxMouseOffset, mouseOffset.y / maxMouseOffset);

        float magnitude = normoffset.magnitude;
        if (magnitude < deadZone)
        {
            normoffset = Vector2.zero;
        }
        else
        {
            normoffset = normoffset.normalized * Mathf.InverseLerp(deadZone, 1f, magnitude);
        }

        float horizontal = normoffset.x;
        float vertical = normoffset.y;
        
        float yaw = 0f;

        if (Input.GetKey(KeyCode.A)) yaw = -1f;
        if (Input.GetKey(KeyCode.D)) yaw = 1f;

        Vector3 targetInput = new Vector3(-vertical, yaw, horizontal);

        currentInput = Vector3.SmoothDamp(currentInput, targetInput, ref inputVelocity, controllSmoothness);

        plane.SetControlInput(currentInput);

        float throttle = 0f;

        if (Input.GetKey(KeyCode.S)) throttle = -1f;
        if (Input.GetKey(KeyCode.W)) throttle = 1f;

        plane.SetThrottleInput(throttle);

        //if (Input.GetKeyDown(KeyCode.F)) plane.ToggleFlaps();

        if(Input.GetKey(KeyCode.Mouse0) && allowShooting)
        {
            plane.SetCannonInput(true);
        }
        else
        {
            plane.SetCannonInput(false);
        }

        if(Input.GetKeyDown(KeyCode.Q))
        {
            if(cameraForward == true)
            {
                cam.transform.position = camPosBack.position;
                cam.transform.rotation = camPosBack.rotation;
                if(is4)
                {
                    gunLPos.transform.position = gunLPos2.transform.position;
                    gunRPos.transform.position = gunRPos2.transform.position;
                    gunLPos.transform.rotation = gunLPos2.transform.rotation;
                    gunRPos.transform.rotation = gunRPos2.transform.rotation;
                }
                cameraForward = false;
            }
            else if(cameraForward == false)
            {
                cam.transform.position = camPosFront.position;
                cam.transform.rotation = camPosFront.rotation;
                if(is4)
                {
                    gunLPos.transform.position = gunLPos1.transform.position;
                    gunRPos.transform.position = gunRPos1.transform.position;
                    gunLPos.transform.rotation = gunLPos1.transform.rotation;
                    gunRPos.transform.rotation = gunRPos1.transform.rotation;
                }
                cameraForward = true;
            }
        }

        if (Input.GetKeyDown(KeyCode.K) && isRocket == false)
        {
            plane.ApplyDamage(999);
        }
    }
}

