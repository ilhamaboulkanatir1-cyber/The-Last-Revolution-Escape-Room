# 🎮 The Last Revolution – Escape Room

**Un jeu 3D d'exploration, d'énigmes et d'interaction développé avec Unity et C#.**

## 1. Présentation du projet

**The Last Revolution** est un jeu vidéo 3D de type Escape Room. Le joueur se retrouve dans une pièce fermée et doit explorer son environnement, récupérer des clés, découvrir un code secret et résoudre plusieurs énigmes pour réussir à s'échapper.

Le jeu propose une expérience à la première personne avec des objets interactifs, des mécanismes de verrouillage, des animations et des effets sonores.

## 2. Objectifs du projet

- Concevoir un environnement 3D interactif.
- Développer un système de déplacement à la première personne.
- Programmer les interactions entre le joueur et les objets.
- Créer un système d'inventaire pour gérer les clés.
- Mettre en place un clavier numérique.
- Réaliser des animations d'ouverture des portes et des meubles.
- Ajouter une interface utilisateur, un chronomètre et des effets sonores.

## 3. Scénario et déroulement du jeu

Le joueur doit suivre plusieurs étapes pour trouver la clé finale :

1. Explorer la pièce et trouver la petite clé.
2. Utiliser cette clé pour ouvrir le coffre.
3. Découvrir un livre contenant le code secret **2580**.
4. Utiliser le Keypad pour ouvrir l'armoire.
5. Récupérer la clé de sortie.
6. Utiliser cette clé pour ouvrir la porte finale.
7. Afficher le message de victoire et terminer le jeu.

## 4. Technologies utilisées

- **Unity 6.3 LTS :** création de l'environnement 3D.
- **C# :** programmation des scripts et des interactions.
- **Visual Studio :** écriture et modification du code.
- **Unity Physics :** détection des objets et collisions.
- **Unity UI / TextMeshPro :** création des interfaces.
- **Unity Audio System :** gestion des effets sonores.

## 5. Scripts principaux

- `PlayerMovement.cs` : contrôle le déplacement du joueur.
- `MouseLook.cs` : contrôle l'orientation de la caméra.
- `PlayerInteraction.cs` : détecte les objets interactifs avec un Raycast.
- `IInteractable.cs` : définit le système commun d'interaction.
- `Inventory.cs` : gère les clés récupérées.
- `ChestKey.cs` : gère la récupération de la clé du coffre.
- `TreasureChestInteraction.cs` : contrôle l'ouverture du coffre.
- `Note.cs` : gère l'affichage du livre et du code secret.
- `Keypad.cs` : vérifie le code numérique.
- `CabinetController.cs` : contrôle l'ouverture de l'armoire.
- `ExitKey.cs` : gère la récupération de la clé de sortie.
- `ExitDoor.cs` : contrôle l'ouverture de la porte finale.
- `TimerManager.cs` : gère le chronomètre.
- `RestartManager.cs` : permet de recommencer le jeu.

## 6. Commandes du jeu

- **Z / Q / S / D :** déplacement du joueur.
- **Souris :** orientation de la caméra.
- **E :** interagir avec les objets.
- **Échap :** fermer le livre ou quitter l'interface du Keypad.
- **0 à 9 :** saisir le code secret.
- **Entrée :** valider le code.
- **Retour arrière :** supprimer le dernier chiffre.
- **R :** redémarrer le jeu.

## 7. Interface utilisateur et sons

Le jeu comprend plusieurs éléments :

- **BookPanel :** affiche le livre et le code secret.
- **VictoryPanel :** affiche le message de réussite.
- **InteractionPrompt :** indique au joueur quand il peut interagir.
- **TimerText :** affiche le temps écoulé.

Des effets sonores accompagnent les interactions, l'ouverture des objets, la validation du code et la réussite finale.

## 8. Installation et lancement

### Prérequis
- Unity Hub.
- Unity 6.3 LTS.
- Visual Studio.

### Étapes
1. Télécharger le projet depuis GitHub.
2. Ouvrir Unity Hub.
3. Cliquer sur **Add Project**.
4. Sélectionner le dossier du projet.
5. Ouvrir le projet avec Unity 6.3 LTS.
6. Ouvrir la scène principale.
7. Cliquer sur **Play** pour lancer le jeu.

## 9. Points de test et vérifications

Les huit tests suivants ont été réalisés avec succès.

### Test 1 : Interaction Prompt
**Résultat : RÉUSSI**

Vérification de l'apparition du message « Press E » à proximité des objets interactifs et de sa disparition lorsque le joueur s'éloigne ou regarde ailleurs.

### Test 2 : Portes et clés
**Résultat : RÉUSSI**

Vérification que chaque porte nécessite la clé correspondante et que la petite clé ne permet pas d'ouvrir la porte finale.

### Test 3 : Animation des portes
**Résultat : RÉUSSI**

Vérification que plusieurs pressions sur E pendant l'animation ne perturbent pas l'ouverture.

### Test 4 : Keypad
**Résultat : RÉUSSI**

Vérification du refus des codes incorrects et de l'ouverture de l'armoire avec le code correct 2580.

### Test 5 : Écran de victoire et chronomètre
**Résultat : RÉUSSI**

Vérification de l'affichage du chronomètre, de son arrêt à la fin du jeu et de l'apparition de l'écran de victoire.

### Test 6 : Durée d'ouverture des portes
**Résultat : RÉUSSI**

Vérification d'une durée d'ouverture d'une seconde à 30 FPS et à 144 FPS.

### Test 7 : Références manquantes dans l'Inspector
**Résultat : RÉUSSI**

Vérification de l'affichage des messages d'erreur dans la Console lorsque des références sont manquantes.

### Test 8 : Redémarrage du jeu
**Résultat : RÉUSSI**

Vérification du redémarrage avec R, de la réinitialisation de l'inventaire et du retour des clés à leurs positions initiales.

## 10. Difficultés rencontrées

Durant le développement, plusieurs difficultés ont été rencontrées :

- Configuration des interactions et des Colliders.
- Gestion des clés et de l'inventaire.
- Liaison des références entre les scripts dans l'Inspector.
- Correction du fonctionnement du Keypad.
- Gestion des animations des portes.
- Synchronisation des interfaces et des événements du jeu.

Ces difficultés ont été corrigées progressivement pendant le développement et les tests.

## 11. Bugs connus

Aucun bug bloquant n'a été identifié après les tests réalisés.

## 12. Conclusion

**The Last Revolution** est un projet qui m'a permis de mettre en pratique mes connaissances en Unity et en C# à travers la création d'un jeu 3D interactif.

Ce travail m'a permis de découvrir et d'appliquer plusieurs concepts : la programmation orientée objet, les interactions, les animations, la gestion des objets, les interfaces utilisateur et les effets sonores.

## 13. Auteur et informations du projet

- **Nom du projet :** The Last Revolution – Escape Room
- **Type :** Jeu 3D Escape Room
- **Moteur :** Unity 6.3 LTS
- **Langage :** C#
- **Année :** 2026

### GitHub Repository

Projet disponible sur GitHub :

https://github.com/ilhamaboulkanatir1-cyber/The-Last-Revolution-Escape-Room