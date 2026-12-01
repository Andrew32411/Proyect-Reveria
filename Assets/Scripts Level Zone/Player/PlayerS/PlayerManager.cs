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

    // TODO(UI): Referencia a HealthSquaresUI para reflejar la vida del personaje activo sin mezclar lógica de HUD en el back.
    [Header ("UI")]
    public HealthSquaresUI healthSquaresUI;
    // TODO(UI): Referencia a PlayerStatsUIController para sincronizar las estadísticas base del personaje activo sin tocar PlayerStats.
    public PlayerStatsUIController statsUIController;

    // NOTE(UI): Caché de estado para detectar cambios externos de personaje activo o HP aunque ocurran fuera de este script.
    private bool _lastIsArkhalisActive;
    private bool _lastIsAriamisActive;
    private float _lastArkhalisHP;
    private float _lastAriamisHP;

    ///<Regla de HP>
    ///  el daño solo puede ser 1 o 0.5, no mas que esto
    /// <end> 

    void Awake()
    {
        Arkhalis_HPStatus = GManager.ArkhalisHPStatus_AfterUpgrades;
        Ariamis_HPstatus = GManager.AriamisHPStatus_AfterUpgrades; 
        IframesLibrary = gameObject.AddComponent<IFrames>();

        // FIX(UI): Sincroniza la barra de cuadrados al arrancar porque aquí se inicializan las vidas de ambos personajes.
        SyncHealthUI();
        // FIX(UI): Carga las estadísticas base iniciales en PlayerStatsUIController al arrancar la escena.
        SyncStatsUI();
    }

    public void HealthAllPlayers()
    {
        Arkhalis_HPStatus = GManager.ArkhalisHPStatus_AfterUpgrades;
        Ariamis_HPstatus = GManager.AriamisHPStatus_AfterUpgrades;

        // FIX(UI): Refresca la UI cuando se restaura la vida de ambos personajes.
        SyncHealthUI();
    }

    public void Health_Arkhalis(float HP_Status)
    {
        Arkhalis_HPStatus = HP_Status;

        // FIX(UI): Refresca la UI cuando se modifica directamente la vida de Arkhalis.
        SyncHealthUI();
    }

    public void Health_Ariamis(float HP_Status)
    {
        Ariamis_HPstatus = HP_Status;

        // FIX(UI): Refresca la UI cuando se modifica directamente la vida de Ariamis.
        SyncHealthUI();
    }

    void Update()
    {
        if (IframesLibrary != null) _Iframes = IframesLibrary.FromLibrary_Dot_Iframes;

        // NOTE(UI): Comprueba si cambió el personaje activo o su HP desde otro script para mantener la UI al día.
        if (_IsArkhalisActive != _lastIsArkhalisActive ||
            _IsAriamisActive != _lastIsAriamisActive ||
            !Mathf.Approximately(Arkhalis_HPStatus, _lastArkhalisHP) ||
            !Mathf.Approximately(Ariamis_HPstatus, _lastAriamisHP))
        {
            SyncHealthUI();
        }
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

        // FIX(UI): Actualiza los cuadrados después de aplicar daño para reflejar la vida restante o la muerte.
        SyncHealthUI();
    }

    // NOTE(UI): Convierte la vida float (que admite 0.5) a int para adaptarla a RefreshHealth(int, int) sin alterar HealthSquaresUI.
    public void SyncHealthUI()
    {
        _lastIsArkhalisActive = _IsArkhalisActive;
        _lastIsAriamisActive = _IsAriamisActive;
        _lastArkhalisHP = Arkhalis_HPStatus;
        _lastAriamisHP = Ariamis_HPstatus;

        // FIX(UI): Mantiene sincronizadas las estadísticas base cuando cambia el personaje activo (Arkhalis/Ariamis).
        SyncStatsUI();

        if (healthSquaresUI == null) return;

        float activeCurrentHp = 0f;
        float activeMaxHp = 0f;

        if (_IsArkhalisActive)
        {
            activeCurrentHp = Arkhalis_HPStatus;
            if (GManager != null)
            {
                activeMaxHp = GManager.ArkhalisHPStatus_AfterUpgrades;
            }
        }
        else if (_IsAriamisActive)
        {
            activeCurrentHp = Ariamis_HPstatus;
            if (GManager != null)
            {
                activeMaxHp = GManager.AriamisHPStatus_AfterUpgrades;
            }
        }

        int uiCurrentHealth = Mathf.CeilToInt(activeCurrentHp);
        int uiMaxHealth = Mathf.RoundToInt(activeMaxHp);

        healthSquaresUI.RefreshHealth(uiCurrentHealth, uiMaxHealth);
    }

    // NOTE(UI): Sincroniza MaxHealth, AttackDamage y MoveSpeed en PlayerStatsUIController según el personaje activo.
    public void SyncStatsUI()
    {
        if (statsUIController == null || Stats == null) return;

        if (_IsArkhalisActive)
        {
            statsUIController.SetBaseStat(StatType.MaxHealth, Stats._Arkhalis_HP);
            statsUIController.SetBaseStat(StatType.AttackDamage, Stats._Arkhalis_Melee_Damage);
            statsUIController.SetBaseStat(StatType.MoveSpeed, Stats._Arkhalis_Speed);
        }
        else if (_IsAriamisActive)
        {
            statsUIController.SetBaseStat(StatType.MaxHealth, Stats._Ariamis_HP);
            statsUIController.SetBaseStat(StatType.AttackDamage, Stats._Ariamis_Melee_Damage);
            statsUIController.SetBaseStat(StatType.MoveSpeed, Stats.Ariamis_Speed);
        }
    }
}