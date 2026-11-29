using System.Collections.Generic;
using RMC.Player_Interaction.ThePlayerGeneralManager;
using RMC.Player_Interaction.Damage_Interaction;
using UnityEngine;

public class PlayerManager : MonoBehaviour , Reveria_Contract_Broker
{
    [Header ("References")]
    public RMC_ThePlayerGeneralManager GManager;
    private IFrames IframesLibrary;
    [Header ("IsPlayerDead?")]

    public bool Is_ArkhalisDead = false; 
    public bool Is_AriamisDead = false;

    [Header ("RenderObjectList")]
    public List<GameObject> Render_Objects = new List<GameObject>();
    [Header ("Interactions")]
    public  bool _CanInteract = false; 
    public bool _CanResiveDamage = false; 
    public bool _Iframes = false; 
    [Header ("Player Stats")]
    [SerializeField] private PlayerStats Stats; 

    public float Arkhalis_HPStatus;
    public float Ariamis_HPstatus;

    [Header ("Is Arkhalisor Ariamis Active")]
    public bool _IsAriamisActive;
    public bool _IsArkhalisActive; 

    [Header ("Player Can Move")]
    
    public bool PlayerCanMove = true; 
    ///<Regla de HP>
    ///  el daño solo puede ser 1 o 0.5, no mas que esto
    /// <end> 

    void Awake()
    {
        Arkhalis_HPStatus = GManager.ArkhalisHPStatus_AfterUpgrades;
        Ariamis_HPstatus = GManager.AriamisHPStatus_AfterUpgrades; 
        IframesLibrary = gameObject.AddComponent<IFrames>();

    }

    public void HealthAllPlayers()
    {
        Arkhalis_HPStatus = GManager.ArkhalisHPStatus_AfterUpgrades;
        Ariamis_HPstatus = GManager.AriamisHPStatus_AfterUpgrades; 
    }

    public void Health_Arkhalis(float HP_Status)
    {
        Arkhalis_HPStatus = HP_Status;
    }

    public void Health_Ariamis(float HP_Status)
    {
        Ariamis_HPstatus = HP_Status;
    }
    void Update()
{
    if (IframesLibrary != null) _Iframes = IframesLibrary.FromLibrary_Dot_Iframes;
}

public void ApplyDamageAndTriggerIframes(float Damage)
{
    if (!_CanResiveDamage || _Iframes) return;

    float validDamage = Mathf.Clamp(Mathf.Floor(Damage * 2f) / 2f, 0.5f, 1f);

    if (_IsArkhalisActive && !Is_ArkhalisDead)
    {
        Arkhalis_HPStatus -= validDamage;
        if (Arkhalis_HPStatus <= 0f) { Arkhalis_HPStatus = 0f; Is_ArkhalisDead = true; }
    }
    else if (_IsAriamisActive && !Is_AriamisDead)
    {
        Ariamis_HPstatus -= validDamage;
        if (Ariamis_HPstatus <= 0f) { Ariamis_HPstatus = 0f; Is_AriamisDead = true; }
    }

    if (IframesLibrary != null && Stats != null)
    {
        IframesLibrary.Iframes_Active(Stats.Iframes_OnHit);
        _Iframes = true;
    }
}

}
