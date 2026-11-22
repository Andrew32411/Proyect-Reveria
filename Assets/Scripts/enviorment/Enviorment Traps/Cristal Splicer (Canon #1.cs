using UnityEngine;
using reveria_Stadistics_Structs;
using UnityEngine.UI;
public class CristalSplicer: MonoBehaviour
{
    [Header ("Proyectile Reference")]
    public StructureLibrary.Enviorment_Proyectiles Proyectiles;
    
    //Dependency
    private GameObject self; 
    private RaycastHit2D vectorDirection; 
    [Header ("Layers")]
    public LayerMask enemy; public LayerMask player;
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
    private void Proyectile_Movement()
    {
        GameObject Proyectile_Clone; 
        Rigidbody2D proyectile_Rigy_Body; 
        float Dtime = Time.deltaTime;
        vectorDirection = Physics2D.Raycast(self.transform.position, self.transform.forward,Proyectiles.Distance_Before_Proyectile_Destroy,enemy);
        Proyectile_Clone = Instantiate(Proyectiles.Proyectile, self.transform.position, self.transform.rotation);
        proyectile_Rigy_Body = Proyectile_Clone.GetComponent<Rigidbody2D>();

        proyectile_Rigy_Body.AddForce(vectorDirection.transform.position);
        
    }
    #endregion 

}
