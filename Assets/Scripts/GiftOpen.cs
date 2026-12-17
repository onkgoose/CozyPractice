using UnityEngine;

public class GiftOpen : MonoBehaviour
{
    [Header("object to spawn")]
    [SerializeField] private GameObject objectToSpawn;

    [Header("spawn point")]
    [SerializeField] private Transform spawnPoint;

    private void OnMouseDown()
    {
        KillOneChild();
    }

    public void KillOneChild()
    {
        if (transform.childCount > 0)
        {
            Transform child = transform.GetChild(transform.childCount - 1);
            Destroy(child.gameObject);
            return;
        }
        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion rot = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        if (objectToSpawn != null)
            Instantiate(objectToSpawn, pos, rot);

        Destroy(gameObject);
    }
}