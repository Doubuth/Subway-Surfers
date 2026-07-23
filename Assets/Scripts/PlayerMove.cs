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

   public float gravity=-9.8f;
   public float jumpHeight=2f;
   public float jumpSpeed;

   public float slideTime=1f;
   float slideDurationTime;
   public bool isSliding=false;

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

    public void Jump(InputType inputType,CharacterController controller)
    {
        if(inputType==InputType.Jump)
        {
            if(controller.isGrounded)
            {
                jumpSpeed=Mathf.Sqrt(-2f*gravity*jumpHeight);
            }
        }
    }

    public void UseGravity(CharacterController controller)
    {
        if(controller.isGrounded && jumpSpeed<0)
        {
            jumpSpeed=-1f;
        }
        jumpSpeed=jumpSpeed+gravity*Time.deltaTime;
    }

    public void Slide(InputType inputType,CharacterController controller)
    {
        
        if(inputType==InputType.Slide)
        {
            if(!isSliding && controller.isGrounded)
            {
                StartSlide(controller);
            }
            if(!isSliding&&!controller.isGrounded)
            {
               jumpSpeed=Mathf.Min(-20f,jumpSpeed);
            }
        }
        
        
       
    }
    public void StartSlide(CharacterController controller)
    {
        slideDurationTime=slideTime; 
        isSliding=true;
        controller.height=1f;
        controller.center=new Vector3(0,-0.5f,0);
       
    }
    public void UpdateSlide(CharacterController controller)
    {
         
        if (isSliding)
        {
            slideDurationTime=Mathf.Clamp(slideDurationTime-Time.deltaTime,0,1f);
           
            if(slideDurationTime==0)
            {
                StopSlide(controller);
            }
        }
        
    }

    public void StopSlide(CharacterController controller)
    {
        isSliding=false;
        controller.height=2f;
        controller.center=new Vector3(0,0,0);
    }

    public void Move(CharacterController controller)
    {
    
        IncreaseForwardSpeed();

        int targetPosition=targetLane*laneDistance;
        float moveX=Mathf.MoveTowards(transform.position.x,targetPosition,changeLaneSpeed*Time.deltaTime);

        UseGravity(controller);
        UpdateSlide(controller);

        controller.Move(new Vector3(moveX-transform.position.x,jumpSpeed*Time.deltaTime,forwardSpeed*Time.deltaTime));
        
    }
    
        
    

}