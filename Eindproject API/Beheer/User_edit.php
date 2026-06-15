<?php
require_once 'class/User.php';
require_once 'class/Database.php';
require_once 'class/session.php';

$session = Session::vindActieveSessie();
if ($session == null) {
    header("location: index.php");
    exit;
}

if (!isset($_GET['id'])) {
    echo "Geen User-ID opgegeven.";
    exit;
}

$id = intval($_GET['id']);
$user = User::findId($id);

if (!$user) {
    echo "User niet gevonden.";
    exit;
}

// UPDATE
if (isset($_POST['update'])) {
    $user->firstname = $_POST["firstname"];
    $user->lastname = $_POST["lastname"];
    $user->email = $_POST["email"];
    $user->username = $_POST["username"];
    $user->password = $_POST["password"];
    $user->admin = $_POST["admin"];
    $user->role = $_POST["role"];

    $user->update();
    header("Location: Users.php");
    exit;
}
?>
<!DOCTYPE html>
<html lang="nl">
<head>
    <meta charset="UTF-8">
    <title>Gebruiker beheren</title>
    <link rel="stylesheet" href="style/style.css">
</head>
<body>

<h1>Gebruiker beheren</h1>

<div class="menu">
    <a href="Users.php">Terug</a>
</div>

<div class="container">

    <h2>Bewerken</h2>

    <form method="POST">
        <label>Voornaam:</label><br>
        <input type="text" name="firstname" value="<?= $user->firstname ?>"><br><br>

        <label>Achternaam:</label><br>
        <input type="text" name="lastname" value="<?= $user->lastname ?>"><br><br>

        <label>Email:</label><br>
        <input type="text" name="email" value="<?= $user->email ?>"><br><br>

        <label>Username:</label><br>
        <input type="text" name="username" value="<?= $user->username ?>"><br><br>

        <label>Wachtwoord:</label><br>
        <input type="text" name="password" value="<?= $user->password ?>"><br><br>

        <label>Admin (0/1):</label><br>
        <input type="text" name="admin" value="<?= $user->admin ?>"><br><br>

        <label>Rol:</label><br>
        <input type="text" name="role" value="<?= $user->role ?>"><br><br>

        <button type="submit" name="update">Opslaan</button>
    </form>

</div>

</body>
</html>