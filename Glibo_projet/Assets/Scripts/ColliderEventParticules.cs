using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using ColliderEventSystem;

/// <summary>
/// Permet aux Collider Event de réagir aux particules.
/// À placer sur l'objet racine du projectile (celui qui a le Rigidbody) ET sur l'objet qui a le collider.
///
/// Le script trouve TOUS les Collider Event sur lui-même et dans ses enfants
/// (ou, s'il n'y en a aucun, dans ses parents).
/// Chaque Collider Event est déclenché seulement si le tag du système de particules
/// fait partie de ses Required Tags. Un Collider Event sans Required Tags réagit à toutes les particules.
///
/// Exemple : système de particules A taggé « BallonBonus », système B taggé « BallonMalus »,
/// et deux Collider Event sur le projectile, chacun avec son Required Tag et ses propres actions.
///
/// Le système de particules doit avoir le module Collision avec « Send Collision Messages » coché.
/// </summary>
public class ColliderEventParticules : MonoBehaviour
{
    [Tooltip("Affiche un message dans la console à chaque particule reçue (pour déboguer).")]
    public bool afficherContacts = true;

    private ColliderEvent[] colliderEvents;

    private static readonly FieldInfo ChampObjetTouche =
        typeof(ColliderEventBase).GetField("collidingObject", BindingFlags.Instance | BindingFlags.NonPublic);
    private static readonly MethodInfo MethodeDemarrer =
        typeof(ColliderEventBase).GetMethod("BeginChecking", BindingFlags.Instance | BindingFlags.NonPublic);

    // Évite de déclencher deux fois le même Collider Event dans la même image
    // (script présent sur le parent et sur l'enfant, ou plusieurs particules en même temps).
    private static int imageCourante = -1;
    private static readonly HashSet<ColliderEvent> DejaDeclenches = new HashSet<ColliderEvent>();

    private void Awake()
    {
        colliderEvents = GetComponentsInChildren<ColliderEvent>(true);
        if (colliderEvents.Length == 0) colliderEvents = GetComponentsInParent<ColliderEvent>(true);

        if (colliderEvents.Length == 0)
            Debug.LogWarning(name + " : aucun Collider Event trouvé sur cet objet, ses enfants ou ses parents.", this);
    }

    // Appelé par Unity quand une particule touche un collider de cet objet.
    // « other » est le GameObject du système de particules.
    private void OnParticleCollision(GameObject other)
    {
        if (afficherContacts)
            Debug.Log(name + " a reçu une particule de " + other.name + " (tag : " + other.tag + ")", this);

        if (Time.frameCount != imageCourante)
        {
            imageCourante = Time.frameCount;
            DejaDeclenches.Clear();
        }

        foreach (ColliderEvent colliderEvent in colliderEvents)
        {
            if (colliderEvent == null || !colliderEvent.isActiveAndEnabled) continue;
            if (!TagAccepte(colliderEvent, other)) continue;
            if (!DejaDeclenches.Add(colliderEvent)) continue;

            ChampObjetTouche.SetValue(colliderEvent, other);
            MethodeDemarrer.Invoke(colliderEvent, null);
        }
    }

    // Respecte le champ Required Tags de chaque Collider Event.
    private static bool TagAccepte(ColliderEvent colliderEvent, GameObject other)
    {
        string[] tags = colliderEvent.requiredTags;
        if (tags == null || tags.Length == 0) return true;

        foreach (string tag in tags)
        {
            if (!string.IsNullOrEmpty(tag) && other.CompareTag(tag)) return true;
        }

        return false;
    }
}
