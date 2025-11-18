<?php
/**
 * SCRIPT D'IMPORT DES SCORES DEPUIS LE FICHIER JSON
 * 
 * Instructions :
 * 1. Récupère le fichier scores.json depuis le Quest 2 (via USB)
 * 2. Place-le dans le même dossier que ce script PHP
 * 3. Lance ce script depuis ton navigateur : http://localhost/qp1c-quiz-vr/import_scores.php
 * 4. Les scores seront automatiquement importés dans ta base MySQL
 */

// Configuration de la base de données (à adapter selon ton setup)
$host = 'localhost';
$dbname = 'qp1c_quiz';
$username = 'root';
$password = '';

// Nom du fichier JSON à importer
$fichierJSON = 'scores.json';

echo "<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>Import des scores - Quiz IUT</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 40px; background: #f5f5f5; }
        .container { background: white; padding: 30px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
        h1 { color: #2c3e50; }
        .success { color: #27ae60; padding: 10px; background: #d4edda; border-radius: 4px; margin: 10px 0; }
        .error { color: #c0392b; padding: 10px; background: #f8d7da; border-radius: 4px; margin: 10px 0; }
        .info { color: #2980b9; padding: 10px; background: #d1ecf1; border-radius: 4px; margin: 10px 0; }
        table { width: 100%; border-collapse: collapse; margin: 20px 0; }
        th, td { padding: 12px; text-align: left; border-bottom: 1px solid #ddd; }
        th { background-color: #3498db; color: white; }
        tr:hover { background-color: #f5f5f5; }
    </style>
</head>
<body>
<div class='container'>
<h1>📊 Import des scores du Quiz IUT</h1>";

try {
    // Vérification de l'existence du fichier JSON
    if (!file_exists($fichierJSON)) {
        throw new Exception("❌ Fichier '$fichierJSON' introuvable ! Assure-toi de l'avoir copié depuis le Quest 2.");
    }
    
    echo "<div class='info'>✅ Fichier JSON trouvé : $fichierJSON</div>";
    
    // Lecture du fichier JSON
    $jsonContent = file_get_contents($fichierJSON);
    $scores = json_decode($jsonContent, true);
    
    if (json_last_error() !== JSON_ERROR_NONE) {
        throw new Exception("❌ Erreur de lecture du JSON : " . json_last_error_msg());
    }
    
    $nbScores = count($scores);
    echo "<div class='info'>📄 $nbScores score(s) trouvé(s) dans le fichier</div>";
    
    // Connexion à la base de données
    $pdo = new PDO("mysql:host=$host;dbname=$dbname;charset=utf8", $username, $password);
    $pdo->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
    
    echo "<div class='success'>✅ Connexion à la base de données réussie</div>";
    
    // Préparation de la requête d'insertion
    $sql = "INSERT INTO scores (pseudo, participant_id, score, date_soumission) 
            VALUES (:pseudo, :participant_id, :score, :date_soumission)";
    $stmt = $pdo->prepare($sql);
    
    // Import des scores
    $nbImportes = 0;
    $nbErreurs = 0;
    
    echo "<h2>📥 Import en cours...</h2>";
    echo "<table>";
    echo "<tr><th>Pseudo</th><th>ID Participant</th><th>Score</th><th>Date</th><th>Statut</th></tr>";
    
    foreach ($scores as $score) {
        try {
            $stmt->execute([
                ':pseudo' => $score['pseudo'],
                ':participant_id' => $score['participant_id'],
                ':score' => $score['score'],
                ':date_soumission' => $score['date']
            ]);
            
            echo "<tr>";
            echo "<td>" . htmlspecialchars($score['pseudo']) . "</td>";
            echo "<td>" . str_pad($score['participant_id'], 4, '0', STR_PAD_LEFT) . "</td>";
            echo "<td><strong>" . $score['score'] . "</strong></td>";
            echo "<td>" . htmlspecialchars($score['date']) . "</td>";
            echo "<td style='color: #27ae60;'>✅ Importé</td>";
            echo "</tr>";
            
            $nbImportes++;
        } catch (PDOException $e) {
            echo "<tr>";
            echo "<td>" . htmlspecialchars($score['pseudo']) . "</td>";
            echo "<td>" . str_pad($score['participant_id'], 4, '0', STR_PAD_LEFT) . "</td>";
            echo "<td>" . $score['score'] . "</td>";
            echo "<td>" . htmlspecialchars($score['date']) . "</td>";
            echo "<td style='color: #c0392b;'>❌ Erreur : " . $e->getMessage() . "</td>";
            echo "</tr>";
            
            $nbErreurs++;
        }
    }
    
    echo "</table>";
    
    // Résumé
    echo "<h2>📊 Résumé de l'import</h2>";
    echo "<div class='info'>";
    echo "<strong>Total :</strong> $nbScores score(s)<br>";
    echo "<strong style='color: #27ae60;'>Importés avec succès :</strong> $nbImportes<br>";
    echo "<strong style='color: #c0392b;'>Erreurs :</strong> $nbErreurs";
    echo "</div>";
    
    if ($nbImportes > 0) {
        echo "<div class='success'><strong>🎉 Import terminé avec succès !</strong></div>";
        
        // Affiche les participants éligibles (score >= 5)
        $sqlEligibles = "SELECT pseudo, participant_id, score FROM scores WHERE score >= 5 ORDER BY score DESC";
        $stmtEligibles = $pdo->query($sqlEligibles);
        $eligibles = $stmtEligibles->fetchAll(PDO::FETCH_ASSOC);
        
        if (count($eligibles) > 0) {
            echo "<h2>🎁 Participants éligibles au tirage au sort (score >= 5/10)</h2>";
            echo "<table>";
            echo "<tr><th>Pseudo</th><th>N° Participant</th><th>Score</th></tr>";
            foreach ($eligibles as $participant) {
                echo "<tr>";
                echo "<td><strong>" . htmlspecialchars($participant['pseudo']) . "</strong></td>";
                echo "<td>" . str_pad($participant['participant_id'], 4, '0', STR_PAD_LEFT) . "</td>";
                echo "<td><strong>" . $participant['score'] . "/10</strong></td>";
                echo "</tr>";
            }
            echo "</table>";
            echo "<div class='success'><strong>🎊 " . count($eligibles) . " participant(s) éligible(s) !</strong></div>";
        }
    }
    
} catch (Exception $e) {
    echo "<div class='error'>" . $e->getMessage() . "</div>";
}

echo "</div></body></html>";
?>
