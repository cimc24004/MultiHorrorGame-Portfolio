using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
public class DestroyEvent : MonoBehaviour
{
    public bool OnStart;
    public float OnStartDestroyTime;
    private void Start()
    {
        if (OnStart)
        {
            DODestroy(OnStartDestroyTime);
        }
    }
    //UnityEventから実行したい為にこの関数は存在する。
    public void DODestroy(float WaitTime)
    {
        Destroy(this.gameObject, WaitTime);
    }
}
