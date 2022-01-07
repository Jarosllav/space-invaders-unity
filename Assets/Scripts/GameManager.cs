using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    private InvaderManager invaderManager;
    private Tank player;

    [Inject]
    public void Construct(InvaderManager invaderManager, Tank player) {
        this.invaderManager = invaderManager;
        this.player = player;
    }

    private void Start() {
        
    }
}
