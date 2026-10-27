using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {
    [Category("References")]
    [SerializeField] private PlayerInputManager m_pi;
    [SerializeField] private Camera m_playerCamera;
    [SerializeField] private Camera m_ViewModelCamera;

    [Category("Constant Members")]
    [SerializeField] float m_moveSpeed;
    [SerializeField] float m_lookSpeed;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        
    }

    // Update is called once per frame
    void Update() {
        
    }
}
