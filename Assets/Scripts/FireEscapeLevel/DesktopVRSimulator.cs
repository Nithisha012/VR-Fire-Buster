using UnityEngine;
using Valve.VR;

public class DesktopVRSimulator : MonoBehaviour
{
    [Header("References")]
    public Transform cameraRig;
    public Transform headCamera;
    public Transform leftHand;
    public Transform rightHand;

    [Header("Settings")]
    public float moveSpeed = 3f;
    public float lookSpeed = 2f;
    public float handSpeed = 0.3f;

    private float rotX = 0f;
    private float rotY = 0f;

    private ControllerGrabScript rightGrabber;
    private ControllerGrabScript leftGrabber;
    private SteamVR_Behaviour_Pose rightPose;
    private SteamVR_Behaviour_Pose leftPose;
    private ControllerShootScript rightShooter;

    private GameObject rightObjectInHand;
    private GameObject leftObjectInHand;

    void Start()
    {
        rightGrabber = rightHand.GetComponent<ControllerGrabScript>();
        leftGrabber = leftHand.GetComponent<ControllerGrabScript>();
        rightPose = rightHand.GetComponent<SteamVR_Behaviour_Pose>();
        leftPose = leftHand.GetComponent<SteamVR_Behaviour_Pose>();
        rightShooter = rightHand.GetComponent<ControllerShootScript>();

        Debug.Log("Right Grabber found: " + (rightGrabber != null));
        Debug.Log("Left Grabber found: " + (leftGrabber != null));
        Debug.Log("Right Pose found: " + (rightPose != null));
        Debug.Log("Right Shooter found: " + (rightShooter != null));
    }

    void Update()
    {
        // ======= HEAD LOOK (Mouse) =======
        rotY += Input.GetAxis("Mouse X") * lookSpeed;
        rotX -= Input.GetAxis("Mouse Y") * lookSpeed;
        rotX = Mathf.Clamp(rotX, -80f, 80f);

        // Rotate whole rig left/right
        cameraRig.rotation = Quaternion.Euler(0, rotY, 0);
        // Rotate only camera up/down
        headCamera.localRotation = Quaternion.Euler(rotX, 0, 0);

        // ======= BODY MOVEMENT (WASD) =======
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(h, 0, v) * moveSpeed * Time.deltaTime;
        cameraRig.Translate(move, Space.Self);

        // ======= MOVE UP/DOWN (R / F) =======
        if (Input.GetKey(KeyCode.R))
            cameraRig.Translate(Vector3.up * moveSpeed * Time.deltaTime);
        if (Input.GetKey(KeyCode.F))
            cameraRig.Translate(Vector3.down * moveSpeed * Time.deltaTime);

        // ======= RIGHT HAND (Hold E + Mouse) =======
        if (Input.GetKey(KeyCode.E))
        {
            float mx = Input.GetAxis("Mouse X") * handSpeed * Time.deltaTime;
            float my = Input.GetAxis("Mouse Y") * handSpeed * Time.deltaTime;
            rightHand.position += new Vector3(mx, my, 0);
        }

        // ======= LEFT HAND (Hold Q + Mouse) =======
        if (Input.GetKey(KeyCode.Q))
        {
            float mx = Input.GetAxis("Mouse X") * handSpeed * Time.deltaTime;
            float my = Input.GetAxis("Mouse Y") * handSpeed * Time.deltaTime;
            leftHand.position += new Vector3(mx, my, 0);
        }

        // ======= RIGHT HAND GRAB (E + Left Click) =======
        if (Input.GetKey(KeyCode.E) && Input.GetMouseButtonDown(0))
        {
            if (rightGrabber != null)
            {
                if (rightGrabber.IsGrabbing())
                {
                    rightObjectInHand = null;
                    rightGrabber.ReleaseObject(rightPose);
                    Debug.Log("Right hand RELEASED");
                }
                else if (rightGrabber.IsCollidingObject())
                {
                    if (rightGrabber.IsExtinguisher())
                        rightObjectInHand = rightGrabber.GrabExtinguisher(rightHand.rotation);
                    else
                        rightObjectInHand = rightGrabber.GrabObject();
                    Debug.Log("Right hand GRABBED: " + rightObjectInHand.name);
                }
            }
        }

        // ======= LEFT HAND GRAB (Q + Left Click) =======
        if (Input.GetKey(KeyCode.Q) && Input.GetMouseButtonDown(0))
        {
            if (leftGrabber != null)
            {
                if (leftGrabber.IsGrabbing())
                {
                    leftObjectInHand = null;
                    leftGrabber.ReleaseObject(leftPose);
                    Debug.Log("Left hand RELEASED");
                }
                else if (leftGrabber.IsCollidingObject())
                {
                    if (leftGrabber.IsExtinguisher())
                        leftObjectInHand = leftGrabber.GrabExtinguisher(leftHand.rotation);
                    else
                        leftObjectInHand = leftGrabber.GrabObject();
                    Debug.Log("Left hand GRABBED: " + leftObjectInHand.name);
                }
            }
        }

        // ======= SPRAY EXTINGUISHER (Hold E + Right Click) =======
        if (Input.GetKey(KeyCode.E) && Input.GetMouseButtonDown(1))
        {
            if (rightShooter != null && rightObjectInHand != null)
            {
                rightShooter.ShootExtinguisher(rightObjectInHand);
                Debug.Log("Spraying!");
            }
        }

        // ======= STOP SPRAY (Release Right Click) =======
        if (Input.GetMouseButtonUp(1))
        {
            if (rightShooter != null && rightObjectInHand != null)
            {
                rightShooter.Stop(rightObjectInHand);
                Debug.Log("Stopped spraying!");
            }
        }
    }
}