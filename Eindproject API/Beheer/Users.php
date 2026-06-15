<?php
require_once "Class/Database.php";
require_once "Class/User.php";
require_once 'class/Session.php';

$session = Session::vindActieveSessie();
if ($session == null) {
    header("location: index.php");
    exit;
}

$users = User::findAll();

?>
<!DOCTYPE html>
<html lang="nl">

<head>
    <meta charset="UTF-8">
    <title>Gebruikers</title>
    <link rel="stylesheet" href="style/style.css">
</head>

<body>

    <h1>Gebruikers</h1>

    <div class="menu">
        <a href="Highscore.php">Highscores</a>
        <a href="Users.php">Gebruikers</a>
        <a href="Score.php">Scores</a>
        <a href="index.php">Logout</a>
    </div>

    <div class="container">
        <h2>Gebruikers overzicht</h2>
    <div class="error">
        <?php
        if (isset($_GET["error"])) {
            echo $_GET["error"];
        }
        ?>
    </div>
        <table>
            <tr>
                <th>ID</th>
                <th>Naam</th>
                <th>Email</th>
                <th>Actions</th>
            </tr>
            <?php foreach ($users as $user): ?>
                <tr>
                    <td><?php echo $user->id; ?></td>
                    <td><?php echo $user->username; ?></td>
                    <td><?php echo $user->email; ?></td>
                    <td>
                        <a href="user_edit.php?id=<?php echo $user->id; ?>">Bewerken</a>

                        <a onclick="return confirm('Are you sure you want to delete this item?')" ; href="user_Delete.php?id=<?php echo $user->id; ?>">Delete</a>
                    </td>

                <?php endforeach ?>
                </tr>
        </table>
    </div>
    <a href="User_add.php" class="add-button">Add</a>
</body>

</html>