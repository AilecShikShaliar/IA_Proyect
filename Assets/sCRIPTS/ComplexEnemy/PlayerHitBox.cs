using UnityEngine;

public class PlayerHitBox : MonoBehaviour
{
    private SimplePlayer sp;

    private void Start()
    {
        sp = GetComponent<SimplePlayer>();

    }

    private void OnTriggerEnter(Collider other)
    {
       
        //Si detecta a un enemigo complejo, intenta hacerle daño
        if(other.TryGetComponent(out ComplexEnemy enemy))
        {
            //si el enemigo esta bloqueando detecta si le ataca por la espalda o no
            if(enemy.state == EnemyState.Blocking)
            {
                Vector3 dirFromEnemy = transform.position - enemy.transform.position;
                if(Vector3.Dot(dirFromEnemy.normalized, enemy.transform.forward) > 0)
                {
                    sp.GetBlocked();
                }
            }
        }
    }
}
