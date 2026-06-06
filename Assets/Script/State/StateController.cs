using System.Collections; // 必須引用
using UnityEngine;

public abstract class StateController<TEnum> : MonoBehaviour
{
    private State<TEnum> currentState;

    public TEnum CurrentStateEnum => currentState != null ? currentState.StateType : default;


    protected virtual void Start() { }

    protected virtual void Update()
    {
        currentState?.OnStateUpdate();
    }

    public bool IsCurrentState(State<TEnum> state)
    {
        return currentState == state;
    }

    public bool IsCurrentState(TEnum enumType)
    {
        return currentState != null && currentState.StateType.Equals(enumType);
    }

    // [修改] ChangeState 改為啟動協程，而不是直接執行
    public virtual void ChangeState(State<TEnum> newState)
    {
        StartCoroutine(ChangeStateRoutine(newState));
    }

    private IEnumerator ChangeStateRoutine(State<TEnum> newState)
    {
        if (currentState != null)
        {
            yield return currentState.OnStateExit();
        }

        currentState = newState;

        if (currentState != null)
        {
            yield return currentState.OnStateEnter(this);
        }

    }
}

