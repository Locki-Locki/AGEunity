using System.ComponentModel;
using TMPro;
using Unity.Mathematics.Geometry;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class Player : MonoBehaviour {
    [Category("References")]
    [SerializeField] private PlayerInput m_pi;
    public Camera m_playerCamera;
    [SerializeField] private Camera m_viewModelCamera;
    [SerializeField] private CharacterController m_charC;
    [SerializeField] private LayerMask m_groundMask;
    [SerializeField] private TMP_Text m_velocityDisplayDebug;
    
    private CursorLockMode m_cursorLockMode =  CursorLockMode.Locked;
    bool m_cursorHide = false;
    
    public Weapon m_currentWeapon;
    //Input References
    private InputAction m_lookAct;
    private InputAction m_moveAct;
    private InputAction m_aimAct;
    private InputAction m_shootAct;
    private InputAction m_reloadAct;
    
    
    
    [Category("Constant Members")]

    enum States : int { //might be better as STATE class based state machine but can't be fucked rn
        ENormal,
        ESprint,
        EAim,
        EReloading
    };
    
    [SerializeField] private States m_state = States.ENormal;
    
    [Header("movement")]
    [SerializeField] private float m_moveSpeed;
    [SerializeField] private float m_moveAcceleration;
    [SerializeField] private float m_moveDrag;
    [SerializeField] private float m_moveStopSpeed;
    [SerializeField] private float m_moveMaxSpeed;
    const float Gravity = 9.81f;
    [Header("look")]
    [SerializeField] private float m_lookSpeed;
    [SerializeField] private float m_aimSpeed;
    [SerializeField] private float m_mouseSensitivity;
    //[SerializeField] private float m_lookDrag;
    //[SerializeField] private bool m_wishLookOnly;
    //look bs
    [SerializeField] private Vector2 m_lookWish;
    private Vector2 m_lookAimOffset;
    
    private Vector2 m_lookTotalOffset;
    [SerializeField] private float m_lookCameraPitch;
    [Header("Look Sway")]
    private float m_swayi; // sway increment
    private Vector2 m_lookSwayOffset;

    [SerializeField] float m_lookSwayLerpAmmount;
    [SerializeField] float m_lookSwayAmplitude;
    [SerializeField] float m_lookSwaySpeed;

    [Header("Camera specifics")]
    [SerializeField] private float m_fov;
    [SerializeField] float m_aimZoomFov;
    
    private Vector2 m_lookVelocity;
    public Vector2 m_lookPunchOffset;//viewpunch, like Counter Strike 
    public Vector3 m_aimForward;
    //aim (part of look, this is for the ray cast direction for the gun based on camera forward)

    [Header("Movement")]
    //movement
    public Vector3 m_moveVelocity;
    [SerializeField] private Vector2 m_moveWish;
    private Vector3 m_moveWishVelocity;

   
    
    

    private void AssignInputActions() {
        //AssignInputAction("Look", m_lookAct);
        m_lookAct = m_pi.currentActionMap.FindAction("Look");
        //AssignInputAction("Move", m_moveAct);
        m_moveAct = m_pi.currentActionMap.FindAction("Move");
        m_aimAct = m_pi.currentActionMap.FindAction("Aim");
        m_shootAct = m_pi.currentActionMap.FindAction("Shoot");
        m_reloadAct = m_pi.currentActionMap.FindAction("Reload");
    }

    /*private void AssignInputAction(string actionName, InputActionReference act) {
        act = m_pi.currentActionMap.FindAction(actionName); this  literally doesn't work, awesome!
    }*/
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        AssignInputActions();
        
    }

    // Update is called once per frame
    void Update() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        m_velocityDisplayDebug.text = m_moveVelocity.magnitude.ToString();
        
        Look();
        Move();
        
        
    }

    bool Aim() {
        if (!m_aimAct.IsPressed() || m_state == States.ESprint) {
            if (m_swayi > 0.0f) 
                m_swayi -= Time.deltaTime;
            
            m_lookSwayOffset = Vector2.Lerp(m_lookSwayOffset, Vector2.zero, m_lookSpeed * Time.deltaTime);
            m_lookAimOffset = Vector2.Lerp(m_lookAimOffset, Vector2.zero, m_aimSpeed * Time.deltaTime);
            
            if (m_playerCamera.fieldOfView < m_fov) {
                float curfov = m_playerCamera.fieldOfView;
                m_playerCamera.fieldOfView = Mathf.Lerp(curfov, m_fov, 40*Time.deltaTime);
            }
            
            if (m_state == States.EAim)
                m_state = States.ENormal;

            m_aimForward = m_playerCamera.transform.forward;
            
            return false;
        }
        // function isn't just the is pressed we want to get aim forward and do the remaining camera stuff
        m_state = States.EAim;
        
        if (m_playerCamera.fieldOfView > m_aimZoomFov) {
            float curfov = m_playerCamera.fieldOfView;
            m_playerCamera.fieldOfView = Mathf.Lerp(curfov, m_aimZoomFov, 40*Time.deltaTime);
        }
        
        //looksway
        m_swayi += m_lookSwaySpeed * Time.deltaTime;
        Vector2 lookSwayWish;
        lookSwayWish.x = Mathf.Sin(m_swayi) * m_lookSwayAmplitude;
        lookSwayWish.y = Mathf.Cos(m_swayi * 2)* m_lookSwayAmplitude;
        
        m_lookSwayOffset = Vector2.Lerp(m_lookSwayOffset, lookSwayWish, m_lookSwayLerpAmmount);
        
        //Aim offsets etc.
        m_lookAimOffset= Vector2.Lerp(m_lookAimOffset, m_lookWish * m_mouseSensitivity,0.003f);
        if (m_lookAimOffset.magnitude > 30.0f) {
            m_lookAimOffset.Normalize();
            m_lookAimOffset *= 30f;
        }
        m_lookAimOffset = Vector2.Lerp(m_lookAimOffset, Vector2.zero, m_aimSpeed * Time.deltaTime);
        
        m_aimForward = m_playerCamera.transform.forward 
            + m_playerCamera.transform.right * m_lookAimOffset.x
            + m_playerCamera.transform.up * m_lookAimOffset.y;
        return true;
    }

    
    
    void Shoot() {
        if (!m_currentWeapon) //could do melee here later but what ever
            return;
        
        if ((m_currentWeapon.m_fireType == Weapon.FireType.ESemiAuto
            && m_shootAct.WasPressedThisFrame())
            || (m_currentWeapon.m_fireType == Weapon.FireType.EAuto
            && m_shootAct.IsPressed())) {
            m_currentWeapon.Shoot();
        }
    }

    void Reload() {
        if (!m_currentWeapon) //could do melee here later but what ever
            return;
        if (m_reloadAct.WasPressedThisFrame())
            m_currentWeapon.Reload();
    }
    bool IsGrounded() {
        float maxDistance = 1f;
        float sweepRadius = m_charC.radius * 0.99f;
        return (Physics.SphereCast(
             transform.position,
             sweepRadius,
             Vector3.down,
             out var info,
             maxDistance - sweepRadius,
             m_groundMask,
             QueryTriggerInteraction.Ignore
             ) || m_charC.isGrounded);  // I took this form our group project, Declan made it SphereCast
    }
    
    void Move() {
        m_moveWish = m_moveAct.ReadValue<Vector2>();
        m_moveWishVelocity = m_moveWish.x * transform.right + m_moveWish.y * transform.forward;
        if (IsGrounded()) {
            Physics.Raycast(transform.position, Vector3.down, 
                out RaycastHit hit, 
                1.3f, m_groundMask, QueryTriggerInteraction.Ignore);

            if (hit.collider != null || hit.normal != Vector3.up) {
                m_moveWishVelocity = Vector3.ProjectOnPlane(m_moveWishVelocity, hit.normal).normalized;
            }
            
            Accelerate();
            Dampen();
        } else {
            AirAccelerate();
            m_moveVelocity.y -= Gravity * Time.deltaTime;
        }
        
        m_charC.Move(m_moveVelocity * Time.deltaTime);
    }
    
    void AirAccelerate() { // prob won't be in air so
        float addSpd = 0.0f;
        float accelSpd = 0.0f;
        float wishSpd = 0.0f;
        float curSpd = 0.0f;

        wishSpd = m_moveWishVelocity.magnitude;

        curSpd = Vector3.Dot(m_moveVelocity, m_moveWishVelocity);

        addSpd = wishSpd - curSpd;

        if (addSpd <= 0.0f)
            return;

        accelSpd = m_moveAcceleration * wishSpd * Time.deltaTime;
//main diff with air accel is wishspd rather than Speed

        if (accelSpd >= addSpd)
            accelSpd = addSpd;

        m_moveVelocity += accelSpd * m_moveWishVelocity;
    }
    
    void Accelerate() { //quake because i've used it 3 times atp why not
        float addSpd = 0.0f;
        float accelSpd = 0.0f;
        float curSpd = 0.0f;

        curSpd = Vector3.Dot(m_moveVelocity, m_moveWishVelocity);

        addSpd = m_moveSpeed - curSpd;

        if (addSpd <= 0.0f)
            return;

        accelSpd = m_moveAcceleration * Time.deltaTime * m_moveSpeed;
        if (accelSpd >= addSpd)
            accelSpd = addSpd;

        m_moveVelocity += accelSpd * m_moveWishVelocity;

    }

    void Dampen() {
        float newSpd = 0.0f;
        float control = 0.0f;
        float velSpd = 0.0f;

        velSpd = m_moveVelocity.magnitude;

        if (velSpd < 0.1f || m_moveVelocity == Vector3.zero) return;
        
        control = velSpd;

        newSpd = velSpd - Time.deltaTime * control * m_moveDrag;
        if (newSpd < 0.0f)
            newSpd = 0.0f;

        if (newSpd == velSpd)
            return;
        
        newSpd /= velSpd;
        m_moveVelocity *= newSpd;
        
    }
    
    void Look()
    {
        //likely to refactor
        m_lookWish = m_lookAct.ReadValue<Vector2>();
        m_lookCameraPitch -= m_lookWish.y * m_mouseSensitivity;
        m_lookCameraPitch = Mathf.Clamp(m_lookCameraPitch, -88.0f, 88.0f);
        
        transform.Rotate(Vector3.up * (m_lookWish.x * m_mouseSensitivity));
        if (m_lookAimOffset != Vector2.zero)
            m_lookPunchOffset = Vector2.Lerp(m_lookPunchOffset, Vector2.zero, m_lookSpeed * Time.deltaTime);
        //if (m_wishLookOnly) return;
        
        //clunky stuff beyond here.
        if (Aim())
            Shoot();
        else
            Reload();
        
        m_lookTotalOffset = m_lookSwayOffset + m_lookPunchOffset;
        
        m_playerCamera.transform.localRotation = Quaternion.Euler(Vector3.right * m_lookCameraPitch 
                                                                  + Vector3.right * m_lookTotalOffset.y 
                                                                  + Vector3.up * m_lookTotalOffset.x);
        
    }
}
