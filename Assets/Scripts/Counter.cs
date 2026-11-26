using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class Counter : MonoBehaviour
{
    [SerializeField] private float _elapsedTime = 0.5f;
    [SerializeField] private InputReader _inputReader;

    private Coroutine _coroutine;
    private bool _isStopped = false;

    public int Count { get; private set; }

    public event UnityAction CountChanged;

    private void Start()
    {
        _coroutine = StartCoroutine(IncreaseCount(_elapsedTime));
    }

    private void OnEnable()
    {
        _inputReader.LeftMouseButtonClicked += TogglePause;
    }

    private void OnDisable()
    {
        _inputReader.LeftMouseButtonClicked -= TogglePause;
    }

    public void Stop()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);
    }

    private IEnumerator IncreaseCount(float delay)
    {
        var wait = new WaitForSeconds(delay);

        while (enabled)
        {
            if (_isStopped != true)
            {
                this.Count++;
                CountChanged?.Invoke();
            }

            yield return wait;
        }
    }

    private void TogglePause()
    {
        _isStopped = !_isStopped;
    }
}
