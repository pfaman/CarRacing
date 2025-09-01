using UnityEngine;
public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    [SerializeField] WheelCollider m_frontLeftWheelColldider;
    [SerializeField] WheelCollider m_frontRightWheelColldider;
    [SerializeField] WheelCollider m_BackLeftWheelColldider;
    [SerializeField] WheelCollider m_BacktRightWheelColldider;

    [Header("Wheel Transforms")]
    [SerializeField] Transform m_frontLeftWheelTransform;
    [SerializeField] Transform m_frontRightWheelTransform;
    [SerializeField] Transform m_BackLeftWheelTransform;
    [SerializeField] Transform m_BackRightWheelTransform;

    [Header("Wheel Data")]
    [SerializeField] float m_motarForce;
    [SerializeField] float m_steerAngle;
    [SerializeField] float m_breakForce;

    [Header("Input System")]
    float m_horizonatalInput;
    float m_verticalInput;

    [SerializeField] Transform m_carCentreOfMassTransform;
    [SerializeField] Rigidbody m_rigidBody;

    private void Start()
    {
        m_rigidBody.centerOfMass = m_carCentreOfMassTransform.transform.localPosition;
    }
    private void FixedUpdate()
    {
        MotarForce();
        UpdateWheels();
        GetInput();
        Steering();
        ApplyBrakes();
        PowerSteering();
    }
    private void UpdateWheels()
    {
        RotateWheel(m_frontLeftWheelColldider, m_frontLeftWheelTransform);
        RotateWheel(m_frontRightWheelColldider, m_frontRightWheelTransform);
        RotateWheel(m_BackLeftWheelColldider, m_BackLeftWheelTransform);
        RotateWheel(m_BacktRightWheelColldider, m_BackRightWheelTransform);
    }

    private void ApplyBrakes()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            m_frontRightWheelColldider.brakeTorque = m_breakForce;
            m_frontLeftWheelColldider.brakeTorque = m_breakForce;
            m_BackLeftWheelColldider.brakeTorque = m_breakForce;
            m_BacktRightWheelColldider.brakeTorque = m_breakForce;
            m_rigidBody.drag = 1f;
        }
        else
        {
            m_frontRightWheelColldider.brakeTorque = 0;
            m_frontLeftWheelColldider.brakeTorque = 0;
            m_BackLeftWheelColldider.brakeTorque = 0;
            m_BacktRightWheelColldider.brakeTorque = 0;
            m_rigidBody.drag = 0f;

        }
    }
    private void MotarForce()
    {
        m_frontLeftWheelColldider.motorTorque = m_motarForce * m_verticalInput;
        m_frontRightWheelColldider.motorTorque = m_motarForce * m_verticalInput;
    }
    private void RotateWheel(WheelCollider p_wheelColldier, Transform p_wheelTransform)
    {
        Vector3 t_pos;
        Quaternion t_rot;
        p_wheelColldier.GetWorldPose(out t_pos, out t_rot);
        p_wheelTransform.position = t_pos;
        p_wheelTransform.rotation = t_rot;
    }
    
    private void PowerSteering()
    {
        if(m_horizonatalInput == 0)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, 0), Time.deltaTime);
        }
    }
    private void GetInput()
    {
       m_horizonatalInput = Input.GetAxis("Horizontal");
       m_verticalInput =  Input.GetAxis("Vertical");
    }
    private void Steering()
    {
        m_frontLeftWheelColldider.steerAngle = m_steerAngle * m_horizonatalInput;
        m_frontRightWheelColldider.steerAngle = m_steerAngle * m_horizonatalInput;
    }
}
