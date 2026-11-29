using UnityEngine;

public class SantaMovement : MonoBehaviour
{

    public float speed;
    Vector2 target;

    Rigidbody2D rb;
    int direction;
    public SpriteRenderer sr;

    void Start(){
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            target = new Vector2(UnityEngine.Random.Range(-3f,16f), transform.position.y);
        }
    }

    void FixedUpdate(){
        if (target == null || (target.x-0.1 < transform.position.x  && transform.position.x < target.x+0.1)){
            target = new Vector2(UnityEngine.Random.Range(-3f,16f), transform.position.y);
            Debug.Log(target);
        }

        if ((target.x-transform.position.x) > 0){
            direction = 1;
            sr.flipX = true;
        } else {
            direction = -1;
            sr.flipX = false;
        }
        rb.linearVelocity = new Vector2(speed * direction,0);

    }
}
