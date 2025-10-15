using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class StatController : MonoBehaviour
{
    public int maxHp;
    public int Hp;
    public int maxShield;
    public int shieldP;
    private bool isAlive;
    private Animator animator;
    [SerializeField] private Slider hpBar;
    [SerializeField] private Text tmp;
    [SerializeField] private Slider shieldBar;
    [SerializeField] private Text tmp2;
    private string tag = "Enemy";
    // Start is called before the first frame update
    
    private void OnEnable()
    {
        EventManager.onCol += LoseHealth;
        EventManager.onCol += GainHealth;
        EventManager.startForHealth += InitiateHealthBuff;
        EventManager.onBuffSelected += InitateHpBuff;
        EventManager.onBuffSelected += InititateShieldBuff;
        EventManager.onPlayerRevive += InitateHpBuff;
        if (gameObject.tag == tag)
        {
            switch (GameManager.stageCounter)
            {
                case 0:
                    if (GameManager.lvlCounter < 3)
                    {
                        maxHp += 20;
                    }
                    else
                    {
                        maxHp += 30;
                    }
                    break;
                case 1:
                    if (GameManager.lvlCounter < 3)
                    {
                        maxHp += 50;
                    }
                    else
                    {
                        maxHp += 60;
                    }

                    break;
                case 2:
                    if (GameManager.lvlCounter < 3)
                    {
                        maxHp += 80;
                    }
                    else
                    {
                        maxHp += 90;
                    }

                    break;
                case 3:
                    if (GameManager.lvlCounter < 3)
                    {
                        maxHp += 110;
                    }
                    else
                    {
                        maxHp += 120;
                    }

                    break;
                case 4:
                    if (GameManager.lvlCounter < 4)
                    {
                        maxHp += 140;
                    }
                    else
                    {
                        maxHp += 160;
                    }

                    break;
            }
            this.SetMaxPoints(this.maxHp);
            this.SetHpText(this.maxHp);

        }
    }
    private void OnDisable()
    {
        EventManager.onCol -= LoseHealth;
        EventManager.onCol -= GainHealth;
        EventManager.startForHealth -= InitiateHealthBuff;
        EventManager.onBuffSelected -= InitateHpBuff;
        EventManager.onBuffSelected -= InititateShieldBuff;
        EventManager.onPlayerRevive -= InitateHpBuff;
    }

    void Start()
    {
        animator= GetComponent<Animator>();
        this.SetMaxPoints(this.maxHp);
        this.SetHpText(this.maxHp);


    }

    // Update is called once per frame
    void Update()
    {

        if (gameObject.tag == "Player")
        {
            if (BuffSystem.shielded == true)
            {
                if(shieldP<=0)
                {
                    shieldBar.enabled= false;
                }
            }
        }
    }
    public void PlayerisDead()
    {

    }
   
    public void LoseHealth(int damage,string id)
    {
        
        if (id==gameObject.GetComponent<BoxCollider2D>().GetInstanceID().ToString())
        {
            if (gameObject.tag == "Enemy")
            {
                animator.SetBool("GotHit", true);
                this.Hp -= damage;
                this.SetPoints(this.Hp);
                this.SetHpText(this.Hp);
            }
            if (gameObject.tag == "Player")
            {
                if (BuffSystem.shielded == true)
                {
                    if(shieldP>=0)
                    {
                        animator.SetBool("GotHit", true);
                        this.shieldP -= damage;
                        this.shieldBar.value = shieldP;
                        this.tmp2.text = " " + shieldP.ToString();
                        

                    }
                    else
                    {
                        animator.SetBool("GotHit", true);
                        this.Hp -= damage;
                        this.SetPoints(this.Hp);
                        this.SetHpText(this.Hp);
                    }
                }
                else
                {
                    animator.SetBool("GotHit", true);
                    this.Hp -= damage;
                    this.SetPoints(this.Hp);
                    this.SetHpText(this.Hp);
                }
            }
        }
        //Hp -= damage;
    }
    public void GainHealth(int heal,string id)
    {
        if (this.tag == "Player")
        {
            if (BuffSystem.vampire == true)
            {
                if (this.Hp < this.maxHp)
                {
                    this.Hp += 5;
                    this.SetPoints(this.Hp);
                    this.SetHpText(this.Hp);
                }
            }
        }
        
    }
    public void CancelHitAnim()
    {
        animator.SetBool("GotHit", false);
    }
    public void SetMaxPoints(int health)
    {
        hpBar.maxValue = health;
        hpBar.value = health;
        Hp = health;
    }
    public void SetPoints(int health)
    {
        hpBar.value = health;
    }
    private void SetHpText(int health)
    {
        if (this.tmp != null)
        {
            this.tmp.text = " "+health.ToString();
        }
    }


    public void InitateHpBuff()
    {
        if (BuffSystem.hpUp == true||BuffSystem.skipDeath==true)
        {
            if (this.tag == "Player")
            {
                this.maxHp = 250;
                this.Hp = 250;
                SetMaxPoints(250);
                SetHpText(250);
            }
        }
    }
    public void InititateShieldBuff()
    {
        if (BuffSystem.shielded == true)
        {
            if (this.tag == "Player")
            {
                this.shieldBar.gameObject.SetActive(true);
                this.maxShield = 200;
                this.shieldP = 200;
                this.shieldBar.maxValue= 200;
                this.shieldBar.value = 200;
                this.tmp2.text=" "+shieldP.ToString();
            }

        }
    }
    public void InitiateHealthBuff(List<int> hil,int lvl)
    {
        for (int i = 0; i < lvl; i++)
        {
            maxHp += hil[i];
        }
        this.SetMaxPoints(this.maxHp);
        this.SetHpText(this.maxHp);
    }
}
