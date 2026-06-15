<?php
if ($_SERVER["REQUEST_METHOD"] === "POST") {
    require_once 'Class/Database.php';
    require_once 'Class/User.php';
    require_once 'Class/Session.php';
    
    $username = $_POST['username'];
    $password = $_POST['password'];


    $User = User::findUser($username, $password);

    if ($User) {

        if ($User->admin != 1) {
            header("Location: index.php?error=Geen toegang tot admin");
            exit();
        }
        $Session = new Session();
        $Session->Session_user_id = $User->id;
        $Session->Session_key = md5(uniqid(rand(), true));
        $Session->Session_start = date('Y-m-d H:i:s');
        $Session->session_end = date('Y-m-d H:i:s', strtotime("+1 month"));
        $Session->insert();

        setcookie("cookie", $Session->Session_key, time() + 3600, "/");
        header("Location: Menu.php");
        exit();
    } else {    

        header("Location: index.php?error=Gebruikersnaam of wachtwoord is fout");
        exit();
    }
}
?>
<!DOCTYPE html>
<html lang="nl">

<head>
    <meta charset="UTF-8">
    <title>Login</title>
        <link rel="stylesheet" href="style/style.css">  
</head>

<body>
    <div class="error">
        <?php
        if (isset($_GET["error"])) {
            echo $_GET["error"];
        }
        ?>
    </div>
    <div class="login-container">
        <h2>Login</h2>
        <form method="POST" class="login-form">
            <label>Username</label>
            <input type="text" name="username"> <br> <br>

            <label>Password</label>
            <input type="password" name="password"> <br> <br>

            <input type="submit" value="Login">
        </form>
    </div>
</body>

</html>