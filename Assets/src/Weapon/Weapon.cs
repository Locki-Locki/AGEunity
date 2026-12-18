using TMPro;
using UnityEngine;

public class Weapon : MonoBehaviour {
    [SerializeField] protected Player m_player;

    public enum FireType : int {
        EAuto,
        ESemiAuto,
        EBurst
    }

    [SerializeField] protected float m_range;
    [SerializeField] protected float m_fireRate;
    [SerializeField] protected float m_fireRateDelay;
    [SerializeField] protected float m_damage;
    [SerializeField] protected TMP_Text m_tmpText;
    public FireType m_fireType;
    public string m_ammoDisplay;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    /*void Start() {
        
    }*/

    // Update is called once per frame
    /*void Update() {
        
    }*/

    public virtual void Shoot() {
        Debug.Log("Base Shoot invoked, this shouldn't be happening...");
    }

    public virtual void Reload() {
        Debug.Log("Base Reload invoked, this shouldn't be happening...");
    }
}
