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

    // le cadre où afficher l'icône (l'objet Image du prefab)
    public Image iconImage;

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

    // reçoit l'icône de la fiche et l'affiche dans le cadre
    public void SetIcon(Sprite icon)
    {
        iconImage.sprite = icon;
    }
}
