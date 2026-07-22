using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayerInput;

public class PCInput :IPlayerInput
{
    public InputType CurrentInputType
    {
        get
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                return InputType.Jump;
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                return InputType.ChangeLeft;
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                return InputType.ChangeRight;
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                return InputType.Slide;
            }
            else
            {
               return InputType.None;
            }
        }
    }
       

    
    
}
