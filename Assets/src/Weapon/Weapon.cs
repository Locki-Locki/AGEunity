using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Weapon")]
public class Weapon : ScriptableObject {
    [SerializeField] Player m_player;
    
    [SerializeField] float m_fireRate;
    [SerializeField] float m_damage;
    
    
    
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
