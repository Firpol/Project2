using UnityEngine;

public class Ammo : MonoBehaviour
{
    public float speed; //скорость снаряда
    private float x0; //начальное положение снаряда
    private float ang; //угол

    // Use this for initialization
    void Start()
    {
        if (this != null)
        {
            x0 = this.transform.position.x;
            ang = transform.rotation.y;
            Debug.Log(ang);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (this != null) //пока снаряд существует
        {
            float x = this.transform.position.x; //получаем позицию снаряда
            float y = this.transform.position.y;

            //проверка на то какое расстояние уже прошел снаряд
            if (Mathf.Abs(x - x0) > 3)
            {
                Destroy(gameObject);
            }
            else
            {
                if (ang == 1)
                {
                    this.transform.position = new Vector3(x + Time.deltaTime * speed, y, -1f); //изменяем положение снаряда
                }
                else
                {
                    this.transform.position = new Vector3(x - Time.deltaTime * speed, y, -1f); //изменяем положение снаряда
                }
            }
        }
    }

    //проверка столкновения снаряда с препятствием
    void OnCollisionEnter2D(Collision2D obj)
    {
        if (obj.gameObject.tag == "floor") //коснулись поверхности
        {
            if(this != null)
                Destroy(gameObject);
        }
    }
}
