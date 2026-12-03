using UnityEngine;

public class RaidState : ExploringStateBase
{
    public override void Enter(LegStateManager stateManager)
    {
        stateManager.NotifyRaidStarted();
        Debug.Log("uoooooooooooooooooooooooooooooooooooooooooo");
    }

    public override void Execute(LegStateManager stateManager)
    {
        // 時間を進めきったらフェーズを切り替える
        _dayCycleTimer += Time.deltaTime;
        if (_dayCycleTimer > stateManager.RaidTimerLimit)
        {
            stateManager.NextState(stateManager);
        }
    }

    public override void Exit(LegStateManager stateManager)
    {
        stateManager.NotifyRaidFinished();
        Debug.Log("Exit RaidState");
    }
}