<?php
class Session {
    public int $id;
    public string $session_end;
    public int $Session_user_id;
    public string $Session_start;
    public $Session_key;
    

    public function insert() {
        $conn = Database::start();

        $User_idea = mysqli_real_escape_string($conn, $this->Session_user_id);
        $key = mysqli_real_escape_string($conn, $this->Session_key);
        $start = mysqli_real_escape_string($conn, $this->Session_start);
        $end = mysqli_real_escape_string($conn, $this->session_end);

        $sql = "INSERT INTO sessions (
            session_user_id,
            session_key,
            session_start,
            session_end

        ) VALUES (
            '" . $User_idea . "',
            '" . $key . "',
            '" . $start . "',
            '" . $end . "'
        )";

        $conn->query($sql);

        $conn->close();
    }
    
    public static function vindActieveSessie()
    {
        $sessie = null;
    
        if (isset($_COOKIE["cookie"])) {
            
            $conn = Database::start();
    
            $key = mysqli_real_escape_string($conn, $_COOKIE["cookie"]);
    
            $query = "SELECT * FROM sessions WHERE session_key = '" . $key . "' AND session_end > '" . date("Y-m-d H:i:s") . "'";
            $resultaat = $conn->query($query);
    
            if ($resultaat->num_rows > 0) {
                $rij = $resultaat->fetch_assoc();
    
                $sessie = new Session();
                $sessie->id = $rij['session_id'];
                $sessie->Session_user_id = $rij['session_user_id'];
                $sessie->Session_key = $rij['session_key'];
                $sessie->Session_start = $rij['session_start'];
                $sessie->session_end = $rij['session_end'];
            }
    
            $conn->close();
        }
    
        return $sessie;
    }
    
}
?>
