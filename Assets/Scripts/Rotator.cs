using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField]
    private Vector3 _rotate;

    private IEnumerator Start()
    {
        Rigidbody _rb = GetComponent<Rigidbody>();
        
        if (!_rb.isKinematic)
            _rb.isKinematic = true;

        while (true)
        {
            transform.Rotate(_rotate * Time.deltaTime);
            yield return null; 
        }
    }
}
