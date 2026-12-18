# 🎮 The Last Revolution – Escape Room

## GitHub Repository

The source code and Unity project are available on GitHub:

[The Last Revolution – Escape Room](https://github.com/ilhamaboulkanatir1-cyber/The-Last-Revolution-Escape-Room)


## 1. Présentation du projet

**The Last Revolution** est un jeu vidéo 3D de type *Escape Room*, développé avec le moteur **Unity 6.3 LTS** et le langage de programmation **C#**.

Le joueur se retrouve dans une pièce fermée contenant plusieurs objets interactifs, des énigmes et des mécanismes de verrouillage.

Pour réussir à s'échapper, il doit explorer l'environnement, collecter des clés, découvrir un code secret, ouvrir des meubles et résoudre les différentes étapes du jeu.

Le projet met en pratique plusieurs concepts du développement de jeux vidéo 3D, notamment la programmation orientée objet, les interactions, les animations, la gestion des objets et les interfaces utilisateur.

---

## 2. Objectifs du projet

Les principaux objectifs de ce projet sont :

- Concevoir un environnement 3D interactif avec Unity.
- Développer un système de déplacement à la première personne.
- Programmer les interactions entre le joueur et les objets.
- Mettre en place un système de récupération et de gestion des clés.
- Développer un mécanisme de verrouillage avec un clavier numérique (Keypad).
- Créer des animations pour l'ouverture des meubles et des portes.
- Ajouter des effets sonores pour améliorer l'expérience de jeu.
- Concevoir une interface utilisateur pour afficher les informations et le message de victoire.

---

## 3. Scénario et déroulement du jeu

Le joueur commence son aventure dans une pièce fermée. Il doit accomplir plusieurs étapes pour trouver la clé finale et atteindre la sortie.

### Étape 1 : Explorer la pièce

Le joueur explore l'environnement en vue à la première personne afin de repérer les objets interactifs et les indices nécessaires à sa progression.

### Étape 2 : Trouver la première clé

Le joueur doit localiser et récupérer une petite clé appelée `ChestKey`.

Cette clé est ajoutée à son inventaire et lui permet de déverrouiller le coffre.

### Étape 3 : Ouvrir le coffre

Le joueur se dirige vers le coffre et appuie sur la touche d'interaction.

Le système vérifie si l'inventaire contient la petite clé.

- Si la clé est disponible, elle est consommée.
- Le coffre s'ouvre grâce à une animation.
- Le livre caché à l'intérieur devient visible.

### Étape 4 : Découvrir le code secret

Le joueur interagit avec le livre pour afficher son contenu.

Une interface de lecture apparaît et présente un indice contenant le code secret :

**Code secret : 2580**

Le joueur peut fermer le livre avec la touche `Échap`.

### Étape 5 : Utiliser le Keypad

Le joueur se dirige vers le clavier numérique et appuie sur `E` pour l'activer.

Il doit saisir le code `2580`, puis appuyer sur `Entrée` pour le valider.

Deux situations sont possibles :

- **Code incorrect :** le système affiche un message d'erreur et permet au joueur de réessayer.
- **Code correct :** un son de confirmation est joué et l'armoire principale s'ouvre automatiquement.

### Étape 6 : Récupérer la clé de sortie

Après l'ouverture de l'armoire, le joueur découvre une deuxième clé appelée `ExitKey`.

Il doit interagir avec cette clé pour la récupérer.

La clé est ensuite ajoutée à l'inventaire.

### Étape 7 : Ouvrir la porte de sortie

Le joueur se dirige vers la porte finale et utilise la clé de sortie.

Si la clé est présente dans l'inventaire, le système autorise l'ouverture de la porte.

Une animation d'ouverture est déclenchée et l'interface de victoire apparaît.

### Étape 8 : Terminer le jeu

Le joueur découvre un message confirmant la réussite de sa mission.

**FÉLICITATIONS ! VOUS AVEZ RÉUSSI À VOUS ÉCHAPPER !**

---

## 4. Technologies et outils utilisés

| Technologie / Outil | Utilisation |
|---|---|
| Unity 6.3 LTS | Création de l'environnement 3D et développement du jeu |
| C# | Programmation des scripts et des interactions |
| Visual Studio | Écriture et modification du code C# |
| Unity Audio System | Gestion des effets sonores |
| Unity UI | Création des interfaces utilisateur |
| Unity Physics | Détection des objets et gestion des collisions |

---

## 5. Architecture du projet

Le projet est organisé autour de plusieurs éléments principaux :

### 5.1. Système du joueur

Le joueur utilise une caméra à la première personne pour explorer la pièce.

Les scripts responsables de son fonctionnement sont :

- `PlayerMovement.cs` : contrôle le déplacement du joueur.
- `MouseLook.cs` : permet de contrôler l'orientation de la caméra avec la souris.
- `PlayerInteraction.cs` : détecte les objets interactifs situés devant le joueur.

### 5.2. Système d'interaction

Le projet utilise une interface C# appelée `IInteractable`.

Cette interface définit une méthode commune :

```csharp
public interface IInteractable
{
    void Interact();
}
```

Les objets interactifs implémentent cette interface afin de définir leur propre comportement.

Par exemple :
- Une clé peut être récupérée.
- Un coffre peut être ouvert.
- Un livre peut être consulté.
- Une porte peut être déverrouillée.

Cette approche permet d'utiliser un système d'interaction commun pour différents objets.

### 5.3. Système d'inventaire

Le script `Inventory.cs` permet de gérer les objets récupérés par le joueur.

Il utilise une structure de données `Dictionary<string, int>` pour stocker les objets et leurs quantités.

Les principales opérations sont :

- `AddItem()` : ajouter un objet à l'inventaire.
- `HasItem()` : vérifier si un objet est disponible.
- `RemoveItem()` : retirer un objet de l'inventaire.

L'inventaire est utilisé pour vérifier si le joueur possède les clés nécessaires à sa progression.

---

## 6. Description des scripts principaux

| Script | Rôle |
|---|---|
| `IInteractable.cs` | Définit l'interface commune des objets interactifs. |
| `PlayerMovement.cs` | Gère le déplacement du joueur. |
| `MouseLook.cs` | Gère la rotation de la caméra. |
| `PlayerInteraction.cs` | Détecte les objets interactifs avec un Raycast. |
| `Inventory.cs` | Gère les objets collectés par le joueur. |
| `ChestKey.cs` | Gère la récupération de la clé du coffre. |
| `TreasureChestInteraction.cs` | Vérifie la présence de la clé et déclenche l'ouverture du coffre. |
| `Note.cs` | Gère l'ouverture et la fermeture du livre. |
| `Keypad.cs` | Permet de saisir et de vérifier le code secret. |
| `CabinetController.cs` | Contrôle l'animation d'ouverture des portes de l'armoire. |
| `ExitKey.cs` | Gère la récupération de la clé de sortie. |
| `ExitDoor.cs` | Vérifie la clé de sortie et contrôle l'ouverture de la porte finale. |

---

## 7. Fonctionnement technique

### 7.1. Détection des objets interactifs

Le script `PlayerInteraction.cs` utilise un **Raycast** pour détecter les objets situés devant la caméra du joueur.

Lorsqu'un objet est détecté, le système vérifie s'il possède l'interface `IInteractable`.

Si l'objet est interactif et que le joueur appuie sur `E`, sa méthode `Interact()` est exécutée.

### 7.2. Gestion des clés

Les clés sont ajoutées à l'inventaire lors de leur récupération.

Le système utilise des identifiants pour différencier les objets :

- `SmallKey` : clé utilisée pour ouvrir le coffre.
- `ExitKey` : clé utilisée pour ouvrir la porte de sortie.

Avant chaque déverrouillage, le système vérifie la présence de la clé correspondante.

### 7.3. Ouverture du coffre et de l'armoire

Le script `CabinetController.cs` utilise les rotations des objets `Transform` pour animer l'ouverture des portes.

L'animation est réalisée avec une Coroutine et la méthode `Quaternion.Slerp()` afin d'obtenir une transition progressive entre la position initiale et la position finale.

### 7.4. Fonctionnement du Keypad

Le script `Keypad.cs` permet au joueur de saisir un code numérique.

Le code saisi est comparé au code secret `2580`.

Si le code est incorrect, la saisie est réinitialisée et le joueur peut réessayer.

Si le code est correct, le système déclenche l'ouverture de l'armoire principale.

### 7.5. Gestion de la porte finale

Le script `ExitDoor.cs` vérifie si le joueur possède la clé de sortie.

Si la condition est remplie, les portes s'ouvrent et le panneau de victoire est affiché.

---

## 8. Interfaces utilisateur et effets sonores

Le projet comprend plusieurs éléments d'interface et effets sonores :

### Interfaces utilisateur

- **BookPanel :** affiche le contenu du livre et le code secret.
- **VictoryPanel :** affiche un message lorsque le joueur réussit à s'échapper.

### Effets sonores

Plusieurs sons sont intégrés pour accompagner les interactions :

- Son d'ouverture du livre.
- Son de pression des touches du Keypad.
- Son de confirmation du code correct.
- Son de récupération de la clé.
- Son de victoire.

Ces effets permettent de donner un retour sonore aux actions du joueur.

---

## 9. Commandes du jeu

| Touche | Action |
|---|---|
| Z / Q / S / D ou touches configurées | Déplacement du joueur |
| Souris | Orientation de la caméra |
| E | Interagir avec les objets |
| Échap | Fermer le livre ou désactiver le Keypad |
| 0 à 9 | Saisir le code secret |
| Entrée | Valider le code |
| Retour arrière | Effacer le dernier chiffre |

---

## 10. Installation et lancement du projet

### Prérequis

- Unity Hub.
- Unity 6.3 LTS.
- Visual Studio avec les outils de développement Unity.

### Étapes d'installation

1. Télécharger ou cloner le dépôt GitHub.
2. Ouvrir Unity Hub.
3. Cliquer sur **Add Project**.
4. Sélectionner le dossier du projet.
5. Ouvrir le projet avec Unity 6.3 LTS.
6. Ouvrir la scène principale `The Last Revolution`.
7. Cliquer sur **Play** pour lancer le jeu.

---

## 11. Tests et vérifications

Les principales fonctionnalités à tester sont :

- Déplacement et orientation du joueur.
- Détection des objets interactifs.
- Récupération des clés.
- Vérification de la présence des clés dans l'inventaire.
- Ouverture du coffre.
- Affichage et fermeture du livre.
- Validation du code correct `2580`.
- Gestion des codes incorrects.
- Ouverture de l'armoire principale.
- Récupération de la clé de sortie.
- Déverrouillage de la porte finale.
- Affichage du message de victoire.
- Lecture des effets sonores.

---

## 12. Difficultés techniques rencontrées

Durant le développement, plusieurs aspects techniques ont nécessité des ajustements :

- Mise en place d'un système d'interaction commun avec `IInteractable`.
- Configuration des Colliders pour détecter correctement les objets.
- Attribution des références entre les scripts dans l'Inspector de Unity.
- Gestion de plusieurs objets utilisant le même contrôleur d'ouverture.
- Correction des références du Keypad pour garantir l'ouverture de l'armoire principale.
- Gestion des états d'activation et de désactivation du Keypad.
- Synchronisation de l'affichage du livre avec l'ouverture du coffre.

Ces ajustements ont permis d'améliorer la cohérence du fonctionnement du jeu.

---

## 13. Conclusion

**The Last Revolution** est un projet pratique permettant de découvrir et d'appliquer les différentes étapes de création d'un jeu vidéo 3D avec Unity et C#.

Il combine la conception d'un environnement interactif, la programmation orientée objet, la gestion des collisions, les animations, les interfaces utilisateur et les effets sonores.

Ce projet représente une mise en pratique des compétences acquises en développement et en programmation dans un environnement 3D.

---

## 14. Auteur

**Projet réalisé dans le cadre d'un travail académique.**

- **Nom du projet :** The Last Revolution
- **Type :** Escape Room 3D
- **Moteur :** Unity 6.3 LTS
- **Langage :** C# 
## Known Bugs

- No blocking bugs have been identified at the time of writing.
- Any issue discovered during the final testing will be documented here.