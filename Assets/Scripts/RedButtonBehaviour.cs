using UnityEngine;

public class RedButtonBehaviour : MonoBehaviour
{
	public Door door;

	private bool playerInRange = false;
	private bool used = false;

	void Update()
	{
		if (playerInRange && !used && Input.GetKeyDown(KeyCode.E))
		{
			used = true;
			door.OpenDoor();
			Debug.Log("Button pressed, door opening");
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			playerInRange = true;
			Debug.Log("Player entered button range");
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			playerInRange = false;
			Debug.Log("Player left button range");
		}
	}
}

