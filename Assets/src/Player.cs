using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {
    [Category("References")]
    [SerializeField] private PlayerInput m_pi;
    [SerializeField] private Camera m_playerCamera;
    [SerializeField] private Camera m_ViewModelCamera;

    //Input References
    private InputActionReference m_lookAct;
    private InputActionReference m_moveAct;


    [Category("Constant Members")]
    [Header("movement")]
    [SerializeField] private float m_moveSpeed;
    [SerializeField] private float m_moveDrag;

    [SerializeField] private float m_moveMaxVelocity;
    [Header("look")]
    [SerializeField] private float m_lookSpeed;
    [SerializeField] private float m_lookDrag;

    //movement
    private Vector3 m_moveVelocity;
    private Vector2 m_moveWish;

    //look bs
    private Vector2 m_lookWish;
    private Vector2 m_lookSway;
    private Vector2 m_lookVelocity;
    private Vector2 m_lookOffset; //viewpunch, like Counter Strike
    //aim (part of look, this is for the ray cast direction for the gun based on camera forward)
    private Vector2 m_aimRNG;
    private Vector2 m_aimOffset;


    void AssignInputActions() {
        AssignInputAction("Look", m_lookAct);
        AssignInputAction("Move", m_moveAct);
        
    }

    void AssignInputAction(string actionName, InputActionReference actionReference) {
        var act = m_pi.currentActionMap.FindAction(actionName);
        actionReference.Set(act);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        AssignInputActions();
    }

    // Update is called once per frame
    void Update() {
        
    }

    
    void Move() {

    }

    void Look() {

    }
}
