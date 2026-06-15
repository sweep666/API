<?php
class Gebruiker
{
    public string $id;
    public string $firstname;
    public string $lastname;
    public string $email;
    public string $username;
    public string $password;
    public string $admin;
    public string $role;

    public static function vindGebruikerOpId($id)
    {
        $conn = Database::start();
        $id = mysqli_real_escape_string($conn, $id);
        $query = "SELECT * FROM users WHERE user_id = '$id'";
        $resultaat = $conn->query($query);

        if ($resultaat->num_rows === 1) {
            $row = $resultaat->fetch_assoc();
            $gebruiker = new Gebruiker();
            $gebruiker->id = $row['user_id'];
            $gebruiker->firstname = $row['user_firstname'];
            $gebruiker->lastname = $row['user_lastname'];
            $gebruiker->email = $row['user_email'];
            $gebruiker->username = $row['user_username'];
            $gebruiker->password = $row['user_password'];
            $gebruiker->admin = $row['user_admin'];
            $gebruiker->role = $row['user_role'];
            return $gebruiker;
        }

        return null;
    }
public static function vindGebruiker($username, $password)
{
    $conn = Database::start();
    $username = mysqli_real_escape_string($conn, $username);

    // Zoek de gebruiker op basis van username
    $query = "SELECT * FROM users WHERE user_username = '$username'";
    $resultaat = $conn->query($query);

    if ($resultaat && $resultaat->num_rows === 1) {
        $row = $resultaat->fetch_assoc();

        // Let op: als je password_hash gebruikt bij registreren, 
        // moet je hier password_verify($password, $row['user_password']) gebruiken.
        // Voor nu houden we je huidige check aan voor platte tekst:
        if ($password === $row['user_password']) { 
            $gebruiker = new Gebruiker();
            $gebruiker->id = $row['user_id'];
            $gebruiker->firstname = $row['user_firstname'];
            $gebruiker->lastname = $row['user_lastname'];
            $gebruiker->email = $row['user_email'];
            $gebruiker->username = $row['user_username'];
            $gebruiker->password = $row['user_password'];
            $gebruiker->admin = $row['user_admin'];
            $gebruiker->role = $row['user_role'];
            // ... vul de rest van de velden in ...
            return $gebruiker;
        }
    }
    return null; // Gebruiker niet gevonden of wachtwoord fout
}
     public function add($firstname, $lastname, $email, $username, $password)
    {
        $conn = Database::start();
        $stmt = $conn->prepare("
            INSERT INTO users 
            (user_firstname, user_lastname, user_email, user_username, user_password, user_admin, user_role)
            VALUES (?, ?, ?, ?, ?, 0, 'standaard')
        ");

        $stmt->bind_param(
            "sssss",
            $firstname,
            $lastname,
            $email,
            $username,
            $password
        );

        $success = $stmt->execute();
        $stmt->close();

        return $success;
    }
}
