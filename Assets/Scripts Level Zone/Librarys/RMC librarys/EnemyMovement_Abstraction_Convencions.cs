using UnityEngine; 
using System;
using C_Reveria.TagsLibrary;
using System.Collections;
//Credits To: Uriel Gomez madriz And Proyect Reveria Github Tools
public abstract class Enemy_Movement_BaseBahivior : MonoBehaviour, Reveria_Contract_Broker
{
    #region Variables

    [Header ("Referenicas")]
    [SerializeField] protected RMC_RenderLibrary Render_Libray;
    [SerializeField] protected GameObject arkhalis_player;
    [SerializeField] protected GameObject ariamis_player;

    //Si alguna estadistica no esta aca probablemente esta en enemy Stats
    [SerializeField] protected EnemyStats Enemy_Stats; 
    [SerializeField] protected Collider2D bodyCollider;
    [SerializeField] protected Collider2D FeetCollider; 
    [SerializeField] protected GameObject Enemy; 
    [SerializeField] protected Rigidbody2D Enemy_Rickbody; 
    [Header ("Posicion")]
    [Range(0f, 1f)] public float Enemy_MoveThreshold = 0.25f; 
    public bool _RigthView;
    protected Vector2 Enemy_Position; 
    protected Vector2 EnemyGravity; 
    [SerializeField] protected LayerMask floor; 
    [SerializeField,Range (0.1f,0.6f)] protected float EnemyTimeMoving = 0.1f; //cuantas unidades debe seguir antes de girarse
    [SerializeField] protected float WallCheckDistance = 0.1f; 

    protected float HorizontalSpeed = 0f; 
    protected float VerticalVelocity = 0f;

    protected float aceleration; 
    protected float _edgedetection;
    protected float _velocity;

    //Si el enemigo esta en el piso o no.
    protected bool _Istouchingthefloor;

    // Variables de estado de IA compartidas con el script de ataque
    [HideInInspector] public Transform CurrentTarget;
    [HideInInspector] public bool IsAttacking;

    #endregion

    #region Unity Update

    protected virtual void Awake()
    {
        //DO NOT PUT THIS ON FIXED UPDATE
        UpdateData();
        if (Render_Libray != null) 
        Render_Libray.AddToList(Enemy);
    }

    protected virtual void UpdateData()
    {
        //DO NOT PUT THIS ON FIXED UPDATE
        Enemy_Position = Enemy.transform.position; 
        HPStatus_Enemy = Enemy_Stats.T_U_P_C.EnemyHP; 
        aceleration = Enemy_Stats.T_U_P_C.Enemy_Aceleration;
        _edgedetection = Enemy_Stats.T_U_P_C.Enemy_LedgeCheckoofset;
        _velocity = Enemy_Stats.T_U_P_C.Enemy_Speed;
    }

    protected virtual void FixedUpdate()
    {
        overload_MovementFunction();
    }

    #endregion

    #region Movement

    public float HPStatus_Enemy;
    protected virtual void overload_MovementFunction()
    {
        // Si está ejecutando un ataque, detener el avance horizontal
        if (IsAttacking)
        {
            Enemy_Rickbody.linearVelocity = new Vector2(0f, Enemy_Rickbody.linearVelocity.y);
            return;
        }

        // Si hay un jugador detectado, orientar al enemigo hacia él
        if (CurrentTarget != null)
        {
            float dirToPlayer = CurrentTarget.position.x - Enemy.transform.position.x;
            if (dirToPlayer > 0.1f && !_RigthView) Overload_turn(true);
            else if (dirToPlayer < -0.1f && _RigthView) Overload_turn(false);
        }

        float Direction = _RigthView ? 1f : -1f;
        VerticalVelocity = Enemy_Rickbody.linearVelocity.y;

        //feetcolider
        Bounds feet = FeetCollider.bounds;
        Vector2 FootOrigin = new Vector2(feet.center.x, feet.min.y + 0.05f);

        RaycastHit2D hit = Physics2D.Raycast(FootOrigin, Vector2.down, 0.2f, floor);
        _Istouchingthefloor = hit.collider != null; 

        if (_Istouchingthefloor)
        {
            //Estos son cajas de Raycast, esot significa que el Collider en si dependede ellas para detectar cosas
            Vector2 FrontFoot = new Vector2(feet.center.x + Direction * (feet.extents.x + _edgedetection), feet.min.y + 0.05f);
            RaycastHit2D LedgeHit = Physics2D.Raycast(FrontFoot, Vector2.down, 0.2f, floor);

            Vector2 FrontBody = new Vector2(bodyCollider.bounds.center.x + Direction * bodyCollider.bounds.extents.x, bodyCollider.bounds.center.y);
            RaycastHit2D WallHit = Physics2D.Raycast(FrontBody, Vector2.right * Direction, WallCheckDistance, floor);

            if (LedgeHit.collider == null || WallHit.collider != null)
            {
                HorizontalSpeed = 0f;
                Enemy_Rickbody.linearVelocity = new Vector2(0f, VerticalVelocity);
                
                // Solo darse la vuelta si está patrullando (sin objetivo); si persigue, se detiene en el borde
                if (CurrentTarget == null)
                {
                    Overload_turn(!_RigthView);
                }
                return;
            }

            //Esta formula es casi unviersal entre enemigos (se acelera ligeramente si persigue)
            float targetVelocity = CurrentTarget != null ? _velocity * 1.2f : _velocity;
            HorizontalSpeed = Mathf.Lerp(HorizontalSpeed, targetVelocity, aceleration * Time.fixedDeltaTime);
        }
        else
        {
            HorizontalSpeed = 0; 
        }

        Enemy_Rickbody.linearVelocity = new Vector2(HorizontalSpeed * Direction, VerticalVelocity);
    }

