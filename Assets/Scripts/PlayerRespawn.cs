using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform respawnPoint;

    public void Respawn()
    {
        CharacterController cc =
            GetComponent<CharacterController>();

        cc.enabled = false;

        transform.position = respawnPoint.position;

        cc.enabled = true;
    }
}