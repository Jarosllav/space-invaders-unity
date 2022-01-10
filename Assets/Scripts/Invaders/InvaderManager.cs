using System;
using System.Collections.Generic;
using UnityEngine;
using Assert = UnityEngine.Assertions.Assert;
using Zenject;

public class InvaderManager : ITickable, IFixedTickable
{
    private Settings settings;
    private Invader.Factory invaderFactory;
    private Transform invadersGroup;
    private List<Invader> invaders;

    public InvaderManager(Settings settings, Invader.Factory invaderFactory) {
        this.settings = settings;
        this.invaderFactory = invaderFactory;
        this.invadersGroup = this.createInvadersGroup();
    
        this.spawnInvadersFromSettings();
        this.setupStartPosition();
    
        LaserProjectile.onHitInvader += this.onHitInvader;
    }

    void ITickable.Tick() { }
    void IFixedTickable.FixedTick() { }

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
        
        GameObject.Destroy(invader.gameObject);
        this.invaders.Remove(invader);

        if(this.invaders.Count <= 0) {
            //TODO: clear active projectiles
            this.spawnInvadersFromSettings();
            this.setupStartPosition();
        }
    }

    [Serializable]
    public class Settings {
        public int width;
        public int height;
        public InvaderType[] layers;
    }
}