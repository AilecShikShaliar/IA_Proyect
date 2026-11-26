using UnityEngine;

[System.Serializable]
public class RecoveringState : State
{
    public Vector2 recoverTimeInterval = new Vector2(2, 4);
    public Transform transform;
    public float recoveringSpeed = 200;
    public GameObject afterRecoverPrefabs;


    private float _recoveringEndTime;
    public override TransitionType OnUpdate()
    {
        return TransitionType.None;
    }
}