    protected virtual void Overload_turn(bool T)
    {
        if (_RigthView == T) return;

        _RigthView = T; 

        if (T)
        {
            Enemy.transform.Rotate(0f, 180f, 0f); 
        } 
        else         
        {
            Enemy.transform.Rotate(0f, -180f, 0f); 
        }
    }

    #endregion

    #region  Contracts & convencions

    public void _EnemyReciveDamage_Contract(float Damage)
    {
        HPStatus_Enemy -= Damage;

        if (HPStatus_Enemy <= 0)
        {
            if (Render_Libray != null) Render_Libray.RemmoveToList(Enemy);
            Destroy(this.gameObject);
        }
    }

    #endregion
}

#region Attack script
public abstract class Enemy_AtackDetection : MonoBehaviour 
{
    [Header ("Referencias")]
    [SerializeField] protected Enemy_Movement_BaseBahivior MovementController;
    [SerializeField] protected PlayerManager PManager;
    [SerializeField] protected Collider2D EnemyAttackRange; 
    [SerializeField] protected Collider2D bodyCollider;
    [SerializeField] protected EnemyStats Enemy_Stats; 
    [SerializeField] protected GameObject enemy;
    [SerializeField] protected GameObject Proyectile; 
    [SerializeField] protected Transform FirePoint;
    [SerializeField] protected Transform MeleeHitPoint;

    [Header ("Capas y Deteccion")]
    [SerializeField] protected LayerMask player;
    [SerializeField] protected LayerMask Ground;
    [SerializeField] protected LayerMask ArkhalisLayer;
    [SerializeField] protected LayerMask AriamisLayer; 
    [Range (1f,5f), SerializeField] protected float EnemyMaxDistanceDetection;

    [Header ("Combate Rango y Melee")]
    [Range(1f,10f), SerializeField] protected float Proyectilspeed = 6f; 
    [SerializeField] protected float MeleeRange = 1.2f;
    [SerializeField] protected float MeleeDamage = 10f;
    [SerializeField] protected float MeleeWindupTime = 0.25f;

    protected Collider2D[] AttackCast; 
    protected Transform detectedPlayer;
    protected float radius;
    protected Vector2 playerposition; 

    //referencias
    protected bool _IsAlrearyAttack; 
    protected float _TimeBetweenProyectiles; 
    protected Rigidbody2D proyectile;

    #region unity update

    protected virtual void Awake()
    {
        UpdateValue();
        if (MovementController == null) MovementController = GetComponent<Enemy_Movement_BaseBahivior>();
    }

    protected virtual void FixedUpdate()
    {
        virtual_DetectPlayerOnRay();
    }

    #endregion

    #region  attack and update

    void UpdateValue()
    {
        radius = Enemy_Stats.T_U_P_C.EnemyDetectionRange;
        _TimeBetweenProyectiles = Enemy_Stats.T_U_P_C.TimeBetweenAttacks;
    }

