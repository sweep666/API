<?php
require_once "class/Database.php";
require_once "class/Score.php";
require_once "class/Sessie.php";

header('Content-Type: application/json');

// Haal headers op
$headers = apache_request_headers();
// Check verschillende varianten omdat servers soms hoofdletters veranderen
$sessieCode = $headers['Session-Key'] ?? $headers['session-key'] ?? $_SERVER['HTTP_SESSION_KEY'] ?? null;

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $scoreValue = $_POST['score'] ?? null;

    if (!$sessieCode) {
        http_response_code(401);
        echo json_encode(["success" => false, "message" => "Geen Session-Key header gevonden"]);
        exit;
    }

    $sessie = Sessie::vindActieveSessie($sessieCode);

    if (!$sessie) {
        http_response_code(401);
        echo json_encode(["success" => false, "message" => "Sessie ongeldig in database"]);
        exit;
    }

    $score = new Score();
    $score->user_id = $sessie->sessionUserId;
    $score->value = $scoreValue;
    $score->insert();

    echo json_encode(["success" => true, "message" => "Score opgeslagen!"]);
}