using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public float slowDamage = 30;
    public Vector3 Spread = Vector3.zero;
    public int currentAmo = 0;
    [SerializeField] private int maxAno = 10;
    
    

    private void Start()
    {
        currentAmo = maxAno;
    }

    public void ShootTarget(Transform target)
    {
        if (currentAmo <= 0)
        {
            return;
        }
        currentAmo--;

        Vector3 _dirToTarget = target.position - transform.position;
        //lanzar al objetivo
        if(Physics.Raycast(transform.position, _dirToTarget, out RaycastHit hit))
        {
            Debug.Log("$Le he dado a {hit.collider}");
        }
        Debug.DrawRay(transform.position, _dirToTarget, Color.peachPuff, 1);
    }

    public void Reload()
    { 
        currentAmo = maxAno; 
    }
}
