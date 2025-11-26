using System;
using UnityEngine;

[System.Serializable]
public class SerializableAction<T , T1>
{
    [SerializeField] private Component target;
    [SerializeField] private string methodName;
    [SerializeField] private T1 value;

    public Action<T> GetAction()
    {
        if (target == null || string.IsNullOrEmpty(methodName))
            return null;

        var method = target.GetType().GetMethod(methodName,
                       System.Reflection.BindingFlags.Instance |
                       System.Reflection.BindingFlags.Public |
                       System.Reflection.BindingFlags.NonPublic);

        if (method == null)
        {
            Debug.Log("Method not found");
            return null;
        }
        Debug.Log("Method found");
        return (T t) => method.Invoke(target, new object[] { t , value });
    }
}

