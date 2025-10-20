using System.Collections.Generic;
using UnityEngine;

public class RandomSpritePicker : MonoBehaviour
{
    public List<Sprite> sprites;
    public Gradient colorGradient;
    void Start()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sprites.Count > 0)
            sr.sprite = sprites[Random.Range(0, sprites.Count)];
        sr.color = colorGradient.Evaluate(Random.value);
        transform.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
    }
}