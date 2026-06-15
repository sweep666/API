<?php 
require_once 'class/Database.php';
require_once 'Class/Session.php';
$session = Session::vindActieveSessie();
if ($session == null) {
    header("location: index.php");
    exit;
}?>
<!DOCTYPE html>
<html lang="nl">
<head>
    <meta charset="UTF-8">
    <title>Beheer</title>
    <link rel="stylesheet" href="style/style.css">
</head>
<body>

<h1>Beheer</h1>

<div class="menu">
    <a href="Highscore.php">Highscores</a>
    <a href="Users.php">Gebruikers</a>
    <a href="Score.php">Scores</a>
    <a href="index.php">Logout</a>
</div>

<div class="container">
    <h2>Overzicht</h2>
    <p>Welkom in het beheersysteem van de Tamagotchi 🎮</p>
</div>

</body>
</html>