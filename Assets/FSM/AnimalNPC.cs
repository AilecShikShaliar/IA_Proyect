using UnityEngine;
using UnityEngine.AI;

public class AnimalNPC : MonoBehaviour
{
    //Rango de tiempo que duera el Idle (aleatorio)
    public Vector2 idleTimerRange = new Vector2(3, 5);

    public NavMeshAgent agent;

    public float moveDistance;

    //Tiempo de necesidades (aleatorio)
    public Vector2 poopingTimerRange = new Vector2(6, 8);
    //Rango de detectar peligro
    public float detectionRange = 4;
    //Capa de obj peligrosos
    public LayerMask dangerLayers;
    
    //Distancia a la que huye
    public float runAwayDistance = 6;
    //Angulo con el que modificará la dirección de huir aleatoriamente 
    [Range(0, 110)]
    public float runAwayAngle = 90;
    



    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

    }

    //Calcula una posición aleatoria dentro del NavMesh
    public Vector3 GetRandomPosition()
    {
        //Generar una posición aleatoria en basa a la distancia de movimiento
        Vector3 position = new Vector3(Random.Range(-moveDistance, moveDistance), 0, Random.Range(-moveDistance, moveDistance));

        //Hay que sumarle la posición del objeto o si no sera siempre respecto al origen del mundo (0,0,0)
        position += transform.position;

        //Con esta función se puede comprabar si el punto está dentro de la NavMesh
        //El valor de MaxDistance siempre es el doble de la altura del agente
        if(NavMesh.SamplePosition(position, out NavMeshHit hit, agent.height * 2, NavMesh.AllAreas))
        {
            //Devuelve una posición válida dentro del NavMesh
            return hit.position;
        }

        return Vector3.zero;
    }

    public Transform DetectDanger()
    {
        //guardar todos los colliders detectados en el overlaps
        Collider[] detectedObjs = Physics.OverlapSphere(transform.position, detectionRange, dangerLayers);
        if(detectedObjs.Length>0)
        {
            //Devuelve el primer objeto que haya dectectado, sea eñ que sea
            return detectedObjs[0].transform;
        }
        //Si no detecta nada, devuelve NULL
        return null;
    }

    private void OnDrawGizmos()
    {
        //Rango de movimiento
        Gizmos.color = Color.cornflowerBlue;
        Gizmos.DrawWireSphere(transform.position, moveDistance);
        //Rango de detención de obj peligrosos
        Gizmos.color = Color.rebeccaPurple;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    
    }
}