    protected virtual void virtual_DetectPlayerOnRay()
    {   
        detectedPlayer = null;
        playerposition = Vector2.zero;

        // Detecta todos los jugadores dentro del radio de visión
        AttackCast = Physics2D.OverlapCircleAll(enemy.transform.position, radius, player);
        System.Array.Sort(AttackCast, (start, finish) => 
            Vector2.Distance(enemy.transform.position, start.transform.position)
            .CompareTo(Vector2.Distance(enemy.transform.position, finish.transform.position)));

        foreach (Collider2D hit in AttackCast)
        {
            if (!hit.CompareTag(System_Tags.PlayerTag)) continue;

            // Comprobación correcta de LayerMask con desplazamiento de bits
            int hitLayerMask = 1 << hit.gameObject.layer;
            bool isArkhalisValid = (hitLayerMask & ArkhalisLayer.value) != 0 && PManager._IsArkhalisActive;
            bool isAriamisValid = (hitLayerMask & AriamisLayer.value) != 0 && PManager._IsAriamisActive;

            if (!isArkhalisValid && !isAriamisValid) continue;

            // Verificar que no haya una pared/suelo bloqueando la vista hacia el jugador
            RaycastHit2D wallCheck = Physics2D.Linecast(bodyCollider.bounds.center, hit.bounds.center, Ground);
            if (wallCheck.collider != null) continue;

            playerposition = hit.transform.position;
            detectedPlayer = hit.transform;
            break;
        }

        // Pasar el objetivo detectado al script de movimiento para que lo persiga
        if (MovementController != null)
        {
            MovementController.CurrentTarget = detectedPlayer;
        }

        if (detectedPlayer == null || _IsAlrearyAttack) return;

        float distanceToPlayer = Vector2.Distance(enemy.transform.position, playerposition);

        // Decidir tipo de ataque según Enemy_Type
        if (Enemy_Stats.T_U_P_C.Enemy_Type == reveria_Stadistics_Structs.StructureLibrary.Enemy_Type.Range_Enemy)
        {
            StartCoroutine(ProyectileAttackRoutine());
        }
        else if (distanceToPlayer <= MeleeRange)
        {
            StartCoroutine(MeleeAttackRoutine());
        }
    }
         protected virtual void ProyectileAtack()
        {
        Vector3 spawnPos = FirePoint != null ? FirePoint.position : bodyCollider.bounds.center;
        Vector2 Direction = (playerposition - (Vector2)spawnPos).normalized;

        GameObject spawnedProyectile = Instantiate(Proyectile, spawnPos, Quaternion.identity);
        proyectile = spawnedProyectile.GetComponent<Rigidbody2D>();

        if (proyectile == null)
        {
            proyectile = spawnedProyectile.AddComponent<Rigidbody2D>();
        }

        proyectile.gravityScale = 0f;
        proyectile.linearVelocity = Direction * Proyectilspeed;
    }

            protected virtual IEnumerator ProyectileAttackRoutine()
            {
                _IsAlrearyAttack = true;
                if (MovementController != null) MovementController.IsAttacking = true;
                ProyectileAtack();
                yield return new WaitForSeconds(0.25f);
                if (MovementController != null) MovementController.IsAttacking = false;
                yield return new WaitForSeconds(_TimeBetweenProyectiles);
                _IsAlrearyAttack = false;
            }
            protected virtual IEnumerator MeleeAttackRoutine()
            {
                _IsAlrearyAttack = true;
                if (MovementController != null) MovementController.IsAttacking = true;
                // Anticipación del golpe cuerpo a cuerpo
                yield return new WaitForSeconds(MeleeWindupTime);
                Vector2 hitOrigin = MeleeHitPoint != null ? (Vector2)MeleeHitPoint.position : (Vector2)bodyCollider.bounds.center;
                Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(hitOrigin, MeleeRange, player);
                foreach (Collider2D playerCol in hitPlayers)
                {
                if (playerCol.CompareTag(System_Tags.PlayerTag))
                {
                if (playerCol.TryGetComponent<Player_Universal_Convencions>(out var playerContract))
                {
                    playerContract._PlayerReciveDamage_Contract(MeleeDamage);
                }
                else if (PManager != null)
                {
                    PManager.ApplyDamageAndTriggerIframes(MeleeDamage);
                }
                break;
                }
                }
             yield return new WaitForSeconds(0.2f);
             if (MovementController != null) MovementController.IsAttacking = false;
             yield return new WaitForSeconds(_TimeBetweenProyectiles);
            _IsAlrearyAttack = false;
            
            }

        
         protected virtual IEnumerator TimeBetweenproyectiles(float TimeBeetweenShots)
                {
                _IsAlrearyAttack = true;
                yield return new WaitForSeconds(TimeBeetweenShots);
                _IsAlrearyAttack = false;
                }
        protected virtual void OnDrawGizmosSelected()
        {
            if (enemy != null)
             {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(enemy.transform.position, radius);
        }
                 Gizmos.color = Color.red;
                 Vector3 meleePos = MeleeHitPoint != null ? MeleeHitPoint.position : transform.position;
                 Gizmos.DrawWireSphere(meleePos, MeleeRange);
        }
        #endregion
        }
        #endregion
