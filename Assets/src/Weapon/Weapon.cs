using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Weapon")]
public class Weapon : ScriptableObject {
    [SerializeField] Player m_player;

    public enum FireType : int {
        EAuto,
        ESemiAuto,
        EBurst
    }
    
    [SerializeField] float m_fireRate;
    [SerializeField] float m_damage;
    public FireType m_fireType;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    /*void Start() {
        
    }*/

    // Update is called once per frame
    /*void Update() {
        
    }*/

    public virtual void Shoot(Vector3 cameraForward, Vector3 cameraPosition) {
        Debug.Log("Base Shoot invoked, this shouldn't be happening...");
    }
}
