using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class MenuManager : MonoBehaviour
{
    // permet d'afficher et de remplir les fiches infos dans l'inspector
    [System.Serializable]
    public class EPI_Data
    {
        public string name;
        [TextArea]
        public string info;
        public Sprite icon;
    }

    // permet d'avoir une liste vide prête à être remplie
    [SerializeField] List<EPI_Data> _EPI_Data = new List<EPI_Data>();

    // prend en compte le panneau pour afficher les infos
    [SerializeField] Image _info;

    // prend en compte le composant
    [SerializeField] TextMeshProUGUI _infoText;

    // prend en compte le préfab
    [SerializeField] GameObject _prefabBouton;

    // prend en compte la liste de préfabs
    [SerializeField] Transform _listPrefabTransform;

    private void Awake()
    {
        foreach (EPI_Data data in _EPI_Data)
        {
            // création des boutons en instantié dans la liste des boutons
            GameObject go = Instantiate(_prefabBouton ,_listPrefabTransform);
            // remplace le nom généric par le bon nom
            go.name = data.name;
            TextMeshProUGUI buttonText = go.GetComponentInChildren<TextMeshProUGUI>();
            buttonText.text = data.name;

            // associe le texte descriptif au bouton
            InfoDataOnButton idob =  go.GetComponent<InfoDataOnButton>();
            idob.textInfo = data.info;
            idob.SetIcon(data.icon);
            // appelle la méthode
            idob.OnButtonClicked.AddListener(DisplayInfoData);

        }
    }

    private void OnEnable()
    {
        _info.gameObject.SetActive(false);//cacher les infos au démarrage
    }

    // affiche le texte renseigné dans l'inspector
    private void DisplayInfoData(string p_textInfo)
    {
        _infoText.text = p_textInfo;
        _info.gameObject.SetActive(true);
    }
}


