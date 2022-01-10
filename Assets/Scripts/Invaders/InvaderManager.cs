using System;
using System.Collections.Generic;
using UnityEngine;
using Assert = UnityEngine.Assertions.Assert;
using Zenject;

public class InvaderManager : ITickable, IFixedTickable
{
    static public event Action onDestroyAllInvaders;
    static public event Action<Invader> onDestroyInvader;

    private Settings settings;
    private Invader.Factory invaderFactory;
    private Transform invadersGroup;
    private List<Invader> invaders;
    private float attackTimer;

    private ObjectPool<MissileProjectile> missilePool;

    public InvaderManager(Settings settings, Invader.Factory invaderFactory, MissileProjectile.Factory missileFactory, ObjectPool<MissileProjectile> missilePool) {
        this.settings = settings;
        this.missilePool = missilePool;
        this.missilePool.factory = missileFactory.Create;
        this.invaderFactory = invaderFactory;
        this.invadersGroup = this.createInvadersGroup();
    
        this.spawnInvadersFromSettings();
        this.setupStartPosition();
    
        LaserProjectile.onHitInvader += this.onHitInvader;
    }

    void ITickable.Tick() {
        if(!this.canShot()) {
            this.attackTimer -= Time.deltaTime;
        }
        else {
            this.attackTimer = this.settings.attackSpeed;

            // Random invader
            Invader invader = this.invaders[UnityEngine.Random.Range(0, this.invaders.Count)];
            Vector3 misslePosition = invader.transform.position;

            MissileProjectile missileProjectile = missilePool.Get();
            missileProjectile.SetVelocity(Vector3.down * this.settings.missileSpeed);
            missileProjectile.transform.position = misslePosition;
        }
    }
    void IFixedTickable.FixedTick() {

    }

    private void spawnInvadersFromSettings() {
        this.invaders = new List<Invader>();

        for(int y = 0; y < this.settings.height; ++y) {
            InvaderType invaderType = this.getInvaderTypeLayer(this.settings.height - 1 - y);
            for(int x = 0; x < this.settings.width; ++x) {
                Vector3 position = new Vector3(x, y, 0);

                Invader invader = this.invaderFactory.Create(invaderType);
                invader.transform.parent = this.invadersGroup;
                invader.transform.localPosition = position;

                this.invaders.Add(invader);
            }
        }
    }

    private void setupStartPosition() {
        Vector3 position = new Vector3(-Camera.main.orthographicSize, 0f, 0f);
        this.invadersGroup.position = position;
    }

    private Transform createInvadersGroup() {
        GameObject groupObject = new GameObject("Invaders");
        return groupObject.transform;
    }

    private InvaderType getInvaderTypeLayer(int y) {
        Assert.IsFalse((y < 0) || (y >= this.settings.layers.Length));
        return this.settings.layers[y];
    }

    private void onHitInvader(Invader invader) {
        if(!this.invaders.Contains(invader))
            return;
        
        InvaderManager.onDestroyInvader?.Invoke(invader);
        GameObject.Destroy(invader.gameObject);
        this.invaders.Remove(invader);

        if(this.invaders.Count <= 0) {
            this.spawnInvadersFromSettings();
            this.setupStartPosition();
            InvaderManager.onDestroyAllInvaders?.Invoke();
        }
    }

    private bool canShot() {
        if(this.attackTimer <= 0f)
            return true;
        return false;
    }

    [Serializable]
    public class Settings {
        public int width;
        public int height;
        public InvaderType[] layers;
        public float attackSpeed;
        public float missileSpeed;
    }
}