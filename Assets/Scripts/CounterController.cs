using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CounterController : MonoBehaviour
{
    [SerializeField] private float _elapsedTime = 0.5f;

    private TMP_Text _counter;
    private int _count = 0;
    private Coroutine _coroutine;
    private bool _isStopped = false;

    private void Awake()
    {
        _counter = GetComponent<TMP_Text>();
    }

    // Start is called before the first frame update
    private void Start()
    {
        _coroutine = StartCoroutine(Counter(_elapsedTime));
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            _isStopped = !_isStopped;

        _counter.text = _count.ToString();
    }

    public void Stop()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);
    }

    private IEnumerator Counter(float delay)
    {
        var wait = new WaitForSeconds(delay);

        while (enabled)
        {
            if (_isStopped != true)
                _count++;

            yield return wait;
        }
    }
}
