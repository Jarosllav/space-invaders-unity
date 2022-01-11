using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUIScore : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI scoreText;
    private int points;

    private void Awake() {
        this.points = 0;
        InvaderManager.onDestroyInvader += this.onDestroyInvader;    
    }

    private void onDestroyInvader(Invader invader) {
        this.points += invader.rewardPoints;
        this.scoreText.SetText(string.Format("{0, 0:D4}", this.points));
    }
}
