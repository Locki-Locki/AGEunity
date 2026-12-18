using System;
using Unity.VisualScripting;
using UnityEngine;

public class LimbHitBox : MonoBehaviour {
    public enum LimbHitBoxType : int {
        ENone,
        EDebug,
        EHead,
        ELeftArm,
        ERightArm,
        ELeftLeg,
        ERightLeg,
        ETorso,
    }
    
    [SerializeField] Enemy m_parent;
    [SerializeField] Animator m_parentAnimator;
    [SerializeField] String m_animationTriggerName; // for animation trigger
    [SerializeField] LimbHitBoxType m_limbType;

    [SerializeField] float m_damagePrecentage;
    
    public void Hit(float damage) {
        switch (m_limbType) {
            case  LimbHitBoxType.EDebug:
                Debug.Log("Hit Limb - " + m_animationTriggerName);
                break;
            
            case LimbHitBoxType.EHead://actual implementation
            case LimbHitBoxType.ELeftArm:
            case LimbHitBoxType.ERightArm:
            case LimbHitBoxType.ELeftLeg:
            case LimbHitBoxType.ERightLeg:
            case LimbHitBoxType.ETorso:
            default:
                //m_parentAnimator.SetTrigger(m_animationTriggerName);
                m_parent.ApplyDamageByLimbType(m_limbType, damage, m_damagePrecentage);
                break;
            
            case LimbHitBoxType.ENone:
                return;
        }
        
            
    }
    
}
