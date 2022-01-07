using System;
using UnityEngine;
using Zenject;

public class Tank : MonoBehaviour {
    private Settings settings;
    private WorldHelper worldHelper;
    private float attackTimer = 0f;
    private float xVelocity = 0f;

    [Inject]
    public void Construct(Settings settings, WorldHelper worldHelper) {
        this.settings = settings;
        this.worldHelper = worldHelper;
        this.setupStartPosition();
    }

    private void Update() {
        this.handleInput();
    }

    private void FixedUpdate() {
        if(this.xVelocity != 0f)         
            this.applyVelocity();
    }

    private void applyVelocity() {
        Vector3 movement = new Vector3(this.xVelocity * Time.fixedDeltaTime, 0f, 0f);
        Vector3 position = transform.position + movement;

        if(position.x < this.worldHelper.Left || position.x > this.worldHelper.Right)
            return;

        transform.position = position;
    }

    private void handleInput() {
        float horizontal = Input.GetAxis("Horizontal");
        this.xVelocity = horizontal * this.settings.moveSpeed;
    }

    private void setupStartPosition() {
        Vector3 position = new Vector3(0f, -Camera.main.orthographicSize + 1f, 0f);
        transform.position = position;
    }

    [Serializable]
    public class Settings {
        public float attackSpeed;
        public float moveSpeed;
        public int startLives;
    }    
}