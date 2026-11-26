using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CounterView : MonoBehaviour
{
    [SerializeField] private Counter _counter;

    [SerializeField]  private TMP_Text _counterText;

    private void Awake()
    {
        if (_counterText == null)
            _counterText = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        _counter.CountChanged += DisplayCount;
    }

    private void OnDisable()
    {
        _counter.CountChanged -= DisplayCount;
    }

    public void DisplayCount()
    {
        _counterText.text = _counter.Count.ToString();
    }
}
