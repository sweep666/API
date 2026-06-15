<?php
require_once "Class/Database.php";
require_once "Class/User.php";
require_once 'class/session.php';

$session = Session::vindActieveSessie();
if ($session == null) {
    header("location: index.php");
    exit;
}
session_start();

if (!isset($_GET['id'])) {
    echo "Geen ID";
    exit;
}

$id = intval($_GET['id']);

// Check: mag jezelf niet verwijderen
if ($id == $session->Session_user_id) {
    header("Location: Users.php?error= je kan jezelf niet verwijderen!");
    exit;
}

$user = User::findId($id);

if ($user) {
    $user->delete();
}

header("Location: Users.php");
exit;