using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

public class Platform : MonoBehaviour
{
    public static event Action<Platform> onPlatformClicked;
    [SerializeField] private LayerMask platformLayerMask;
    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D raycastHit = Physics2D.Raycast(worldPoint, Vector2.zero, Mathf.Infinity, platformLayerMask);

            if (raycastHit.collider != null)
            {
                Platform platform = raycastHit.collider.GetComponent<Platform>();
                if (platform != null)
                {
                    onPlatformClicked?.Invoke(platform);
                }
            }
        }
    }
}
