using System.Collections;
using UnityEngine;

public abstract class State<TEnum>
{
    public abstract TEnum StateType { get; }
    protected StateController<TEnum> stateController;

    // э IEnumeratorす砛秈磅︽单 (笆礶)
    protected virtual IEnumerator OnEnter()
    {
        yield break;
    }

    // э IEnumeratorす砛瞒秨磅︽单 (睭睲瞶)
    protected virtual IEnumerator OnExit()
    {
        yield break;
    }

    protected virtual void OnUpdate() { }
    //  State<TEnum> い
    public IEnumerator OnStateEnter(StateController<TEnum> controller)
    {
        this.stateController = controller;
        yield return OnEnter(); // 单 protected  OnEnter 禲Ч
    }

    public IEnumerator OnStateExit()
    {
        yield return OnExit(); // 单 protected  OnExit 禲Ч
    }

    public void OnStateUpdate()
    {
        OnUpdate();
    }
}