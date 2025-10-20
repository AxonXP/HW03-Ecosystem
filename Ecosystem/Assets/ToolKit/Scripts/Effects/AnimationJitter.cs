using UnityEngine;
using UnityEngine.UI;

public class AnimationJitter : MonoBehaviour
{
    [SerializeField] float speed;
    float timer = 9999;

    [HideInInspector] public Sprite Image1;
    [HideInInspector] public Sprite Image2;

    [SerializeField] Image c_image;
    [SerializeField] SpriteRenderer c_renderer;
    [SerializeField] SpriteMask c_shadow;

    private void Start()
    {
        if (c_shadow != null)
        {
            c_shadow.sprite = Image1;
        }
    }

    private void Update()
    {
        if (c_shadow != null)
        {
            c_shadow.sprite = Image1;
        }
        timer += Time.unscaledDeltaTime;
        if(timer > speed)
        {
            if(c_image != null)
                if (c_image.sprite == Image1)
                {
                    c_image.sprite = Image2;
                }
                else
                {
                    c_image.sprite = Image1;
                }
            else if(c_renderer != null)
            {
                if (c_renderer.sprite == Image1)
                {
                    c_renderer.sprite = Image2;
                }
                else
                {
                    c_renderer.sprite = Image1;
                }
            }
                timer = 0;
        }
    }
}
