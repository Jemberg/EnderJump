using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleSelector : MonoBehaviour
{
    public enum Role
    {
        Defender,
        Thrower,
        None
    }

    public Role MyRole = Role.None;
    public Selectable ButtonDefender;
    public Selectable ButtonThrower;

    public void OnSelectThrower(EventArgs e)
    {
        if (MyRole == Role.None && !ButtonThrower.Selected)
        {
            // No one is thrower - we become thrower
            MyRole = Role.Thrower;
        }
        else if (MyRole == Role.Thrower)
        {
            // We are thrower already - we lose the role
            MyRole = Role.None;
        }
        else
        {
            // Other player is thrower - do nothing
            e.Cancel = true;
        }
    }

    public void OnSelectDefender(EventArgs e)
    {
        if (MyRole == Role.None && !ButtonDefender.Selected)
        {
            // No one is defender - we become thrower
            MyRole = Role.Defender;
        }
        else if (MyRole == Role.Defender)
        {
            // We are defender already - we lose the role
            MyRole = Role.None;
        }
        else
        {
            // Other player is defender - do nothing
            e.Cancel = true;
        }
    }
}
