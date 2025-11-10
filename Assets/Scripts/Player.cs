using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{

    public Camera cam; //главная камера соответственно
    public float speed; //скорость (зависит от неё высота прыжка и скорость бега)
    private bool isFly, angle, death, check; //флаги для некоторых ситуаций
    private float moveHorizontal; //для изменения горизонтального ускорения
    public Animator animator; //для активации переходов между анимациями
    public GameObject ammo; //для создания снарядов
    private float x0, y0; //начальная позиция гг
    public int life, life0; //жизни гг
    public Button start, exit; //кнопки меню
    public GameObject panel; //панель со всеми элементами
    private Vector2 offx, offy; //положение меню на экране
    public Text txt; //текст на кнопке
    private int Curlvl; //текущей уровень

    // Начальная инициализация
    void Start()
    {
        isFly = true;
        angle = false;
        death = true;
        check = false;
        x0 = -6.7f;
        if (SceneManager.GetActiveScene().name == "level_1")
        {
            Curlvl = 1;
            y0 = -1.72f;
        }
        else
        {
            Curlvl = 2;
            y0 = 1.72f;
        }
        life0 = life;
        transform.position = new Vector3(x0, y0, 10f); //за экраном
        GetComponent<Collider2D>().isTrigger = true;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        offx = panel.GetComponent<RectTransform>().offsetMax;
        offy = panel.GetComponent<RectTransform>().offsetMin;

        //привязываем функции к соответствующим кнопкам
        start.onClick.AddListener(StartGame);
        exit.onClick.AddListener(Exit);
    }

    // Вызывается каждый кадр
    void Update()
    {
        if (!death)
        {
            float x = this.transform.position.x; //получаем позицию гг
            float y = this.transform.position.y;
            float xcam = cam.transform.position.x; //позиция камеры
            float ycam = cam.transform.position.y;
            moveHorizontal = Input.GetAxis("Horizontal"); //получаем горизонтальное ускорение (-1..1)
            Rigidbody2D rd = this.GetComponent<Rigidbody2D>();

            if (moveHorizontal < 0) //для реверса изображения
            {
                transform.localRotation = Quaternion.Euler(0, 180, 0);
                angle = true;
            }
            else if (moveHorizontal > 0)
            {
                transform.localRotation = Quaternion.Euler(0, 0, 0);
                angle = false;
            }

            if (!animator.GetBool("shoot")) //если не стреляем
            {
                this.transform.position = new Vector3(x + moveHorizontal * Time.deltaTime * speed, y, -1f); //изменяем положение гг
                animator.SetFloat("speed", Mathf.Abs(moveHorizontal)); //изменяем значение переменной анимации
                x = this.transform.position.x;
                y = this.transform.position.y;

                //двигаем камеру за персонажем
                if (x > xcam && xcam < 21.6f && animator.GetFloat("speed") > 0.01)
                {
                    cam.transform.position = new Vector3(x + 0.001f, ycam, -10f);
                }
                else if (x < xcam && xcam > 0f && animator.GetFloat("speed") > 0.01)
                {
                    cam.transform.position = new Vector3(x - 0.001f, ycam, -10f);
                }
            }

            if (Input.GetKeyUp(KeyCode.W) && !isFly && !animator.GetBool("shoot")) //когда отпустили клавишу прыжка
            {
                float coef = 100;
                rd.AddForce(Vector2.up * coef * speed, ForceMode2D.Force); //сила по направлению вверх
                rd.AddForce(new Vector2(coef / 2 * moveHorizontal, 0), ForceMode2D.Force); //лево или право в зависимости от знака
                isFly = true; //состояние прыжка
                animator.SetBool("jump", isFly);
                //GetComponent<AudioSource>().PlayOneShot(jump);
            }

            //стрельба
            if (Input.GetKeyDown(KeyCode.Space) && !isFly && !animator.GetBool("shoot") && animator.GetFloat("speed") <= 0.01f) //ограничение
            {
                animator.SetBool("shoot", true);
                if (!angle)
                {
                    Instantiate(ammo, new Vector3(x + 0.5f, y, -1f), Quaternion.Euler(0, 180, 0));
                }
                else
                {
                    Instantiate(ammo, new Vector3(x - 0.5f, y, -1f), Quaternion.Euler(0, 0, 0));
                }
            }

            if (Input.GetKeyUp(KeyCode.Space) && animator.GetBool("shoot"))
            {
                animator.SetBool("shoot", false);
            }
        }

        //если нажали на Esс то должно появиться меню
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            if (check)
            {
                panel.GetComponent<RectTransform>().offsetMax = offx;
                panel.GetComponent<RectTransform>().offsetMin = offy;
            }
            else
            {
                panel.GetComponent<RectTransform>().offsetMax += new Vector2(panel.GetComponent<RectTransform>().offsetMax.x, -600);
                panel.GetComponent<RectTransform>().offsetMin += new Vector2(panel.GetComponent<RectTransform>().offsetMin.x, -650);
            }
            check = !check;
        }

    }

    //метод вызывается, когда умирает гг
    void Death()
    {
        death = true;
        animator.SetBool("jump", false);
        animator.SetFloat("speed", 0);
        animator.SetBool("shoot", false);
        animator.SetBool("death", true);
        if (!isFly)
        {
            GetComponent<Collider2D>().isTrigger = true;
            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        }
        panel.GetComponent<RectTransform>().offsetMax = offx;
        panel.GetComponent<RectTransform>().offsetMin = offy;
        check = false;
    }

    //коснулись пола или в нас попал снаряд врага
    void OnCollisionEnter2D(Collision2D obj)
    {
        if (obj.gameObject.tag == "floor") //коснулись пола
        {
            isFly = false; //переходим в состояние покоя
            animator.SetBool("jump", isFly);
            this.GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0); //скорость нуль
            if (life == 0)
            {
                GetComponent<Collider2D>().isTrigger = true;
                GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            }
        }
        else if (obj.gameObject.tag == "enemy_ammo") //если по гг попал враг
        {
            Destroy(obj.gameObject); //уничтожаем снаряд врага
            life--;
            if (life == 0)
            {
                Death();
            }
        }
        else if (obj.gameObject.tag == "Respawn") //если гг вывалился за карту
        {
            Death();
        }
    }

    //собрали триггер
    void OnTriggerEnter2D(Collider2D obj)
    {
        //конец уровня
        if (obj.gameObject.tag == "Finish")
        {
            //если это первый уровень
            if (Curlvl == 1)
            {
                //возможность перейти на сл. уровень
                Curlvl = 2;
            }
            else
            {
                Curlvl = 1; //опять на первый уровень (зацикливаем)
            }
            txt.text = "Next";
            Death();
        }
    }

    //выход из игры
    void Exit()
    {
        Application.Quit();
    }

    //старт / рестарт игры + загрузка 1/2-го уровня
    void StartGame()
    {
        //смена сцены
        if (txt.text == "Next")
        {
            SceneManager.LoadScene("level_" + Curlvl);
        }
        isFly = true;
        angle = false;
        death = false;
        animator.SetBool("death", false);
        animator.SetBool("jump", isFly);
        transform.position = new Vector3(x0, y0, -1f); //за экраном
        GetComponent<Collider2D>().isTrigger = false;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;

        //задвигаем панель меню вниз
        panel.GetComponent<RectTransform>().offsetMax += new Vector2(panel.GetComponent<RectTransform>().offsetMax.x, -600);
        panel.GetComponent<RectTransform>().offsetMin += new Vector2(panel.GetComponent<RectTransform>().offsetMin.x, -650);
        check = true;
        txt.text = "Restart";
        cam.transform.position = new Vector3(0f, 0f, -10f);
        life = life0;
    }
}