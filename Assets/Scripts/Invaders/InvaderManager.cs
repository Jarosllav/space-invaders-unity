using System;
using UnityEngine;
using Assert = UnityEngine.Assertions.Assert;
using Zenject;

public class InvaderManager : ITickable, IFixedTickable
{
    private Settings settings;
    private Invader.Factory invaderFactory;
    private Transform invadersGroup;

    public InvaderManager(Settings settings, Invader.Factory invaderFactory) {
        this.settings = settings;
        this.invaderFactory = invaderFactory;
        this.invadersGroup = this.createInvadersGroup();
    
        this.spawnInvadersFromSettings();
        this.setupStartPosition();
    }

    void ITickable.Tick() { }
    void IFixedTickable.FixedTick() { }

    private void spawnInvadersFromSettings() {
        for(int y = 0; y < this.settings.height; ++y) {
            InvaderType invaderType = this.getInvaderTypeLayer(this.settings.height - 1 - y);
            for(int x = 0; x < this.settings.width; ++x) {
                Vector3 position = new Vector3(x, y, 0);

                Invader invader = this.invaderFactory.Create(invaderType);
                invader.transform.parent = this.invadersGroup;
                invader.transform.position = position;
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

    [Serializable]
    public class Settings {
        public int width;
        public int height;
        public InvaderType[] layers;
    }
}