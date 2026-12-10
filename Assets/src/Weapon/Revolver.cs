using UnityEngine;

    [CreateAssetMenu(fileName = "Revolver", menuName = "Scriptable Objects/Revolver")]
public class Revolver : Weapon {
        [SerializeField] Transform m_ViewModelLaserPosition;    
    
        [SerializeField] int m_ammo;
        [SerializeField] int m_ammoReserve;
        [SerializeField] int m_maxAmmo;
        
        //CS-Like accuracy, don't want 
        [SerializeField] float m_bulletSpreadRadiusMin;   
        [SerializeField] float m_bulletSpreadRadiusMax;
        
        
        public override void Shoot(Vector3 cameraForward, Vector3 cameraPosition) {
            
        } 
}

