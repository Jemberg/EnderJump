using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clear : MonoBehaviour
{
    public string Name;

    private void OnGUI()
    {
        if (GUILayout.Button("Clear"))
        {
            var obj = GameObject.Find(Name);
            if (obj)
                Destroy(obj);
        }
    }
}
