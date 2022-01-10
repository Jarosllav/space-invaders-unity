using System;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(BoxCollider2D)), RequireComponent(typeof(Rigidbody2D))]
public class LaserProjectile : Projectile, IPoolable
{
    static public event Action<Invader> onHitInvader;

    private ObjectPool<LaserProjectile> originPool;
    private WorldHelper worldHelper;
    private Vector3 velocity;

    [Inject]
    public void Contruct(ObjectPool<LaserProjectile> originPool, WorldHelper worldHelper) {
        this.originPool = originPool;
        this.worldHelper = worldHelper;
    }

    private void FixedUpdate() {
        Vector3 position = velocity * Time.fixedDeltaTime + transform.position;
        transform.position = position;

        if(transform.position.y > this.worldHelper.Top) {
            originPool.Release(this);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "Invader") {
            this.originPool.Release(this);

            Invader invader = collision.gameObject.GetComponent<Invader>();
            LaserProjectile.onHitInvader?.Invoke(invader);
        }
    }

    public void SetVelocity(Vector3 velocity) {
        this.velocity = velocity;
    }

    void IPoolable.Prepare() {
        gameObject.SetActive(true);
    }
    
    void IPoolable.Dispose() {
        gameObject.SetActive(false);
    }

    public class Factory : PlaceholderFactory<LaserProjectile> { }
}