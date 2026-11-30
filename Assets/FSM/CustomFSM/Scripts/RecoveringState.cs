using UnityEngine;

[System.Serializable]
public class RecoveringState : State
{
    public Vector2 recoverTimeInterval = new Vector2(2, 4);
    public Transform transform;
    public float recoveringSpeed = 200;
    public GameObject afterRecoverPrefabs;
    public EnemyShoot shoot;


    private float _recoveringEndTime;

    public override void OnEnter()
    {
        //Iniciar el timer con un tiempo random
        _recoveringEndTime = Time.time + Random.Range(recoverTimeInterval.x, recoverTimeInterval.y);
    }


    public override TransitionType OnUpdate()
    {
        if(Time.time >= _recoveringEndTime)
        {

            //Towa es un maricón de mierda JAAJJAJJAJAJ xdddddddddd
            //Crea un Objeto (el bocadillo) de recuperación (yo cuando se cae el bocadillo)
            GameObject.Instantiate(afterRecoverPrefabs,
                transform.position - Vector3.up,
                transform.rotation);
            //Pene
            //Terminar con una transición de tiempo finalizado
            return TransitionType.Timeout;

        }
        //Pov: towa se come el bocadillo que se le cae a Rei
        // JAJJAJAJJA
        transform.Rotate(0, recoveringSpeed + Time.deltaTime, 0);

        return TransitionType.None;
    }
    public override void OnExit()
    {
        //recarga munición
        shoot.Reload();
    }
}

