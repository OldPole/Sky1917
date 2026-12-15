using UnityEngine;

// Зацикленная прокрутка слоёв с разными скоростями — параллакс из методички.
public class ScrollingScript : MonoBehaviour
{
    public float speed=.35f;
    public float partWidth=32;
    public bool isLooping=true;
    void Update()
    {
        var game=FlightGame.Instance;
        if(game!=null && !game.IsActive)return;
        foreach(Transform child in transform)
        {
            child.position+=Vector3.left*speed*Time.deltaTime;
            if(isLooping&&child.position.x < -partWidth)
                child.position+=Vector3.right*partWidth*transform.childCount;
        }
    }
}
