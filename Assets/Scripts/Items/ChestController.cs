using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
public class ChestController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        StartCoroutine(InitializeChest());
    }
    IEnumerator InitializeChest()
    {
        yield return new WaitForSeconds(0.5f);
        transform.position = new Vector3(transform.position.x, 1f, transform.position.z);
        transform.rotation = Quaternion.Euler(-90, 0, 0);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Open the chest and give rewards
            other.GetComponent<PlayerController>()?.ChestCollect();
            gameObject.SetActive(false);
            GameController.GetInstance().LevelCompleted();
        }
    }
}
