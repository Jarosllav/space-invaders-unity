using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Zenject;

public class GUITankLives : MonoBehaviour
{
    [SerializeField] private GameObject liveIconPrefab;
    [SerializeField] private TMPro.TextMeshProUGUI text;
    [SerializeField] private Transform iconsGroup;

    private int lives = 0;
    private List<GameObject> icons;

    private void Start() {
        Tank playerTank = FindObjectOfType<Tank>();
        this.lives = playerTank.GetLives();

        this.text.SetText(lives.ToString());
        this.createLiveIcons();

        Tank.onHit += this.onHit;
    }

    private void createLiveIcons() {
        this.icons = new List<GameObject>();
        for(int i = 0; i < this.lives; ++i) {
            GameObject iconObject = GameObject.Instantiate(this.liveIconPrefab, Vector3.zero, Quaternion.identity);
            iconObject.transform.parent = this.iconsGroup;
            iconObject.transform.localScale = Vector3.one;
            this.icons.Add(iconObject);
        }
    }

    private void onHit() {
        this.lives -= 1;
        this.text.SetText(this.lives.ToString());

        if(this.lives < 0)
            return;

        GameObject icon = this.icons.Last();
        this.icons.Remove(icon);
        GameObject.Destroy(icon);
    }
}
