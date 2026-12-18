using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour {
    
    [SerializeField] float m_hp;
    [SerializeField] float m_maxHp;
    [SerializeField] Slider m_hpSlider;
    [SerializeField] TMP_Text m_hpText;
    [SerializeField] TMP_Text m_damageText;

    int[] m_limbPosture = { 
        -1, //none
        -1, //debug
        0,//head
        0,//Larm
        0,//Rarm
        0,//LLeg
        0,//Rleg
        0//Torso
        // Index is based off LimbHitBox.LimbType
    };
    
    public void ApplyDamageByLimbType(LimbHitBox.LimbHitBoxType limbHitBox, float damage, float scale) {
        if (m_hp <= 0) return; // dead
        
        float postureBonus = m_limbPosture[(int)limbHitBox] * 0.1333f; // I always hate how you have to cast enums
        m_limbPosture[(int)limbHitBox] = 0;
        switch (limbHitBox) { // apply limb posture
            case LimbHitBox.LimbHitBoxType.EHead:
                m_limbPosture[(int)LimbHitBox.LimbHitBoxType.ELeftArm]++;
                m_limbPosture[(int)LimbHitBox.LimbHitBoxType.ERightArm]++;
                break;
            
            case LimbHitBox.LimbHitBoxType.ETorso:
                m_limbPosture[(int)LimbHitBox.LimbHitBoxType.ELeftLeg]++;
                m_limbPosture[(int)LimbHitBox.LimbHitBoxType.ERightLeg]++;
                break;
            
            case LimbHitBox.LimbHitBoxType.ELeftArm:
            case LimbHitBox.LimbHitBoxType.ERightArm:
                m_limbPosture[(int)LimbHitBox.LimbHitBoxType.ETorso]++;
                break;
            
            case LimbHitBox.LimbHitBoxType.ELeftLeg:
            case LimbHitBox.LimbHitBoxType.ERightLeg:
                m_limbPosture[(int)LimbHitBox.LimbHitBoxType.ETorso]++;
                m_limbPosture[(int)LimbHitBox.LimbHitBoxType.EHead] += 2;
                
                    break;
            
            
            default:
            case LimbHitBox.LimbHitBoxType.EDebug:
            case LimbHitBox.LimbHitBoxType.ENone:
                return;
        }
        
        m_hp -= damage * postureBonus + scale;
        
        
        m_hpSlider.value = m_hp/m_maxHp;
        m_hpText.text = $"{m_hp}/{m_maxHp}";
        m_damageText.text = $"Hit - {limbHitBox.ToString()}" +
                            $"\nScale-{scale*100}%" +
                            $"\nPosture-{postureBonus*100}%"+
                            $"\nDmg-{damage * postureBonus + scale}";
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        m_hp = m_maxHp;
        m_hpText.text = $"{m_hp}/{m_maxHp}";  
    }

    // Update is called once per frame
    void Update() {
        
    }
}
