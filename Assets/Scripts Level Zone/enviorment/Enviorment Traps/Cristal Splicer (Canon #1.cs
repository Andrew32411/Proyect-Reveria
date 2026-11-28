using UnityEngine;
using reveria_Stadistics_Structs;
using System.Collections;
public class CristalSplicer: MonoBehaviour
{
    [Header ("Proyectile Reference")]
    public StructureLibrary.Enviorment_Proyectiles Proyectiles;
    
    //Dependency
    private GameObject self; 
    private RaycastHit2D[] Raycast; 
    private Vector2 Raycast_HitVector; 
    [Header ("Layers")]
    public LayerMask enemy; public LayerMask player; public LayerMask ground;
    #region Unity Live Cicle 

    void Awake()
    {
        self = this.gameObject;

        if (!Proyectiles.Proyectile.GetComponent<Rigidbody2D>())
        {
            Proyectiles.Proyectile.AddComponent<Rigidbody2D>();
        }
    }
    #endregion

    #region Proyectile Mecanics
    private void Start_andExecute__Proyectile()
    {
//---------------------------------------------------------------------------------------------------------

        GameObject Proyectile_Clone; 
        Rigidbody2D proyectile_Rigy_Body; 
        float Dtime = Time.deltaTime;
//---------------------------------------------------------------------------------------------------------
        Raycast = Physics2D.RaycastAll(self.transform.position, self.transform.right,Proyectiles.Distance_Before_Proyectile_Destroy);
        //! <Si este array queda vacio todo el juego colapsa, avisados estan.

        foreach (var hits in Raycast)
        {
            if ( ((1 << hits.transform.gameObject.layer) & enemy.value) !=0 || ((1 << hits.transform.gameObject.layer) & player.value) !=0)
            {
                continue;
            } else if (((1 << hits.transform.gameObject.layer) & ground.value) == 0)
            {
                Raycast_HitVector = hits.transform.position;
                break;
            } else
            {
                continue;
            }
        }


//---------------------------------------------------------------------------------------------------------


    Proyectile_Clone = Instantiate(Proyectiles.Proyectile, self.transform.position,self.transform.rotation);
    proyectile_Rigy_Body = Proyectile_Clone.GetComponent<Rigidbody2D>();
//---------------------------------------------------------------------------------------------------------
    proyectile_Rigy_Body.linearVelocity = ( Raycast_HitVector - (Vector2)self.transform.position).normalized * Proyectiles.Proyectile_Speed;
    StartCoroutine(Start_Proyectile_Cooldown());
//---------------------------------------------------------------------------------------------------------
    }

    private IEnumerator Start_Proyectile_Cooldown()
    {
        yield return new WaitForSecondsRealtime(Proyectiles.cooldown_BetweenProyectiles);
    }
    #endregion 

}
