using System.Collections.Generic;
using UnityEngine;

public class HiddenObjects : MonoBehaviour
{
    private Dictionary<Transform, Vector3> formerPositions = new();
    private Dictionary<Transform, Transform> formerParents = new();

    public static HiddenObjects Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void Hide(Transform obj)
    {
        if (!IsHidden(obj))
        {
            formerPositions.Add(obj, obj.localPosition);
            formerParents.Add(obj, obj.parent);
            obj.SetParent(transform, false);
        }
    }

    public void Show(Transform obj)
    {
        if (IsHidden(obj))
        {
            obj.SetParent(formerParents[obj], false);
            obj.localPosition = formerPositions[obj];
            formerParents.Remove(obj);
            formerPositions.Remove(obj);
        }
    }

    public bool IsHidden(Transform obj)
    {
        return formerParents.ContainsKey(obj);
    }
}
