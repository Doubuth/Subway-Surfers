using UnityEngine;
using PlayerInput;
public class PlayerController : MonoBehaviour
{
    private IPlayerInput playerInput;
    public PlayerMove playerMove;
    public CharacterController controller;
    void Start()
    {
        playerInput=new PCInput();
        playerMove=GetComponent<PlayerMove>();
        controller=GetComponent<CharacterController>();
       
    }
    void Update()
    {
        playerMove.ChangeLane(playerInput.CurrentInputType);
        playerMove.Jump(playerInput.CurrentInputType,controller);
        playerMove.Slide(playerInput.CurrentInputType,controller);


        playerMove.Move(controller);

        if (playerInput.CurrentInputType == InputType.Jump)
        {
            Debug.Log("角色跳了");
        }
        if (playerInput.CurrentInputType == InputType.Slide)
        {
            Debug.Log("角色滑了");
        }
        if (playerInput.CurrentInputType == InputType.ChangeLeft)
        {
            Debug.Log("角色向左换道");
        }
        if (playerInput.CurrentInputType == InputType.ChangeRight)
        {
            Debug.Log("角色向右换道");
        }
    }
}