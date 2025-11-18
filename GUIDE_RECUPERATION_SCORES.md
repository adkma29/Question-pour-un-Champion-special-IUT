# 📋 Guide de Récupération des Scores

## 🎯 Vue d'ensemble

Après l'événement, tu récupères tous les scores stockés localement sur le Quest 2 et tu les importes dans ta base MySQL.

---

## 📱 Étape 1 : Récupérer le fichier depuis le Quest 2

### **Via USB (Méthode recommandée)**

1. **Branche le Quest 2** à ton PC avec le câble USB
2. **Autorise l'accès** sur le casque (message "Autoriser l'accès aux données")
3. **Ouvre l'Explorateur Windows**
4. **Navigue vers** :
   ```
   Quest 2 > Internal shared storage > Android > data > com.DefaultCompany.QP1CIUT > files > scores.json
   ```
   ⚠️ Note : `com.DefaultCompany.QP1CIUT` dépend du nom de ton projet Unity

5. **Copie le fichier** `scores.json` sur ton PC

---

## 💾 Étape 2 : Importer dans MySQL

### **Option A : Via le script PHP automatique** ⭐ (Recommandé)

1. **Place le fichier** `scores.json` dans ton dossier Wamp :
   ```
   C:\wamp64\www\qp1c-quiz-vr\scores.json
   ```

2. **Lance Wamp Server**

3. **Ouvre ton navigateur** et va sur :
   ```
   http://localhost/qp1c-quiz-vr/import_scores.php
   ```

4. **L'import se fait automatiquement** ! Tu verras :
   - ✅ Nombre de scores importés
   - 📊 Tableau de tous les participants
   - 🎁 Liste des participants éligibles (score >= 5/10)

---

### **Option B : Import manuel dans phpMyAdmin**

1. **Ouvre phpMyAdmin** : `http://localhost/phpmyadmin`
2. **Sélectionne ta base** `qp1c_quiz`
3. **Onglet "Importer"**
4. **Sélectionne** `scores.json`
5. **Clique "Exécuter"**

⚠️ Cette méthode nécessite que ta table `scores` existe déjà !

---

## 📊 Structure de la table MySQL

Si tu n'as pas encore créé la table, utilise ce SQL :

```sql
CREATE TABLE IF NOT EXISTS scores (
    id INT AUTO_INCREMENT PRIMARY KEY,
    pseudo VARCHAR(50) NOT NULL,
    participant_id INT NOT NULL,
    score INT NOT NULL,
    date_soumission DATETIME NOT NULL,
    INDEX idx_participant (participant_id),
    INDEX idx_score (score)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
```

---

## 🎁 Trouver les gagnants

### **Requête SQL pour les participants éligibles :**

```sql
SELECT pseudo, participant_id, score 
FROM scores 
WHERE score >= 5 
ORDER BY score DESC;
```

### **Tirer au sort un gagnant :**

```sql
SELECT pseudo, participant_id, score 
FROM scores 
WHERE score >= 5 
ORDER BY RAND() 
LIMIT 1;
```

---

## 🔍 Vérifier les données

### **Dans Unity (pendant le test) :**

Le chemin du fichier est affiché dans la Console Unity :
```
📁 Chemin de sauvegarde des scores : C:/Users/.../scores.json
```

### **Sur Quest 2 :**

Utilise **Meta Quest Developer Hub** :
1. Connecte le Quest 2
2. Onglet "Device Files"
3. Navigue vers le dossier de l'application
4. Télécharge `scores.json`

---

## ⚠️ Troubleshooting

### **Le fichier scores.json est introuvable**

- Vérifie que le build Unity a bien été déployé sur le Quest 2
- Lance le jeu au moins une fois et complète un quiz
- Le fichier est créé uniquement après la première sauvegarde de score

### **Erreur "Table 'scores' doesn't exist"**

- Crée la table avec le SQL fourni ci-dessus
- Vérifie que tu es bien connecté à la bonne base de données

### **Caractères bizarres dans les noms**

- Vérifie que ta table utilise `utf8mb4`
- Dans phpMyAdmin : Opérations > Interclassement de la table > `utf8mb4_general_ci`

---

## 📂 Structure du fichier JSON

Exemple de `scores.json` :

```json
[
  {
    "pseudo": "Cagou42",
    "participant_id": 1,
    "score": 8,
    "date": "2025-10-30 14:30:25"
  },
  {
    "pseudo": "Roussette67",
    "participant_id": 2,
    "score": 6,
    "date": "2025-10-30 14:35:10"
  },
  {
    "pseudo": "Niaouli23",
    "participant_id": 3,
    "score": 9,
    "date": "2025-10-30 14:40:15"
  }
]
```

---

## ✅ Checklist finale

- [ ] Fichier `scores.json` récupéré depuis le Quest 2
- [ ] Wamp Server lancé
- [ ] Fichier copié dans `www/qp1c-quiz-vr/`
- [ ] Script `import_scores.php` exécuté
- [ ] Scores visibles dans phpMyAdmin
- [ ] Participants éligibles identifiés
- [ ] Gagnant(s) tiré(s) au sort

---

## 🎊 C'est tout !

Tu as maintenant tous les scores dans ta base MySQL et tu peux faire ton tirage au sort ! 🎁
