using UnityEngine;
using PlayerInput;
public class PlayerMove:MonoBehaviour
{
   public InputType inputType;
   
   public int currentLane=0;
   public int targetLane=0;

   public int laneDistance=3;

   public float changeLaneSpeed=5f;
   public float forwardSpeed;
   public float baseForwardSpeed=10f;
   public float increaseSpeed=0.1f;
   public float maxForwardSpeed=20f;

   public void ChangeLane(InputType inputType)
    {
        if (inputType == InputType.ChangeLeft)
        {
            targetLane=Mathf.Clamp(targetLane-1,-1,1);
            
        }
        
        if (inputType == InputType.ChangeRight)
        {
            targetLane=Mathf.Clamp(targetLane+1,-1,1);
            
           
        }
    }
    public void IncreaseForwardSpeed()
    {
        forwardSpeed=Mathf.Clamp(forwardSpeed+increaseSpeed*Time.deltaTime,baseForwardSpeed,maxForwardSpeed);
    }

    public void Jump(InputType inputType)
    {
        if(inputType==InputType.Jump)
        {
            //Debug.Log("角色跳了");
        }
    }

    public void Move(CharacterController controller)
    {
    
        IncreaseForwardSpeed();
        int targetPosition=targetLane*laneDistance;
        float moveX=Mathf.MoveTowards(transform.position.x,targetPosition,changeLaneSpeed*Time.deltaTime);
        controller.Move(new Vector3(moveX-transform.position.x,0,forwardSpeed*Time.deltaTime));
    }
    
        
    

}