using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Idle")]
public class IdleStateSO : StateSO
{
    public StateSO chaseState;

    public override void Enter(EnemyController enemy) { Debug.Log("Masuk: Idle"); }

    public override void Execute(EnemyController enemy)
    {
        // Jika jarak player lebih dekat dari jarak kejar, ubah ke state Chase
        if (enemy.DistanceToPlayer() < enemy.chaseRange)
        {
            enemy.ChangeState(chaseState);
        }
    }

    public override void Exit(EnemyController enemy) {}
}
