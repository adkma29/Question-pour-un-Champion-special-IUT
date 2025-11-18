# 🎮 INSTALLATION AUTO-GÉNÉRATION PSEUDO - QUIZ VR
**⏰ 5H AVANT LANCEMENT - SOLUTION D'URGENCE**

---

## 📋 FICHIERS CRÉÉS/MODIFIÉS

### ✅ Nouveaux Scripts
1. **PseudoAutoGenerator.cs** - Génère automatiquement un pseudo + ID
2. **AfficheurPseudoGenere.cs** - Affiche le pseudo pendant 3 secondes (optionnel)

### 🔧 Scripts Modifiés
1. **GestionnaireQuestions.cs** - Méthode `StartGame()` modifiée pour auto-génération

---

## 🛠️ ÉTAPES D'INSTALLATION DANS UNITY

### 1️⃣ Créer un GameObject pour le générateur
```
Hiérarchie → Clic droit → Create Empty
Nom : "PseudoAutoGenerator"
```

### 2️⃣ Ajouter le script PseudoAutoGenerator
```
Inspector → Add Component → PseudoAutoGenerator
```

### 3️⃣ Assigner les références OBLIGATOIRES
```
✅ GestionnaireQuestions → Glisser le GameObject qui a le script GestionnaireQuestions
```

### 4️⃣ [OPTIONNEL] Créer l'affichage du pseudo généré

#### A. Créer le panel d'affichage
```
Canvas → Clic droit → UI → Panel
Nom : "PanelPseudoGenere"
```

#### B. Configuration du Panel
```
RectTransform :
- Anchor : Stretch
- Position : (0, 0, 0)
- Scale : (1, 1, 1)

Image (Background) :
- Color : Noir avec Alpha = 200 (fond semi-transparent)
```

#### C. Ajouter un TextMeshPro pour le pseudo
```
PanelPseudoGenere → Clic droit → UI → Text - TextMeshPro
Nom : "TextePseudo"
Position : (0, 50, 0)
Taille : Width 600, Height 100
Police : Taille 36, Bold, Centré
Texte par défaut : "Votre pseudo : [EN ATTENTE]"
```

#### D. Ajouter un TextMeshPro pour l'ID
```
PanelPseudoGenere → Clic droit → UI → Text - TextMeshPro
Nom : "TexteID"
Position : (0, -50, 0)
Taille : Width 700, Height 150
Police : Taille 32, Centré
Texte par défaut : "ID Participant : [EN ATTENTE]"
```

#### E. Créer le GameObject afficheur
```
Hiérarchie → Clic droit → Create Empty
Nom : "AfficheurPseudoGenere"
```

#### F. Ajouter le script AfficheurPseudoGenere
```
Inspector → Add Component → AfficheurPseudoGenere
```

#### G. Assigner les références de l'afficheur
```
✅ Panel Affichage Pseudo → Glisser "PanelPseudoGenere"
✅ Texte Pseudo → Glisser "TextePseudo"
✅ Texte Id Participant → Glisser "TexteID"
⏱️ Duree Affichage → 3 (secondes)
```

#### H. Lier l'afficheur au générateur
```
Sélectionner "PseudoAutoGenerator" dans la hiérarchie
Inspector → PseudoAutoGenerator (Script)
✅ Afficheur Pseudo → Glisser "AfficheurPseudoGenere"
```

### 5️⃣ Désactiver les anciens panels (IMPORTANT !)
```
Dans la hiérarchie, trouver et DÉSACTIVER (décocher) :
❌ panelCreationPseudo
❌ panelInfoParticipant
❌ TouchScreenKeyboard (si présent)
```

---

## 🔍 VÉRIFICATION AVANT BUILD

### ✅ Checklist
- [ ] PseudoAutoGenerator créé et a la référence GestionnaireQuestions
- [ ] (Optionnel) AfficheurPseudoGenere créé avec ses 3 références
- [ ] panelCreationPseudo désactivé
- [ ] panelInfoParticipant désactivé
- [ ] Bouton "Jouer" de l'écran d'accueil appelle bien `StartGame()`

### 🧪 Test en Editor (si XR Simulator activé)
```
1. Play
2. Cliquer sur "Jouer"
3. Vérifier dans Console :
   - "🎲 PSEUDO GÉNÉRÉ : [MotNC][Numéro]"
   - "🎟️ ID PARTICIPANT : [4 chiffres]"
   - "✅ Données sauvegardées dans PlayerPrefs"
   - "🚀 Lancement du quiz..."
```

---

## 📱 BUILD ET TEST SUR QUEST 2

### 1. Build l'application
```
File → Build Settings → Build
```

### 2. Installer sur Quest 2
```
Copier l'APK vers Quest 2
Installer via SideQuest ou adb
```

### 3. Vérifier les logs dans Meta Quest Developer Hub
```
Chercher dans les logs :
✅ "🎲 PSEUDO GÉNÉRÉ"
✅ "🎟️ ID PARTICIPANT"
✅ "📺 Affichage du pseudo" (si afficheur activé)
✅ "🚀 Lancement du quiz"
```

