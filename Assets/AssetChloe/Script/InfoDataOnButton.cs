using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

// besoin d'un composant bouton
[RequireComponent (typeof(Button))]
public class InfoDataOnButton : MonoBehaviour
{
    Button _button;

    // le texte en lui-même (différent du composant du texte)
    public string textInfo;
    public UnityEvent<string> OnButtonClicked = new UnityEvent<string>();

    // va chercher le bouton pour lancer l'évènement onClick
    private void OnEnable()
    {
        if(_button == null)
            _button = GetComponent<Button>();

        _button.onClick.AddListener(OnClick);
    }

    // 1 click = 1 action
    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnClick);
    }

    // prévient le menu manager qu'on a cliqué pour afficher le texte
    private void OnClick()
    {
        OnButtonClicked.Invoke(textInfo);
    }
}
