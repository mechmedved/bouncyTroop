using UnityEngine;
using UnityEngine.Serialization;

namespace Code.GamePlay.EnemyMovement
{
    public class EnemyController : MonoBehaviour
    {
        public float moveSpeed = 5f;
        private Rigidbody enemyRigidbody;
        private GameObject player;
        private Vector3 lookDirection;

        private void Awake()
        {
            enemyRigidbody = GetComponent<Rigidbody>();
            player = GameObject.FindGameObjectWithTag("Player");
            if(player == null) Debug.LogError("Player not found");
            
            enemyRigidbody.constraints |= RigidbodyConstraints.FreezePositionY;
        }

        private void Update()
        {
            lookDirection = (player.transform.position - transform.position).normalized;
            //enemyRigidbody.AddForce(lookDirection * moveSpeed, ForceMode.Force);
        }
    }
}