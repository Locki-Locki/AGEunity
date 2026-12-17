using System;
using UnityEngine;


public class Revolver : Weapon {
        [SerializeField] Transform m_ViewModelLaserPosition;    
        [SerializeField] LineRenderer m_Laser;
        
        [SerializeField] int m_ammo;
        [SerializeField] int m_ammoReserve;
        [SerializeField] int m_maxAmmo;
        
        //C
        [SerializeField] float m_bulletSpreadRadiusMin;   
        [SerializeField] float m_bulletSpreadRadiusMax;
        
        public override void Shoot() {
                   
        }

        public override void Reload() {
                
        }
        
        void Update() {
                m_Laser.SetPosition(0, m_ViewModelLaserPosition.position);
                var cam = m_player.m_playerCamera;
                var desiredForward = m_player.m_aimForward;
                
                
                
                if (Physics.Raycast(cam.transform.position, m_player.m_aimForward, out RaycastHit hit, m_range))
                        m_Laser.SetPosition(1, hit.point);
                else 
                        m_Laser.SetPosition(1, m_player.m_aimForward * 10000f);
        }
}

