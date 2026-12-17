using System;
using Unity.VisualScripting;
using UnityEngine;

public class LimbHitBox : MonoBehaviour {
    public enum LimbHitBoxType {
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
    
    void OnTriggerEnter(Collider other) {
            m_parentAnimator.SetTrigger(m_animationTriggerName);
            m_parent.ApplyDamageByLimbType(m_limbType);
    }
    
}
