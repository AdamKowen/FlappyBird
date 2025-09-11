using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(SpriteRenderer), typeof(PolygonCollider2D))]
public class SpriteColliderUpdater : MonoBehaviour
{
    private SpriteRenderer sr;
    private PolygonCollider2D poly;
    private Sprite lastSprite;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        poly = GetComponent<PolygonCollider2D>();
    }

    void LateUpdate()
    {
        if (sr.sprite == null) return;

        // Update only when the sprite asset actually changed.
        if (sr.sprite != lastSprite)
        {
            UpdateCollider();
            lastSprite = sr.sprite;
        }
    }

    void UpdateCollider()
    {
        poly.pathCount = sr.sprite.GetPhysicsShapeCount();

        // Copy all paths (supports multi-path shapes).
        List<Vector2> path = new List<Vector2>();
        for (int i = 0; i < sr.sprite.GetPhysicsShapeCount(); i++)
        {
            path.Clear();
            sr.sprite.GetPhysicsShape(i, path);
            poly.SetPath(i, path.ToArray());
        }
    }
}