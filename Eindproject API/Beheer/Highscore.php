<?php
require_once 'class/Score.php';
require_once 'class/User.php';
require_once 'class/Database.php';
require_once 'class/session.php';
$session = Session::vindActieveSessie();
if ($session == null) {
    header("location: index.php");
    exit;
}
 
 
$topScores = Score::getTop10();
?>
<!DOCTYPE html>
<html lang="nl">
<head>
    <meta charset="UTF-8">
    <title>Highscores</title>
    <link rel="stylesheet" href="style/style.css">
</head>
<body>

<h1>Highscores</h1>

<div class="menu">
    <a href="Highscore.php">Highscores</a>
    <a href="Users.php">Gebruikers</a>
    <a href="Score.php">Scores</a>
    <a href="index.php">Logout</a>
</div>

<div class="container">
    <h2>Top 10</h2>

    <table>
        <tr>
            <th>Naam</th>
            <th>Score</th>
            <th>Datum</th>
        </tr>

        <?php foreach ($topScores as $score): 
            $user = User::findId($score->user_id);
        ?>
        <tr>
            <td><?= $user ? $user->username : 'Onbekend' ?></td>
            <td><?= $score->value ?></td>
            <td><?= $score->date ?></td>
        </tr>
        <?php endforeach; ?>

    </table>
</div>

</body>
</html>