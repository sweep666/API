<?php
class Sessie {
    public $id;
    public $sessionUserId;
    public $sessionKey;
    public $sessionStart;
    public $sessionEnd;

    public function insert() {
        $conn = Database::start();

        $userId = mysqli_real_escape_string($conn, $this->sessionUserId);
        $key = mysqli_real_escape_string($conn, $this->sessionKey);
        $start = mysqli_real_escape_string($conn, $this->sessionStart);
        $end = mysqli_real_escape_string($conn, $this->sessionEnd);

        // Let op: controleer of je tabel 'sessions' heet en de kolommen kloppen
        $sql = "INSERT INTO sessions (session_user_id, session_key, session_start, session_end) 
                VALUES ('$userId', '$key', '$start', '$end')";

        $conn->query($sql);
        $this->id = $conn->insert_id;
        $conn->close();
    }

    public static function vindActieveSessie($key) {
        $conn = Database::start();
        $key = mysqli_real_escape_string($conn, $key);
        
        $sql = "SELECT * FROM sessions WHERE session_key = '$key' LIMIT 1";
        $result = $conn->query($sql);
        
        if ($result && $result->num_rows > 0) {
            $row = $result->fetch_assoc();
            $s = new Sessie();
            $s->sessionUserId = $row['session_user_id'];
            $s->sessionKey = $row['session_key'];
            $conn->close();
            return $s;
        }
        $conn->close();
        return null;
    }
}