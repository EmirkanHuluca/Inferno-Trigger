using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventManager;

public class EnemyController : MonoBehaviour
{
    StatController stats;
    Animator animator;
    Rigidbody2D rigBody;
    BoxCollider2D boxCollider;
    AudioSource audioSource;
    float moveX;
    float moveY;
    Vector2 MoveDir;
    float MoveSpeed = 8f;
    public bool isAlive;
    private EventManager eventManager;
    private Transform canvaPar;
    [SerializeField] private AudioClip zombieSound;
    bool funckcheck = false;

    private void OnEnable()
    {
        EventManager.onDashEnd += ResColliders;
    }
    private void OnDisable()
    {
        EventManager.onDashEnd -= ResColliders;
    }
    void Start()
    {
        eventManager = GameObject.Find("GameManager").GetComponent<EventManager>();
        canvaPar = transform.GetChild(0);
        stats = GetComponent<StatController>();
        rigBody= GetComponent<Rigidbody2D>();
        animator= GetComponent<Animator>();
        boxCollider= GetComponent<BoxCollider2D>();
        audioSource=GetComponent<AudioSource>();
        isAlive = true;
        moveX = -1f;
         
    }

    // Update is called once per frame
    void Update()
    {
        if (stats.Hp <= 0)
        {
            isAlive= false;
            if (canvaPar.gameObject.activeSelf)
            {
                GameManager.EnemyCounter--;
                GameManager.spawnedCounter--;
                canvaPar.gameObject.SetActive(false);
            }
            
            
        }
        if (isAlive)
        {
            if (moveX == +1f)
            {
                transform.eulerAngles = new Vector3(0f,0f, 0f);
                canvaPar.localRotation = Quaternion.Euler(0f, 0, 0f);
                canvaPar.localPosition = new Vector3(0f, 0f, 60f);

            }
            else
            {
                transform.eulerAngles = new Vector3(0f, 180f, 0f);
                canvaPar.localRotation = Quaternion.Euler(0f, 180f, 0f);
                canvaPar.localPosition = new Vector3(0f, 0f, -60f);
            }
            
        }
        else
        {
            moveX= 0f;
            if (funckcheck == false)
            {
                eventManager.ZombieDied();
                funckcheck = true;
            }
            animator.SetBool("Dead", true);
            


        }
        MoveDir = new Vector2(moveX, moveY);

    }
    private void FixedUpdate()
    {
        rigBody.velocity = new Vector2(MoveDir.x * MoveSpeed, rigBody.velocity.y);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.tag == "Platform")
        {
            if (!isAlive)
            {
                rigBody.gravityScale= 0f;
                boxCollider.enabled = false;
            }
        }

        if (collision.collider.tag == "Enemy")
        {
            Physics2D.IgnoreCollision(boxCollider,collision.collider);
        }
        if(collision.collider.tag == "Shell")
        {
            Physics2D.IgnoreCollision(boxCollider, collision.collider);
        }

        if (collision.collider.tag == "Wall")
        {
            if (moveX == -1f)
            {
                moveX = +1f;
            }
            else if (moveX == +1f)
            {
                moveX = -1f;
            }
        }
    }
    public void ResColliders(BoxCollider2D pCo)
    {
        Physics2D.IgnoreCollision(boxCollider, pCo, false);
    }

    public void PlayZombieSound()
    {
        //audioSource.Play();
        audioSource.PlayOneShot(zombieSound);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Wall")
        {
            if (moveX == -1f)
            {
                moveX = +1f;
            }
            else if(moveX == +1f)
            {
                moveX = -1f;
            }
        }
    }
}
