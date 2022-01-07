using UnityEngine;
using Zenject;

public class WorldHelper {
    private Camera camera;

    public WorldHelper([Inject(Id = "MainCamera")] Camera camera) {
        this.camera = camera;
    }

    public float Bottom {
        get {return -Height; }
    }

    public float Top {
        get {return Height; }
    }

    public float Left {
        get {return -Width; }
    }

    public float Right {
        get {return Width; }
    }

    public float Height {
        get { return this.camera.orthographicSize; }
    }

    public float Width {
        get { return this.camera.aspect * this.camera.orthographicSize; }
    }
}