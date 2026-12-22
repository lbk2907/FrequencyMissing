using System.Collections.Generic;
using UnityEngine;

public class CodeNodeTargetManager : MonoBehaviour
{
    private Dictionary<string, CodeNodeTarget> codeNodeDictionary = new Dictionary<string, CodeNodeTarget>();
    public static CodeNodeTargetManager instance;

    // 0xce3d70
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        foreach (CodeNodeTarget target in GetComponentsInChildren<CodeNodeTarget>(false))
        {
            codeNodeDictionary.Add(target.gameObject.name, target);
        }
    }

    // 0xce3f10
    private void OnDestroy()
    {
        if (instance != this)
        {
            return;
        }
        instance = null;
    }

    // 0xcdadd4
    public Coroutine Play(string target, string function)
    {
        string key = function + target;
        if (codeNodeDictionary.ContainsKey(key))
        {
            return codeNodeDictionary[key].Play();
        }
        return null;
    }
}