---

## 🎯 FORMAT DES PSEUDOS GÉNÉRÉS

### Exemples réels
```
Cagou42      → Oiseau endémique + numéro
Niaouli17    → Arbre + numéro
Roussette88  → Chauve-souris + numéro
Kaori5       → Grand arbre + numéro
Dugong99     → Mammifère marin + numéro
```

### 60 mots possibles
**30 animaux** : Cagou, Notou, Roussette, Dugong, Tricot, Baleine, Tortue, Requin, Raie, Gecko, Scinque, Perruche, Pigeon, Corbeau, Salangane, Noddi, Heron, Aigrette, Crabe, Bernard, Nautile, Poulpe, Seiche, Murene, Poisson, Labre, Perroquet, Papillon, Cigale, Mante

**30 plantes** : Niaouli, Kaori, Banian, Cocotier, Pandanus, Bougainvillier, Hibiscus, Frangipanier, Araucaria, Pinus, Fougere, Palmier, Bambou, Orchidee, Flamboyant, Manguier, Papayer, Bananier, Arecaceae, Cycas, Eucalyptus, Acacia, Grevillea, Callistemon, Melaleuca, Leptospermum, Banksia, Casuarina, Metrosideros, Tristaniopsis

**Numéros** : 1 à 99

**Format** : `[Mot][Numéro]` (ex: `Cagou42`)

---

## 💾 DONNÉES SAUVEGARDÉES

### PlayerPrefs
```
PseudoJoueur → String (ex: "Cagou42")
IDParticipant → Int (ex: 7834)
```

### Base de données PHP/MySQL
```
Envoyé via APIManager.EnvoyerScoreRoutine() :
- pseudo : [PseudoJoueur]
- id_participant : [IDParticipant]
- score : [Score du quiz]
```

---

## 🆘 DÉPANNAGE

### ❌ Le pseudo ne se génère pas
**Vérifier :**
- Console : Chercher "❌ PseudoAutoGenerator NON TROUVÉ"
- Unity : Vérifier que le GameObject "PseudoAutoGenerator" existe
- Unity : Vérifier que la référence GestionnaireQuestions est assignée

### ❌ L'affichage ne s'affiche pas
**C'est normal si :**
- Vous n'avez pas créé l'afficheur (il est optionnel)
- Le quiz démarre directement sans affichage

**Si vous l'avez créé :**
- Vérifier que AfficheurPseudo est assigné dans PseudoAutoGenerator
- Vérifier les 3 références dans AfficheurPseudoGenere
- Console : Chercher "⚠️ Pas d'afficheur assigné"

### ❌ Le quiz ne démarre pas
**Vérifier :**
- Console : Chercher "❌ ERREUR : GestionnaireQuestions non assigné"
- Unity : Assigner la référence dans PseudoAutoGenerator

### 🔍 Logs importants dans Meta Quest Developer Hub
```
✅ OK : 
   "🎲 PSEUDO GÉNÉRÉ : [...]"
   "✅ Données sauvegardées dans PlayerPrefs"
   "🚀 Lancement du quiz..."

❌ PROBLÈME :
   "❌ [GestionnaireQuestions] PseudoAutoGenerator NON TROUVÉ"
   "❌ ERREUR : GestionnaireQuestions non assigné"
```

---

## 🎊 AVANTAGES DE LA SOLUTION

### ✅ Plus de problème de validation
- Pas de bouton à appuyer
- Pas de clavier VR
- Pas d'interaction complexe

### ✅ Culturel et fun
- Pseudos basés sur la faune/flore de NC
- Reconnaissables et mémorables
- Participants peuvent noter leur ID pour le tirage

### ✅ Simple et rapide
- 1 clic sur "Jouer" → Pseudo généré → Quiz démarre
- 3 secondes d'affichage (optionnel)
- Aucune manipulation supplémentaire

### ✅ Garantit la sauvegarde
- Pseudo + ID toujours sauvegardés
- Compatible avec la base de données existante
- Tirage au sort fonctionnel

---

## ⏰ TEMPS ESTIMÉ D'INSTALLATION

**Sans afficheur (minimum)** : 5 minutes
- Créer GameObject
- Ajouter script
- Assigner référence
- Désactiver anciens panels

**Avec afficheur (recommandé)** : 15 minutes
- Tout ce qui précède +
- Créer UI Panel
- Créer 2 TextMeshPro
- Configurer afficheur
- Assigner 4 références

---

## 📞 BESOIN D'AIDE ?

**Console logs** : Tous les messages importants commencent par des emojis :
- 🎲 🎟️ → Génération
- 📺 → Affichage
- 🚀 → Lancement quiz
- ✅ → Succès
- ❌ ⚠️ → Erreurs/Avertissements

**Meta Quest Developer Hub** : C'est là que vous verrez les logs VR, pas dans Unity Editor !

---

**🎮 BONNE CHANCE POUR LE LANCEMENT ! 🚀**
