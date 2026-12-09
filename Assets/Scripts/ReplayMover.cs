using System;
using UnityEngine;

namespace DefaultNamespace
{
	[RequireComponent(typeof(PositionSaver))]
	public class ReplayMover : MonoBehaviour
	{
		private PositionSaver _save;

		private int _index;
		private PositionSaver.Data _prev;
		private float _duration;

		private void Start()
		{
            ////todo comment: зачем нужны эти проверки?
            // Если отказ, то дальше воспроизводить нечего. Update() упадет сразу. 
            if (!TryGetComponent(out _save) || _save.Records.Count == 0)
			{
				Debug.LogError("Records incorrect value", this);
                //todo comment: Для чего выключается этот компонент?
                // Update() упадет сразу, если продолжить 
                enabled = false;
			}
		}

		private void Update()
		{
			var curr = _save.Records[_index];
            //todo comment: Что проверяет это условие (с какой целью)? 
            //Дошло ли игровое время до метки следующего кадра, если да, то переключаемся на следующий кадр

            if (Time.time > curr.Time)
			{
				_prev = curr;
				_index++;
				//todo comment: Для чего нужна эта проверка?
				//Проверяет, дошли ли мы до конца всей записи. если да, то конец выполнения кода
				if (_index >= _save.Records.Count)
				{
					enabled = false;
					Debug.Log($"<b>{name}</b> finished", this);
				}
			}
			//todo comment: Для чего производятся эти вычисления (как в дальнейшем они применяются)?
			//нормализует кадры при разных FPS. Чтобы объект двигался равномерно по времени (а не по кадрам) при разных FPS.
			var delta = (Time.time - _prev.Time) / (curr.Time - _prev.Time);
			//todo comment: Зачем нужна эта проверка?
			//  Защищает от деления на ноль
			if (float.IsNaN(delta)) delta = 0f;
            //todo comment: Опишите, что происходит в этой строчке так подробно, насколько это возможно
            //transform.position — Unity записывает новый Vector3 в transform компонента. Это не перемещение через физику — прямое задание позиции: на этом кадре объект телепортируется в интерполированную точку.
            //Vector3.Lerp — метод для линейной интерполяции. Проще говоря, он вычисляет промежуточную точку между двумя другими точками (векторами).
            //_prev.Position и curr.Position — это два вектора, между которыми нужно найти промежуточную точку. _prev — прошлое (или начальное) положение, curr — текущее (или конечное).
            //delta — это параметр, который контролирует, насколько мы продвинемся от _prev к curr за один шаг. 
            //transform.position = Vector3.Lerp(_prev.Position, curr.Position, delta); Возвращает вектор, который находится на прямой линии между _prev и curr на расстоянии, заданном delta.
            transform.position = Vector3.Lerp(_prev.Position, curr.Position, delta);
		}
	}
}