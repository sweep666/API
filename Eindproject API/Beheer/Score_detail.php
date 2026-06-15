<?php
require_once 'class/Score.php';
require_once 'class/User.php';
require_once 'class/Database.php';
require_once 'class/session.php';

$score = null;
$user = null;

if (isset($_GET['id'])) {
    $score = Score::findId($_GET['id']);
    if ($score) {
        $user = User::findId($score->user_id);
    }
}

$session = Session::vindActieveSessie();
if ($session == null) {
    header("location: index.php");
    exit;
}
?>
<!DOCTYPE html>
<html lang="nl">
<head>
    <meta charset="UTF-8">
    <title>Score detail</title>
    <link rel="stylesheet" href="style/style.css">
</head>
<body>

<h1>Score detail</h1>

<div class="menu">
    <a href="score.php">Terug</a>
</div>

<div class="container">

    <h2>Details</h2>

    <?php if ($score): ?>
        <p><strong>Gebruiker:</strong> <?= $user ? $user->username : 'Onbekend' ?></p>
        <p><strong>Score:</strong> <?= $score->value ?></p>
        <p><strong>Datum:</strong> <?= $score->date ?></p>
    <?php else: ?>
        <p>Score niet gevonden.</p>
    <?php endif; ?>

</div>

</body>
</html>