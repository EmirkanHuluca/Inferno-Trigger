using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordScript : MonoBehaviour
{
    private PolygonCollider2D polCollider;
    private EventManager eventManager;
    public static int damage=15;


    


    void Start()
    {
        eventManager = GameObject.Find("GameManager").GetComponent<EventManager>();
        polCollider = GetComponent<PolygonCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public string ReturnId(Collision2D col)
    {
        return col.collider.GetInstanceID().ToString();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.tag=="Enemy")
        {
            eventManager.SetId(ReturnId(collision), GunController.meleeDamage);
            if (MovementController.lookingDir == "Right")
            {
                collision.rigidbody.AddForce(new Vector2(60f, 0f), ForceMode2D.Force);
            }
            else
            {
                collision.rigidbody.AddForce(new Vector2(-60f, 0f), ForceMode2D.Force);
            }
        }
    }

    public void InitiateDamageBuff(List<int> hil, int lvl)
    {
        for (int i = 0; i < lvl; i++)
        {
            damage += hil[i];
        }

    }
}
