using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spike : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player"))
        {
            return;
        }

        collision.collider.TryGetComponent(out IHittable hittable);
        hittable.ReceiveHit(10, AttackType.melee);
    }
}
