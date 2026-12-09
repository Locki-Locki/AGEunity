using UnityEngine;

public class Weapon : ScriptableObject {
    
    [SerializeField] float m_fireRate;
    [SerializeField] float m_damage;
    [SerializeField] float m_kickBack;

    [SerializeField] int m_ammo;
    [SerializeField] int m_maxAmmo;
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    /*void Start() {
        
    }*/

    // Update is called once per frame
    /*void Update() {
        
    }*/

    public virtual void Shoot() {
        
    }
}
