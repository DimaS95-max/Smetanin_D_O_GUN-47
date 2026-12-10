using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.UIElements;

public class Mover : MonoBehaviour
{
    [SerializeField] 
    private Vector3 _start;

    [SerializeField] 
    private Vector3 _end;

    [SerializeField] 
    private float _speed = 1f;

    [SerializeField] 
    private float _delay = 0.5f;



    private IEnumerator Start() 
    {
        var transform = this.transform;
        var time = 0f;

        while (true)
        {
            transform.position = Vector3.Lerp(_start, _end, time / _speed);
            time += Time.deltaTime;
            if (time >= _speed)
            {
                time = 0f;
                (_start, _end) = (_end, _start);
                yield return new WaitForSeconds(_delay);
            }

            yield return null;
        }
    }

    private void OnDrawGizmos() 
    { 
        Gizmos.color = Color.green; 
        Gizmos.DrawSphere(_start, 0.3f); 
        Gizmos.DrawLine(_start, _end); 
        Gizmos.color = Color.red; 
        Gizmos.DrawSphere(_end, 0.3f); 
    }
}



