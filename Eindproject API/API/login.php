<?php
require_once "class/Database.php";
require_once "class/Gebruiker.php";
require_once "class/Sessie.php";

header('Content-Type: application/json');

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $username = $_POST['username'] ?? '';
    $password = $_POST['password'] ?? '';

    // 1. Controleer of de gebruiker bestaat
    $gebruiker = Gebruiker::vindGebruiker($username, $password);

    if ($gebruiker != null) {
        // 2. Maak een nieuw Sessie object aan
        $sessie = new Sessie();
        $sessie->sessionUserId = $gebruiker->id;
        
        // Genereer een veilige unieke sleutel (token)
        $sessie->sessionKey = md5(uniqid(rand(), true));
        
        // Zet de tijden
        $sessie->sessionStart = date("Y-m-d H:i:s");
        $sessie->sessionEnd = date("Y-m-d H:i:s", strtotime("+1 hour"));

        // 3. OPSLAAN IN DATABASE (Cruciaal!)
        $sessie->insert();

        // 4. Geef het object terug aan C# (inclusief de nieuwe key)
        echo json_encode([
            "success" => true,
            "sessionKey" => $sessie->sessionKey,
            "sessionUserId" => $sessie->sessionUserId
        ]);
    } else {
        http_response_code(401);
        echo json_encode([
            "success" => false,
            "message" => "Onjuiste gebruikersnaam of wachtwoord"
        ]);
    }
}