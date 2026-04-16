using UnityEngine;

public class StoveHandle : MonoBehaviour
{
    // Ссылка на компонент Animator
    private Animator animator;
    
    // Переменная для отслеживания текущего состояния (включено/выключено)
    private bool isSwitchedOn = false;

    // Метод Start выполняется один раз при запуске игры
    void Start()
    {
        // Пытаемся найти Animator на этом же объекте
        animator = GetComponent<Animator>();

        // Проверка на случай, если вы забыли добавить Animator на объект
        if (animator == null)
        {
            Debug.LogError("На объекте " + gameObject.name + " не найден компонент Animator!");
        }
    }

    // Этот метод вызывается Unity автоматически при клике мышкой по коллайдеру объекта
    void OnMouseDown()
    {
        // 1. Инвертируем значение: если было false, станет true, и наоборот
        isSwitchedOn = !isSwitchedOn;

        // 2. Передаем новое значение в Animator
        // Важно: имя "isSwitchedOn" должно в точности совпадать с именем в окне Animator -> Parameters
        if (animator != null)
        {
            animator.SetBool("isSwitchedOn", isSwitchedOn);
        }

        // 3. Выводим сообщение в консоль для проверки
        Debug.Log("Плита включена: " + isSwitchedOn);
    }
}