using UnityEngine;

public class Door : MonoBehaviour
{
	public Vector3 openPosition;
	public float openSpeed = 2f;

	private Vector3 closedPosition;
	private bool isOpen = false;

	void Start()
	{
		closedPosition = transform.position;
	}

	void Update()
	{
		if (isOpen)
		{
			transform.position = Vector3.Lerp(
				transform.position,
				openPosition,
				Time.deltaTime * openSpeed
			);
		}
	}

	public void OpenDoor()
	{
		isOpen = true;
	}
}
