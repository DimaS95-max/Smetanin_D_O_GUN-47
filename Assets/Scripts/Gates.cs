using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gates : MonoBehaviour
{
    private BoxCollider gateBox;
    private int _score = 0;

    private void Start()
    {
        gateBox = GetComponent<BoxCollider>();
    }

    private void Update()
    {
        Collider[] _hits = Physics.OverlapBox(gateBox.bounds.center, gateBox.bounds.extents, transform.rotation);

        foreach (Collider hit in _hits)
        {
            OnTriggerStay(hit);
        }
    }

    private void OnTriggerStay (Collider other)
    {
        // Мяч опознаём по компоненту Ball, который висит на нём.
        if (other.GetComponent<Ball>() == null)
            return;

        _score++;

        Debug.Log($"Текущий счёт: {_score}");

        Destroy(other.gameObject);
    }

}

