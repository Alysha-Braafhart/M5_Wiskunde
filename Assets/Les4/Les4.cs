using UnityEngine;

public class Les4 : MonoBehaviour
{
    [SerializeField] Transform ball;
    public Matrix2x2 reflectInAxis;

    Vector3 velocity = new Vector3(2,3,0);
    Vector2 minScreen, maxScreen;
    SpriteRenderer spriteRenderer;
    public float speed = 2.5f;
    void Start()
    {
        // reflectInAxis = new Matrix2x2 (1,0,0,-1);
        minScreen = Camera.main.ScreenToWorldPoint(Vector2.zero);
        maxScreen = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width,Screen.height));
        spriteRenderer = ball.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += velocity * speed * Time.deltaTime;

        if(ball.position.y > maxScreen.y || ball.position.y < minScreen.y)
        {
            reflectInAxis = new Matrix2x2 (1,0,0,-1);
            velocity = reflectInAxis.Multiply(velocity);
            spriteRenderer.color = new Color(Random.value, Random.value, Random.value);
        }

        if(ball.position.x > maxScreen.x || ball.position.x < minScreen.x)
        {
            reflectInAxis = new Matrix2x2(-1,0,0,1);
            velocity = reflectInAxis.Multiply(velocity);
            spriteRenderer.color = new Color(Random.value, Random.value, Random.value);
        }
    }
}
