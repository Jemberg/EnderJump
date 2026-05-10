using UnityEngine;

public class EventArgs
{
    public EventArgs(Object sender)
    {
        Sender = sender;
    }

    public Object Sender { get; set; }
    public bool Cancel { get; set; }
}

