using UnityEngine;

namespace DefaultNamespace
{
	
	[RequireComponent(typeof(PositionSaver))]
	public class EditorMover : MonoBehaviour
	{
		private PositionSaver _save;
		private float _currentDelay;

        //todo comment: Что произойдёт, если _delay > _duration?
        //_duration - это отчет времени, а _delay позволяет регистрировать изменения объекта, если _delay > _duration, то мы зарегистрируем только 1 раз.
        [SerializeField, Range(0.2f, 1f)]
		private float _delay = 0.5f;
        [SerializeField, Min (0.2f)]
        private float _duration = 5f;

		private void Start()
		{
            //todo comment: Почему этот поиск производится здесь, а не в начале метода Update?
            // Потому что мы не хотим производить поиск каждый кадр, хватит и одного раза при запуске
            _save = GetComponent<PositionSaver>();
			_save.Records.Clear();
			if (_delay> _duration)
                _duration= _delay*5;
        }

		private void Update()
		{
			_duration -= Time.deltaTime;
			if (_duration <= 0f)
			{
				enabled = false;
				Debug.Log($"<b>{name}</b> finished", this);
				return;
			}

            //todo comment: Почему не написать (_delay -= Time.deltaTime;) по аналогии с полем _duration?
            // Тогда бы if (_currentDelay <= 0f) срабатывала бы каждый кадр, а _delay был бы отрицательным постоянно. В теории можно было бы написать, но тогда надо поменять _currentDelay = _delay; на _delay = 0.5f;
            _currentDelay -= Time.deltaTime;
			if (_currentDelay <= 0f)
			{
				_currentDelay = _delay;
				_save.Records.Add(new PositionSaver.Data
				{
					Position = transform.position,
                    //todo comment: Для чего сохраняется значение игрового времени?
                    //Чтобы при загрузке сохранённого состояния корректно восстановить хронологию событий.
                    Time = Time.time,
				});
			}
		}
	}
}