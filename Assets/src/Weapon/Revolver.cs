using System;
using UnityEngine;
using Random = UnityEngine.Random;


public class Revolver : Weapon {
        [SerializeField] Transform m_ViewModelLaserPosition;    
        [SerializeField] LineRenderer m_Laser;
        
        [SerializeField] int m_ammo;
        [SerializeField] int m_ammoReserve;
        [SerializeField] int m_maxAmmo;
        
        //C
        [SerializeField] float m_bulletSpreadRadius;
        [SerializeField] float m_bulletSpreadRadiusMin;   
        [SerializeField] float m_bulletSpreadRadiusMax;
        
        public override void Shoot() {
                if (m_fireRateDelay > 0.0f)
                        return;

                if (m_ammo <= 0) {
                        //play 
                        return;
                }

                ammo--;
                
                m_fireRateDelay = m_fireRate / 60f;
                float vel = m_player.m_moveVelocity.magnitude; // to get bullet spread
                if (vel < 3f) {
                        m_bulletSpreadRadius = m_bulletSpreadRadiusMin;
                } else if (vel > 3f) {
                        m_bulletSpreadRadius = Mathf.Lerp(m_bulletSpreadRadiusMin, m_bulletSpreadRadiusMax, vel/10f);
                }
                Vector2 spread = new Vector2(
                        Random.Range(-m_bulletSpreadRadius, m_bulletSpreadRadius),
                        Random.Range(-m_bulletSpreadRadius, m_bulletSpreadRadius));
                
                var shootForward  = m_player.m_aimForward
                        + spread.x * Vector3.up
                        + spread.y * Vector3.right;
                
                var cam = m_player.m_playerCamera;

                if (Physics.Raycast(cam.transform.position, m_player.m_aimForward, out RaycastHit hit, m_range)) {
                        var hitCollider = hit.collider;
                        if (hitCollider.TryGetComponent<LimbHitBox>(out var limb)) {
                                limb.Hit();
                        }
                        
                        
                }

        }

        public override void Reload() {
                if (m_fireRateDelay > 0.0f)
                        return;
                
        }
        
        void Update() {
                if (m_fireRateDelay > 0.0f)
                        m_fireRateDelay -= Time.deltaTime;
                
                m_Laser.SetPosition(0, m_ViewModelLaserPosition.position);
                var cam = m_player.m_playerCamera;
                var desiredForward = m_player.m_aimForward;
                
                
                
                if (Physics.Raycast(cam.transform.position, m_player.m_aimForward, out RaycastHit hit, m_range))
                        m_Laser.SetPosition(1, hit.point);
                else 
                        m_Laser.SetPosition(1, m_player.m_aimForward * 10000f);
        }
}

