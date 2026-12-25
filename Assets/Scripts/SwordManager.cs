using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwordManager : MonoBehaviour
{
    private const int SwipeDamage = 5;

    [SerializeField] private Transform mouseTransform;
    [SerializeField] private CircleCollider2D hitbox;
    [SerializeField] private Camera worldCamera;

    private readonly HashSet<Enemy> enemiesOverlappingHitbox = new();
    private readonly HashSet<Enemy> enemiesOverlappingHitboxLastFrame = new();

    void OnEnable()
    {
        //if (mouseTransform != null)
        //    Cursor.visible = false;
    }

    void OnDisable()
    {
        if (mouseTransform != null)
        {
            Cursor.visible = true;
            mouseTransform.gameObject.SetActive(true);
        }

        enemiesOverlappingHitbox.Clear();
        enemiesOverlappingHitboxLastFrame.Clear();
    }

    void Update()
    {
        if (Mouse.current == null || !TryGetMouseWorldPosition(out Vector2 mouseWorldPosition))
            return;

        if (mouseTransform != null)
        {
            Vector3 mousePosition = mouseTransform.position;
            mouseTransform.position = new Vector3(
                mouseWorldPosition.x,
                mouseWorldPosition.y,
                mousePosition.z);
        }

        UpdateHitbox();
    }

    private bool TryGetMouseWorldPosition(out Vector2 worldPosition)
    {
        Camera cameraToUse = worldCamera != null ? worldCamera : Camera.main;
        if (cameraToUse == null)
        {
            worldPosition = default;
            return false;
        }

        Ray mouseRay = cameraToUse.ScreenPointToRay(Mouse.current.position.value);
        Plane worldPlane = new Plane(Vector3.forward, Vector3.zero);
        if (!worldPlane.Raycast(mouseRay, out float distance))
        {
            worldPosition = default;
            return false;
        }

        worldPosition = mouseRay.GetPoint(distance);
        return true;
    }

    private void UpdateHitbox()
    {
        enemiesOverlappingHitbox.Clear();
        if (hitbox == null || !hitbox.enabled)
        {
            enemiesOverlappingHitboxLastFrame.Clear();
            return;
        }

        Vector2 center = hitbox.transform.TransformPoint(hitbox.offset);
        Vector3 scale = hitbox.transform.lossyScale;
        float radius = hitbox.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius))
        {
            Enemy enemy = hit.GetComponentInParent<Enemy>();
            if (enemy == null || !enemiesOverlappingHitbox.Add(enemy))
                continue;

            if (!enemiesOverlappingHitboxLastFrame.Contains(enemy))
                enemy.Damage(SwipeDamage);
        }

        enemiesOverlappingHitboxLastFrame.Clear();
        foreach (Enemy enemy in enemiesOverlappingHitbox)
            enemiesOverlappingHitboxLastFrame.Add(enemy);
    }
}
