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

// DELETE
if (isset($_POST['score_id'])) {
    $score = Score::findId($_POST['score_id']);
    if ($score) {
        $score->delete();
    }
}

// ALLE SCORES
$scores = Score::findAll();
?>
<!DOCTYPE html>
<html lang="nl">
<head>
    <meta charset="UTF-8">
    <title>Scores</title>
    <link rel="stylesheet" href="style/style.css">
</head>
<body>

<h1>Scores</h1>

<div class="menu">
    <a href="Highscore.php">Highscores</a>
    <a href="Users.php">Gebruikers</a>
    <a href="Score.php">Scores</a>
    <a href="index.php">Logout</a>
</div>

<div class="container">
    <h2>Alle scores</h2>

    <table>
        <tr>
            <th>Gebruiker</th>
            <th>Score</th>
            <th>Datum</th>
            <th>Actie</th>
        </tr>

        <?php foreach ($scores as $score): 
            $user = User::findId($score->user_id);
        ?>
        <tr>
            <td><?= $user ? $user->username : 'Onbekend' ?></td>

            <td>
                <a href="score_detail.php?id=<?= $score->id ?>">
                    <?= $score->value ?>
                </a>
            </td>

            <td><?= $score->date ?></td>

            <td>
                <form method="POST" onsubmit="return confirm('Weet je zeker dat je deze score wilt verwijderen?');">
                    <input type="hidden" name="score_id" value="<?= $score->id ?>">
                    <button type="submit">Verwijder</button>
                </form>
            </td>
        </tr>
        <?php endforeach; ?>

    </table>
</div>

</body>
</html>