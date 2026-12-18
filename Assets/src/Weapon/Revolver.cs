using System;
using UnityEditor.PackageManager;
using UnityEngine;
using Random = UnityEngine.Random;


public class Revolver : Weapon {
        [SerializeField] Transform m_ViewModelLaserPosition;    
        [SerializeField] LineRenderer m_Laser;

        [SerializeField] GameObject m_BulletDecal;
        
        [SerializeField] float m_reloadDelay;
        [SerializeField] int m_ammo;
        [SerializeField] int m_ammoReserve;
        [SerializeField] int m_maxAmmo; //probably better called "clipsize" or something? it's a revolver tho
        
        //C
        [SerializeField] float m_bulletSpreadRadius;
        [SerializeField] float m_bulletSpreadRadiusMin;   
        [SerializeField] float m_bulletSpreadRadiusMax;
        
        
        
        public override void Shoot() {
                
                if (m_fireRateDelay > 0.0f)
                        return;

                if (m_ammo <= 0) 
                        return;

                m_ammo--;
                
                m_fireRateDelay = m_fireRate / 60f;
                float vel = m_player.m_moveVelocity.magnitude; // to get bullet spread
                if (vel < 1f) {
                        m_bulletSpreadRadius = m_bulletSpreadRadiusMin;
                } else if (vel > 1f) {
                        m_bulletSpreadRadius = Mathf.Lerp(m_bulletSpreadRadiusMin, m_bulletSpreadRadiusMax, vel/3f);
                }
                Vector2 spread = new Vector2(
                        Random.Range(-m_bulletSpreadRadius, m_bulletSpreadRadius),
                        Random.Range(-m_bulletSpreadRadius*0.78f, m_bulletSpreadRadius*0.78f));
                
                var shootForward  = m_player.m_aimForward
                        + spread.x * Vector3.up
                        + spread.y * Vector3.right;
                
                var cam = m_player.m_playerCamera;

                if (Physics.Raycast(cam.transform.position, shootForward, out RaycastHit hit, m_range)) {
                        var hitCollider = hit.collider;
                        if (hitCollider.TryGetComponent<LimbHitBox>(out var limb)) {
                                limb.Hit(m_damage);
                        }
                        
                        Instantiate(m_BulletDecal, hit.point, Quaternion.LookRotation(hit.normal));

                        
                }
                
                
                float punchup = Random.Range(-0.3f, -15f);
                float punchside = Random.Range(-5f,5f);

                m_player.m_lookPunchOffset = new Vector2(punchside, punchup);
                
                m_fireRateDelay = m_fireRate / 60f;
                
        }

        public override void Reload() {
                if (m_fireRateDelay > 0.0f // will need to be adjusted for the plan ahead fast reload or could be it's own func.
                        || m_ammoReserve <= 0
                        || m_ammo == m_maxAmmo)
                        return;
                
               /* think this section is more appropriate for clip magazine guns
                 we want to load each round individually. and use Fast reload seed loader for this
                if (m_ammo == 0) { 
                        m_ammoReserve -= m_maxAmmo;
                        if (m_ammoReserve < 0) {
                                m_ammo = m_maxAmmo + m_ammoReserve;
                                m_ammoReserve = 0;
                                return;
                        }
                        m_ammo = m_maxAmmo;
                        return;
                }*/
               
               m_ammo++; m_ammoReserve--; //simple as that lol
               m_fireRateDelay = m_reloadDelay; // make it like 2 seconds or something evil
        }
        
        void Update() {
                m_ammoDisplay = m_ammo.ToString() + "/" + m_ammoReserve.ToString();
                
                m_tmpText.text = m_ammoDisplay;
                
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

