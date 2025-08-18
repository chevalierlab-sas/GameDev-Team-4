//ini kayanya gk kepake
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Transform respawnPoint;
    private Health playerHealth;
    private UIManager uiManager;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();
        uiManager = Object.FindFirstObjectByType<UIManager>();
    }

    public void GetRespawn()
    {
        uiManager.GameOver(); // Show game over screen when player dies
        //transform.position = respawnPoint.position; //move player to respawn point
        //playerHealth.Respawned(); //reset player animation and restore health
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "RespawnPoint")
        {
            respawnPoint = collision.transform; //set respawn point to the one that player entered
            collision.GetComponent<Collider2D>().enabled = false; //deactivate checkpoint collider so player can't respawn at the same point again
        }
    }
}
