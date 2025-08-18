using UnityEngine;

public class FinishPortal : MonoBehaviour
{
    private Objective objective;
    private SpriteRenderer portal;

    private void Awake()
    {
        objective = FindFirstObjectByType<Objective>();
        portal = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (objective.isFinished)
        {
            portal.color = new Color(0, 1, 1, 1);
        }


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && objective.isFinished)
            FindFirstObjectByType<UIManager>().Finished();
    }
}
