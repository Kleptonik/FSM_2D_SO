using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public StateSO currentState; // State yang sedang aktif
    public Transform player;     // Target (Player)

    public float speed = 2f;
    public float chaseRange = 3f;
    public float attackRange = 1f;

    void Start()
    {
        if (currentState != null)
            currentState.Enter(this);
    }

    void Update()
    {
        if (currentState != null)
        {
            // Menjalankan aksi dari state yang sedang aktif
            currentState.Execute(this);
        }
    }

    // Fungsi untuk berpindah state
    public void ChangeState(StateSO newState)
    {
        if (currentState != null)
            currentState.Exit(this);

        currentState = newState;

        if (currentState != null)
            currentState.Enter(this);
    }

    // Fungsi untuk menghitung jarak ke player
    public float DistanceToPlayer()
    {
        if (player == null) return Mathf.Infinity;
        return Vector2.Distance(transform.position, player.position);
    }
}
