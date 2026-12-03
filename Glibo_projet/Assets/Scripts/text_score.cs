using TMPro;
using UnityEngine;
using ColliderEventSystem;

[RequireComponent(typeof(TMP_Text))]
public class AfficherVariable : MonoBehaviour
{
    public IntVariable variable;
    public string prefixe = "Points : ";
    private TMP_Text texte;
    private int derniereValeur = int.MinValue;

    private void Awake()
    {
        texte = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if (variable == null) return;
        int valeur = variable.RuntimeValue;
        if (valeur == derniereValeur) return;
        derniereValeur = valeur;
        texte.text = prefixe + valeur;
    }
}