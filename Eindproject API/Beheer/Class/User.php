<?php
class User
{
    public string $id;
    public string $firstname;
    public string $lastname;
    public string $email;
    public string $username;
    public string $password;
    public string $admin;
    public string $role;

    public static function findId($id)
    {
        $conn = Database::start();
        $id = mysqli_real_escape_string($conn, $id);
        $query = "SELECT * FROM users WHERE user_id = '$id'";
        $resultaat = $conn->query($query);
    
        if ($resultaat->num_rows === 1) {
            $row = $resultaat->fetch_assoc();
            $User = new User();
            $User->id = $row['user_id'];
            $User->firstname = $row['user_firstname'];
            $User->lastname = $row['user_lastname'];
            $User->email = $row['user_email'];
            $User->username = $row['user_username'];
            $User->password = $row['user_password'];
            $User->admin = $row['user_admin'];
            $User->role = $row['user_role'];
            return $User;
        }
    
        return null;
    }
    public static function findUser($username, $password)
{
    $conn = Database::start();
    $username = mysqli_real_escape_string($conn, $username);
    $password = mysqli_real_escape_string($conn, $password);

    $query = "SELECT * FROM users WHERE user_username = '$username' AND user_password = '$password'";
    $resultaat = $conn->query($query);

    if ($resultaat->num_rows === 1) {
        $row = $resultaat->fetch_assoc();
        $User = new User();
        $User->id = $row['user_id'];
        $User->firstname = $row['user_firstname'];
        $User->lastname = $row['user_lastname'];
        $User->email = $row['user_email'];
        $User->username = $row['user_username'];
        $User->password = $row['user_password'];
        $User->admin = $row['user_admin'];
        $User->role = $row['user_role'];
        return $User;
    }

    return null;
}

    // FIND ALL
    public static function findAll(): array {
        $conn = Database::start();
        $result = $conn->query("SELECT * FROM users");
        $users = [];

        while ($row = $result->fetch_assoc()) {
            $user = new User();
            $user->id = $row['user_id'];
            $user->firstname = $row['user_firstname'];
            $user->lastname = $row['user_lastname'];
            $user->email = $row['user_email'];
            $user->username = $row['user_username'];
            $user->password = $row['user_password'];
            $user->admin = $row['user_admin'];
            $user->role = $row['user_role'];
            $users[] = $user;
        }

        return $users;
    }
    public function update() {
        $conn = Database::start();

        $id = mysqli_real_escape_string($conn, $this->id);
        $firstname = mysqli_real_escape_string($conn, $this->firstname);
        $lastname = mysqli_real_escape_string($conn, $this->lastname);
        $email = mysqli_real_escape_string($conn, $this->email);
        $username = mysqli_real_escape_string($conn, $this->username);
        $password = mysqli_real_escape_string($conn, $this->password);
        $admin = mysqli_real_escape_string($conn, $this->admin);
        $role = mysqli_real_escape_string($conn, $this->role);

        $sql = "
            UPDATE users SET
                user_firstname = '$firstname',
                user_lastname = '$lastname',
                user_email = '$email',
                user_username = '$username',
                user_password = '$password',
                user_admin = '$admin',
                user_role = '$role'
            WHERE user_id = '$id'
        ";

        $conn->query($sql);
        $conn->close();
    }
    // DELETE
    public function delete() {
        $conn = Database::start();
        $id = mysqli_real_escape_string($conn, $this->id);
        $query = "DELETE FROM users WHERE user_id = '$id'";
        $conn->query($query);
        $conn->close();
    }

    // ADD
    public function add() {
        $conn = Database::start();

        $firstname = mysqli_real_escape_string($conn, $this->firstname);
        $lastname = mysqli_real_escape_string($conn, $this->lastname);
        $email = mysqli_real_escape_string($conn, $this->email);
        $username = mysqli_real_escape_string($conn, $this->username);
        $password = mysqli_real_escape_string($conn, $this->password);
        $admin = mysqli_real_escape_string($conn, $this->admin);
        $role = mysqli_real_escape_string($conn, $this->role);

        $sql = "INSERT INTO users 
                (user_firstname, user_lastname, user_email, user_username, user_password, user_admin, user_role) 
                VALUES ('$firstname', '$lastname', '$email', '$username', '$password', '$admin', '$role')";

        $conn->query($sql);
        $conn->close();
    }
}

?>

