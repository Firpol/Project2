using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AI_Enemy : MonoBehaviour {

    public GameObject field; //действует только на своей платформе и может её патрулировать
    public int life; //кол-во жизней у врага
    private bool death,angle; //умер враг или ещё живой
    public float lineview; //длина обзора врага
    public Animator animator; //для активации переходов между анимациями
    public Collider2D col; //коллайдер гг
    public float speed; //скорость передвижения врага по платформе
    public GameObject ammo; //для создания снарядов
    public Button rest; //перезапуск
    private float x0, y0;
    private int life0;

    // Use this for initialization
    void Start () {
        death = true;
        angle = false;
        rest.onClick.AddListener(RestartGame);
        x0 = transform.position.x;
        y0 = transform.position.y;
        life0 = life;
    }
	
	// Update is called once per frame
	void Update () {
        if (!death) //пока враг ещё жив работает цикл
        {
            RaycastHit2D hit;
            float x = transform.position.x; //позиция врага
            float y = transform.position.y;
            float pltx = field.transform.position.x;
            float width = field.GetComponent<Collider2D>().bounds.size.x;

            //если враг дошел до левого конца платформы
            if (pltx - width/2.2f >= x)
            {
                angle = true;
                transform.localRotation = Quaternion.Euler(0, 180, 0);
            }

            //если враг дошел до правого конца платформы
            if (pltx + width/2.2f <= x)
            {
                angle = false;
                transform.localRotation = Quaternion.Euler(0, 0, 0);
            }

            //обновляем позицию врага если мы не встретили гг
            if (!animator.GetBool("seek"))
            {
                if (angle)
                {
                    animator.SetBool("move", true);
                    transform.position = new Vector3(x + Time.deltaTime * speed, y, -1f); //изменяем положение гг
                }
                else
                {
                    animator.SetBool("move", true);
                    transform.position = new Vector3(x - Time.deltaTime * speed, y, -1f); //изменяем положение гг
                }
            }

            //ищем лучем гг чтобы начать в него стрелять
            Vector2 pos;
            if (!angle)
            {
                pos = new Vector2(transform.position.x - 0.5f, transform.position.y);
                hit = Physics2D.Raycast(pos, Vector2.left, (float)lineview);
                //Debug.DrawRay(pos, Vector2.left * lineview, Color.green);
            }
            else
            {
                pos = new Vector2(transform.position.x + 0.5f, transform.position.y);
                hit = Physics2D.Raycast(pos, Vector2.right, (float)lineview);
                //Debug.DrawRay(pos, Vector2.right * lineview, Color.green);
            }

            if (hit.collider == col && !col.isTrigger) //враг увидел гг
            {
                if (!animator.GetBool("seek"))
                {
                    animator.SetBool("move", false);
                    animator.SetBool("seek", true); //переход в режим стрельбы

                    //вызываем корутину по созданию снарядов летящих в сторону гг
                    StartCoroutine("Shoot");
                }
            }
            else
            if (animator.GetBool("seek"))
            {
                animator.SetBool("seek", false);
                StopCoroutine("Shoot");
            }
        }
	}

    //враг умирает
    void Death()
    {
        death = true; //враг окончательно умер
        animator.SetBool("move", false);
        animator.SetBool("seek", false);
        animator.SetBool("death", true);
        GetComponent<Collider2D>().isTrigger = true;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
    }

    //столкновение с снарядом
    void OnCollisionEnter2D(Collision2D obj)
    {
        if (obj.gameObject.tag == "ammo" && life > 0) //гг попал снарядом
        {
            life--;
            if(life == 0)
            {
                Death();
                StopCoroutine("Shoot"); //на всякий случай
            }

            Destroy(obj.gameObject); //убираем сам снаряд

            //если враг не видит, то реакцией на попадание будет разворот в другую сторону откуда прилетел снаряд
            if (!animator.GetBool("seek") && !death)
            {
                angle = !angle;
                animator.SetBool("seek", true);
                StartCoroutine("Shoot");
                if (angle)
                {
                    transform.localRotation = Quaternion.Euler(0, 180, 0);
                }
                else
                {
                    transform.localRotation = Quaternion.Euler(0, 0, 0);
                }
            }
        }
        else if(obj.gameObject.tag == "Respawn")
        {
            Death();
        }
    }

    //генерация снарядов
    IEnumerator Shoot()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.2f); //интервал запуска снаряда
            float xps = transform.position.x; //позиция врага
            float yps = transform.position.y;
            if (angle)
            {
                Instantiate(ammo, new Vector3(xps + 0.5f, yps + 0.1f, -1f), Quaternion.Euler(0, 180, 0));
            }
            else
            {
                Instantiate(ammo, new Vector3(xps - 0.5f, yps+0.1f, -1f), Quaternion.Euler(0, 0, 0));
            }
        }
    }

    //сброс врага
    void RestartGame()
    {
        animator.SetBool("death", false);
        death = false;
        angle = false;
        life = life0;
        transform.localRotation = Quaternion.Euler(0, 0, 0);
        transform.position = new Vector3(x0,y0,-1f);
        GetComponent<Collider2D>().isTrigger = false;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
    }
}
