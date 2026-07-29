using UnityEngine;
public class TrainMovement:MonoBehaviour
{
    public float forwardSpeed=10f;
    public Vector3 moveDirection=new Vector3(0,0,-1);

    void Update()
    {
        TrainMove();
    }
   public void TrainMove()
    {
        transform.position=transform.position+moveDirection*forwardSpeed*Time.deltaTime;
    }
}