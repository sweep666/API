<?php

header('Content-Type: application/json');

require_once "class/Database.php";
require_once "class/gebruiker.php";
$conn = Database::start();

// user object
$user = new gebruiker($conn);

// input
$firstname = $_POST['user_firstname'] ?? '';
$lastname  = $_POST['user_lastname'] ?? '';
$email     = $_POST['user_email'] ?? '';
$username  = $_POST['user_username'] ?? '';
$password  = $_POST['user_password'] ?? '';

// check
if ($firstname == "" || $lastname == "" || $email == "" || $username == "" || $password == "") {
    echo json_encode(["success" => false]);
    exit;
}

// call class function
$success = $user->add($firstname, $lastname, $email, $username, $password);

echo json_encode(["success" => $success]);

?>