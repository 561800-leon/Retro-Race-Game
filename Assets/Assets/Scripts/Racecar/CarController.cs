using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class CarController : MonoBehaviour
{
    //Public Variables
    [Header("Wheel Colliders")]
    public List<WheelCollider> Front_Wheels; //The front wheels (Wheel Colliders)
    public List<WheelCollider> Back_Wheels; //The rear wheels (Wheel Colliders)

    [Space(10)]

    [Header("Wheel Transforms")]
    public List<Transform> Front_Wheel_Transforms; //The front wheel transforms
    public List<Transform> Back_Wheel_Transforms; //The rear wheel transforms

    [Space(10)]

    [Header("Wheel Transforms Rotations")]
    public List<Vector3> Front_Wheel_Rotation; //The front wheel rotation Vectors
    public List<Vector3> Back_Wheel_Rotation; //The rear wheel rotation Vectors

    [Space(15)]

    [Header("Car Settings")]
    public float Motor_Torque = 400; //Motor torque for the car
    public float Max_Steer_Angle = 25f; //The Maximum Steer Angle for the front wheels
    public float BrakeForce = 150f; //The brake force of the wheels
    public float Maximum_Speed; //The top speed of the car

    [Space(15)]

    public float handBrakeFrictionMultiplier = 2; //The handbrake friction multiplier
    private float handBrakeFriction = 0.05f; //The handbrake friction
    public float tempo; //Tempo (don't edit this)

    [Space(15)]

    [Header("Car States")]
    public bool Use_Car_States; //Use car states?
    public bool Car_Started; //Car stared?
    public KeyCode Car_Start_Key; //Key to start the car
    public KeyCode Car_Off_Key; //Key to turn car off

    [Space(15)]

    [Header("Audio Settings")]
    public bool Enable_Audio; //Use audio?
    public bool Enable_Engine_Audio; //use engine audio?
    public AudioSource Engine_Sound; //Audio source for engine sound
    public float Minimum_Pitch_Value; //Minimum pitch value for engine
    public float Maximum_Pitch_Value; //Maximum pitch value for engine

    [Space(15)]

    [Header("Mobile Controls")]
    public bool Mobile_Accelerate;
    public bool Mobile_Brake;

    [Space(15)]

    [Header("Crash System")]
    public bool Enable_Crash_Noise; //Use crash sounds?
    public string[] Crash_Object_Tags; //Objects that will cause car to make the crash sound
    public AudioSource Crash_Sound; //Audiosource for the car crash sounds

    [Space(15)]

    [Header("Drift Settings")]
    public bool Set_Drift_Settings_Automatically = true; //Set the drift setting automatically?
    public float Forward_Extremium_Value_When_Drifting; //Forward extremium value when drifting
    public float Sideways_Extremium_Value_When_Drifting; //Sideways extremium value when drifting

    [Space(15)]


    [Header("Scene Settings")]
    public bool Use_Scene_Settings; //Use scene setting(s)
    public KeyCode Scene_Reset_Key = KeyCode.R; //Scene reset key

    [Space(15)]

    [Header("Other Settings")]
    public Transform Center_of_Mass; //Centre of mass of car
    public float frictionMultiplier = 3f; //Friction Multiplier
    public Rigidbody Car_Rigidbody; //Car rigidbody

    [Space(15)]

    [Header("Debug Values")]
    public float Car_Speed_KPH; //The car speed in KPH
    public float Car_Speed_MPH; //The car speed in MPH

    [Space(15)]
        
    [Header("Gyro Controls")]
    public GyroScript gyro;

    [Space(15)]

    [Header("Audio Manager")]
    public CarAudioManager Audio_Manager;


    public bool HeadLights_On; //Headlights on/off?



    //Debug Values in Int Form
    public int Car_Speed_In_KPH; //Car speed in KPH (integer form)
    public int Car_Speed_In_MPH; //Car speed in MPH (integer form)

    public bool Is_Flying() //bool for if the car is flying or not
    {
        if (!Back_Wheels[0].isGrounded && !Front_Wheels[0].isGrounded)
        {
            return true;
        }
        else
            return false;
    }

    //private Variables
    private Rigidbody rb; //The rb
    private float Brakes = 0f; //Brakes
    private WheelFrictionCurve Wheel_forwardFriction, Wheel_sidewaysFriction; //Wheel friction curve(s)
    private float Next_Boost_Time; //Next boost time

    private Material Headlight_Mat; //Headlight GameObject Material
    private Material BrakeLight_Mat; //Brake Light GameObject Material
    private Material ReverseLight_Mat; //Reverse Light GameObject Material

    //Private Audio Variables
    private float pitch; //Pitch

    //Hidden Variables (not private, but hidden in inspector)
    [HideInInspector] public float currSpeed; //Current speed

    void Start()
    {
        //To Prevent The Car From Toppling When Turning Too Much
        rb = GetComponent<Rigidbody>(); //get rigidbody
        rb.centerOfMass = Center_of_Mass.localPosition; //Set the centre of mass of the rigid body to the centre of mass transform

        SetWheelStability();

        //Turning some things off if their options are disabled

        if (!Enable_Engine_Audio && Engine_Sound != null)
        {
            Engine_Sound.gameObject.SetActive(false); //Disable the engine sound if the engine sound has not been enabled and it is set to some audio source.
        }

        if (!Enable_Audio && (Engine_Sound != null))
        {

            Engine_Sound.gameObject.SetActive(false);
        }
    }

    public void FixedUpdate()
    {
        //Turning car off
        if (Input.GetKeyDown(KeyCode.G) && (Car_Speed_KPH >= 0 && Car_Speed_KPH <= 1.5f) && Use_Car_States)
        { //if the car off key has been pressed and the car speed is 0 and the "use car states" is true
            Turn_Off_Car(); //Turn car off
        }

        //Turning Car on
        if (Input.GetKeyDown(KeyCode.F) && Use_Car_States)
        { //if the "use car states" is true and that the car start key is pressed
            Car_Started = true;
        }

        //If the car states are not in use
        if (!Use_Car_States)
        {
            Car_Started = true;
        }






        // Applying Maximum Speed
        float accelerationInput = Mathf.Max(
            Input.GetAxis("Vertical"),
            Mobile_Accelerate ? 1f : 0f
        );

        bool brakeInput = Input.GetKey(KeyCode.Space) || Mobile_Brake;

        if (Car_Speed_In_KPH < Maximum_Speed && Car_Started)
        {
            foreach (WheelCollider Wheel in Back_Wheels)
            {
                Wheel.motorTorque = accelerationInput *
                    ((Motor_Torque * 5) /
                    (Back_Wheels.Count + Front_Wheels.Count));
            }
        }

        if (Car_Speed_In_KPH >= Maximum_Speed && Car_Started)
        {
            foreach (WheelCollider Wheel in Back_Wheels)
            {
                Wheel.motorTorque = 0;
            }
        }

        if (Car_Speed_In_KPH > Maximum_Speed && Car_Started)
        { 
            
            foreach (WheelCollider Wheel in Back_Wheels)
            {
                Wheel.motorTorque = 0;
            }
        }

        //Making The Car Turn/Steer
        if (Car_Started)
        {

            if (Car_Started)
            {
                float speedFactor = Mathf.Clamp01(Car_Speed_KPH / 150f);

                float steeringReduction = Mathf.Lerp(1f, 0.35f, speedFactor);

                float currentSteerAngle = Max_Steer_Angle * steeringReduction;

                Current_Steering_Input = GetSteeringInput();

                foreach (WheelCollider Wheel in Front_Wheels)
                {
                    Wheel.steerAngle =
                        Current_Steering_Input * currentSteerAngle;
                }
            }
        }

        //Changing speed of the car
        Car_Speed_KPH = Car_Rigidbody.linearVelocity.magnitude * 3.6f; //Calculate car speed in KPH
        Car_Speed_MPH = Car_Rigidbody.linearVelocity.magnitude * 2.237f; //Calculate the car's speed in MPH

        Car_Speed_In_KPH = (int)Car_Speed_KPH; //Convert the float values of the speed to int
        Car_Speed_In_MPH = (int)Car_Speed_MPH; //Convert the float values of the speed to int

        // Update driving audio
        if (Audio_Manager != null)
        {
            Audio_Manager.UpdateDrivingSounds(
                Car_Started ? Car_Speed_KPH : 0f,
                Car_Started && accelerationInput > 0.01f,
                Car_Started && brakeInput
            );
        }



        //Make Car Drift
        WheelHit wheelHit;

        foreach (WheelCollider Wheel in Back_Wheels)
        {
            Wheel.GetGroundHit(out wheelHit);

            if (wheelHit.sidewaysSlip < 0)
                tempo = (1 + -Current_Steering_Input) * Mathf.Abs(wheelHit.sidewaysSlip * handBrakeFrictionMultiplier);

            if (tempo < 0.5) tempo = 0.5f;

            if (wheelHit.sidewaysSlip > 0)
                tempo = (1 + Current_Steering_Input) * Mathf.Abs(wheelHit.sidewaysSlip * handBrakeFrictionMultiplier);

            if (tempo < 0.5) tempo = 0.5f;

            if (wheelHit.sidewaysSlip > .99f || wheelHit.sidewaysSlip < -.99f)
            {
                //handBrakeFriction = tempo * 3;
                float velocity = 0;
                handBrakeFriction = Mathf.SmoothDamp(handBrakeFriction, tempo * 3, ref velocity, 0.1f * Time.deltaTime);
            }

            else
            {
                handBrakeFriction = tempo;
            }
        }

        foreach (WheelCollider Wheel in Front_Wheels)
        {
            Wheel.GetGroundHit(out wheelHit);

            if (wheelHit.sidewaysSlip < 0)
                tempo = (1 + -Current_Steering_Input) * Mathf.Abs(wheelHit.sidewaysSlip * handBrakeFrictionMultiplier);

            if (tempo < 0.5) tempo = 0.5f;

            if (wheelHit.sidewaysSlip > 0)
                tempo = (1 + Current_Steering_Input) * Mathf.Abs(wheelHit.sidewaysSlip * handBrakeFrictionMultiplier);

            if (tempo < 0.5) tempo = 0.5f;

            if (wheelHit.sidewaysSlip > .99f || wheelHit.sidewaysSlip < -.99f)
            {
                //handBrakeFriction = tempo * 3;
                float velocity = 0;
                handBrakeFriction = Mathf.SmoothDamp(handBrakeFriction, tempo * 3, ref velocity, 0.1f * Time.deltaTime);
            }

            else
            {
                handBrakeFriction = tempo;
            }
        }




    }

    public float Current_Steering_Input;

    public float GetSteeringInput()
    {
        if (gyro != null)
            return gyro.steeringInput;

        return Input.GetAxis("Horizontal");
    }


    public void Update()
    {
        //Scene Settings
        if (Use_Scene_Settings)
        {
            if (Input.GetKeyDown(KeyCode.R))
            { //When the reset key is pressed
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //Restart the current scene
            }
        }




        //Rotating The Wheels Meshes so they have the same position and rotation as the wheel colliders
        var pos = Vector3.zero; //position value (temporary)
        var rot = Quaternion.identity; //rotation value (temporary)

        for (int i = 0; i < (Back_Wheels.Count); i++)
        {
            Back_Wheels[i].GetWorldPose(out pos, out rot); //get the world rotation & position of the wheel colliders
            Back_Wheel_Transforms[i].position = pos; //Set the wheel transform positions to the wheel collider positions
            Back_Wheel_Transforms[i].rotation = rot * Quaternion.Euler(Back_Wheel_Rotation[i]); //Rotate the wheel transforms to the rotation of the wheel collider(s) and the rotation offset
        }

        for (int i = 0; i < (Front_Wheels.Count); i++)
        {
            Front_Wheels[i].GetWorldPose(out pos, out rot); //get the world rotation & position of the wheel colliders
            Front_Wheel_Transforms[i].position = pos; //Set the wheel transform positions to the wheel collider positions
            Front_Wheel_Transforms[i].rotation = rot * Quaternion.Euler(Front_Wheel_Rotation[i]); //Rotate the wheel transforms to the rotation of the wheel collider(s) and the rotation offset
        }

        //Make Car Brake
        if ((Input.GetKey(KeyCode.Space) || Mobile_Brake) && Car_Started)
        {
            Brakes = BrakeForce;



            //Drifting and changing wheel collider values
            if (Set_Drift_Settings_Automatically)
            {
                foreach (WheelCollider Wheel in Back_Wheels)
                {
                    Wheel_forwardFriction = Wheel.forwardFriction;
                    Wheel_sidewaysFriction = Wheel.sidewaysFriction;

                    Wheel_forwardFriction.extremumValue = Wheel_forwardFriction.asymptoteValue = ((currSpeed * frictionMultiplier) / 300) + 1;
                    Wheel_sidewaysFriction.extremumValue = Wheel_sidewaysFriction.asymptoteValue = ((currSpeed * frictionMultiplier) / 300) + 1;
                }

                foreach (WheelCollider Wheel in Front_Wheels)
                {
                    Wheel_forwardFriction = Wheel.forwardFriction;
                    Wheel_sidewaysFriction = Wheel.sidewaysFriction;

                    Wheel_forwardFriction.extremumValue = Wheel_forwardFriction.asymptoteValue = ((currSpeed * frictionMultiplier) / 300) + 1;
                    Wheel_sidewaysFriction.extremumValue = Wheel_sidewaysFriction.asymptoteValue = ((currSpeed * frictionMultiplier) / 300) + 1;
                }
            }

            if (!Set_Drift_Settings_Automatically)
            {
                foreach (WheelCollider Wheel in Back_Wheels)
                {
                    //Variables getting assigned
                    Wheel_forwardFriction = Wheel.forwardFriction;
                    Wheel_sidewaysFriction = Wheel.sidewaysFriction;

                    //Setting The Extremium values to the ones that the user defined
                    Wheel_forwardFriction.extremumValue = Forward_Extremium_Value_When_Drifting;
                    Wheel_sidewaysFriction.extremumValue = Sideways_Extremium_Value_When_Drifting;
                }

                foreach (WheelCollider Wheel in Front_Wheels)
                {
                    //Variables getting assigned
                    Wheel_forwardFriction = Wheel.forwardFriction;
                    Wheel_sidewaysFriction = Wheel.sidewaysFriction;

                    //Setting The Extremium values to the ones that the user defined
                    Wheel_forwardFriction.extremumValue = Forward_Extremium_Value_When_Drifting;
                    Wheel_sidewaysFriction.extremumValue = Sideways_Extremium_Value_When_Drifting;
                }
            }
        }

        else
        {
            Brakes = 0f;
        }

        //Apply brake force
        foreach (WheelCollider Wheel in Front_Wheels)
        {
            Wheel.brakeTorque = Brakes; //set the brake torque of the wheels to the brake torque
        }

        foreach (WheelCollider Wheel in Back_Wheels)
        {
            Wheel.brakeTorque = Brakes; //set the brake torque of the wheels to the brake torque
        }



        //Audio System
        if (Enable_Audio)
        {
            if (Enable_Engine_Audio && Car_Started)
            {
                //Setting the pitch according to the speed of the car.
                pitch = Car_Speed_In_KPH / Maximum_Speed + 1f;

                //Do this if the pitch variable exceeds the maximum pitch value
                if (pitch > Maximum_Pitch_Value)
                {
                    pitch = Maximum_Pitch_Value;
                }

                //Do this if the pitch variable is lower than the minimum pitch value
                else if (pitch < Minimum_Pitch_Value)
                {
                    pitch = Minimum_Pitch_Value;
                }

                //This actually sets the audio source pitch
                Engine_Sound.pitch = pitch;
            }

            if (Enable_Engine_Audio && !Car_Started)
            {
                //Stop Engine
                Engine_Sound.Stop();
            }


        }
    }

    void OnCollisionEnter(Collision col)
    {
        //Play the crash sound when car crashes into an object with the tag in the "Crash_Object_Tags" list
        if (Enable_Crash_Noise && Enable_Audio)
        {
            foreach (string tag in Crash_Object_Tags)
            {
                if (col.gameObject.tag == tag)
                {
                    //Play the crash sound:
                    Crash_Sound.Play();
                }

                else
                {
                    //Stop playing the crash sound
                    Crash_Sound.Stop();
                }
            }
        }
    }

    //Functions to turn on/off the brakelights




    public void SetWheelStability()
    {
        foreach (WheelCollider wheel in Front_Wheels)
        {
            WheelFrictionCurve sideways = wheel.sidewaysFriction;

            sideways.stiffness = 1.5f;

            wheel.sidewaysFriction = sideways;
        }

        foreach (WheelCollider wheel in Back_Wheels)
        {
            WheelFrictionCurve sideways = wheel.sidewaysFriction;

            sideways.stiffness = 1.5f;

            wheel.sidewaysFriction = sideways;
        }
    }



    //Turn off car function
    public void Turn_Off_Car()
    {
        Car_Started = false;
    }

    //Function for setting wheel stiffness (not used, just for your own scripts)
    public void Set_Stiffness(float Stiffness_Value)
    {
        Wheel_forwardFriction.stiffness = Stiffness_Value;
        Wheel_forwardFriction.stiffness = Stiffness_Value;
    }


    public void AccelerateDown()
    {
        Mobile_Accelerate = true;
        Debug.Log("MOBILE ACCELERATE PRESSED");
    }

    public void AccelerateUp()
    {
        Mobile_Accelerate = false;
        Debug.Log("MOBILE ACCELERATE RELEASED");
    }

    public void BrakeDown()
    {
        Mobile_Brake = true;
        Debug.Log("MOBILE BRAKE PRESSED");
    }

    public void BrakeUp()
    {
        Mobile_Brake = false;
        Debug.Log("MOBILE BRAKE RELEASED");
    }


}