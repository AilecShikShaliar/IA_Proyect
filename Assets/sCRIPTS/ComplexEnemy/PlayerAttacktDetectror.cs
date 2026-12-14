using System.Collections;
using UnityEngine;

public class PlayerAttacktDetectror : MonoBehaviour
{
    [SerializeField] private Vector3 originOfftarget;
    [SerializeField] private Vector3 detectorSize = Vector3.one;
    [SerializeField] private LayerMask detectionLayers;
    //caunto tiempo queda deshabilitado el detector cuando be un ataque
    [SerializeField] private float detectionCooldown = 1;
    private bool canDectect = true;

    private void OnDrawGizmos()
    {
        //C====3
        Gizmos.color = Color.tomato;
        Gizmos.DrawWireCube(transform.position + 
            transform.TransformDirection(originOfftarget), 
            detectorSize);
    }

    //Como se va a usar desde otros scripts, devuelve TRUE si detecta ataque 
    public bool Detect()
    {
        //Si no puede detectar, siempre devuelve FALSE
        if(canDectect == false)
        {
            return false;
        }
        Collider[] colliders = Physics.OverlapBox(transform.position +
            transform.TransformDirection(originOfftarget),
            detectorSize *.5f, transform.rotation,
            detectionLayers);
        if(colliders.Length > 0)
        {
            canDectect = false;
            StartCoroutine(EnableDetectionCrt());
            return true;
        }
        return false;
    }

    IEnumerator EnableDetectionCrt()
    {
        yield return new WaitForSeconds(detectionCooldown);
        canDectect = true;
    }

}
