using UnityEngine;

public class CameraScript : MonoBehaviour
{
	[SerializeField] Transform topLeftBound;
	[SerializeField] Transform bottomRightBound;
	[SerializeField] private Player player;
	[SerializeField] private float xDistance;
	[SerializeField] private float yDistance;
	[SerializeField] private float zDistance;
	[SerializeField] private GameInput gameInput;
	[SerializeField] private float cameraAttraction = .1f;
	[SerializeField] private float mouseLerpDistance = 2f;
	[SerializeField] private float followSpeed = 10f;
	[SerializeField] private float lockCameraDistance;
	[SerializeField] private float downDirectionScalar = 1.4f;
	private Vector3 offset = Vector3.zero;
	private bool snapCamera = false;
	private bool camLocked = false;

	public void OnDrawGizmos()
	{
		if (topLeftBound == null || bottomRightBound == null) return;

		float z = topLeftBound.position.z;
		Vector3 topLeft = new Vector3(topLeftBound.position.x, topLeftBound.position.y, z);
		Vector3 topRight = new Vector3(bottomRightBound.position.x, topLeftBound.position.y, z);
		Vector3 bottomRight = new Vector3(bottomRightBound.position.x, bottomRightBound.position.y, z);
		Vector3 bottomLeft = new Vector3(topLeftBound.position.x, bottomRightBound.position.y, z);

		Gizmos.color = Color.green;
		Gizmos.DrawLine(topLeft, topRight);
		Gizmos.DrawLine(topRight, bottomRight);
		Gizmos.DrawLine(bottomRight, bottomLeft);
		Gizmos.DrawLine(bottomLeft, topLeft);
	}

	private void LateUpdate()
	{
		if (camLocked == true) return;

		Vector3 camPos = player.transform.position + new Vector3(xDistance, yDistance, zDistance);

		Vector3 mouseCoords = gameInput.GetMouseWorldPosition();
		Vector3 mouseDirection = mouseCoords - player.transform.position;

		if (mouseDirection.magnitude < lockCameraDistance)
		{
			offset = Vector3.zero;
		}
		else
		{
			offset = Vector3.ClampMagnitude(mouseDirection * cameraAttraction, mouseLerpDistance);
		}

		if (mouseDirection.z < 0)
		{
			Vector3 downScale = new Vector3(1, downDirectionScalar, 1);
			offset.Scale(downScale);
		}

		Vector3 target = camPos + offset;

		if (snapCamera)
		{
			transform.position = target;
			snapCamera = false;
		}
		else
		{
			transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * followSpeed);
		}
		float x = Mathf.Clamp(transform.position.x, topLeftBound.position.x + Camera.main.orthographicSize * Camera.main.aspect, bottomRightBound.position.x - Camera.main.orthographicSize * Camera.main.aspect);
		float y = Mathf.Clamp(transform.position.y, bottomRightBound.position.y + Camera.main.orthographicSize, topLeftBound.position.y - Camera.main.orthographicSize);
		transform.position = new Vector3(x, y, transform.position.z);
	}

	public void SetCameraPosition(Vector3 targetPos)
	{
		snapCamera = true;
		transform.position = targetPos + offset + new Vector3(xDistance, yDistance, zDistance);
	}

	public bool GetCamLocked()
	{
		return camLocked;
	}

	public void SetCamLocked(bool newVal)
	{
		camLocked = newVal;
	}

}