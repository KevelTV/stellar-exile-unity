using System;
using System.Collections.Generic;
using UnityEngine;

// Пул объектов: создаём один раз, переиспользуем, не даём расти дальше лимита.
// Release прячет объект, а не уничтожает, поэтому сборщик мусора почти не работает
public class FxPool<T> where T : Component
{
    readonly Stack<T> free = new Stack<T>();
    readonly Func<T> factory;
    readonly int cap;
    int created;

    public FxPool(Func<T> factory, int cap)
    {
        this.factory = factory;
        this.cap = cap;
    }

    public int Created => created;

    // Берёт свободный объект или создаёт новый, пока не достигнут лимит. null — лимит исчерпан
    public T Get()
    {
        if (free.Count > 0) return free.Pop();
        if (created >= cap) return null;
        created++;
        return factory();
    }

    // Возвращает объект в пул: он прячется и ждёт следующего использования
    public void Release(T item)
    {
        if (item == null) return;
        item.gameObject.SetActive(false);
        free.Push(item);
    }
}
