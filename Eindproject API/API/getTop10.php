<?php
require_once "class/Database.php";
require_once "class/Score.php";

header('Content-Type: application/json');

// haal top 10 scores op via je class
$scores = Score::getTop10();

// JSON output maken (netjes formaat voor C#)
$output = [];

foreach ($scores as $score) {
    $output[] = [
        "id" => $score->id,
        "user_id" => $score->user_id,
        "value" => $score->value,
        "date" => $score->date,
        "username" => $score->username
    ];
}

echo json_encode($output);
?>