using UnityEngine;

public class ObstacleSaw : DirectDamage
{
    [Header("Patroling")]
    [SerializeField] private float moveDistance;
    [SerializeField] private float speed;

    private Vector2 startPos;
    private float timeOffset;

    private void Awake()
    {
        startPos = transform.position;
        timeOffset = Time.time;
    }

    private void Update()
    {
        float sine = Mathf.Sin((Time.time - timeOffset) * speed);
        float XOffset = sine * moveDistance;
        transform.position = new Vector2(startPos.x + XOffset, transform.position.y);
    }
}