<?php
class Score
{
    public string $id;
    public string $user_id;
    public string $value;
    public string $date;
    public string $username;

    // FIND BY ID
    public static function findId($id)
    {
        $conn = Database::start();
        $id = mysqli_real_escape_string($conn, $id);

        $query = "SELECT * FROM scores WHERE score_id = '$id'";
        $result = $conn->query($query);

        if ($result->num_rows === 1) {
            $row = $result->fetch_assoc();
            $score = new Score();
            $score->id = $row['score_id'];
            $score->user_id = $row['score_user_id'];
            $score->value = $row['score_value'];
            $score->date = $row['score_date'];
            return $score;
        }

        return null;
    }

    // FIND ALL
    public static function findAll(): array
    {
        $conn = Database::start();
        $result = $conn->query("SELECT * FROM scores");
        $scores = [];

        while ($row = $result->fetch_assoc()) {
            $score = new Score();
            $score->id = $row['score_id'];
            $score->user_id = $row['score_user_id'];
            $score->value = $row['score_value'];
            $score->date = $row['score_date'];
            $scores[] = $score;
        }

        return $scores;
    }

    // DELETE
    public function delete()
    {
        $conn = Database::start();
        $id = mysqli_real_escape_string($conn, $this->id);

        $query = "DELETE FROM scores WHERE score_id = '$id'";
        $conn->query($query);
        $conn->close();
    }

    // HIGHSCORE TOP 10
    public static function getTop10()
    {
        $conn = Database::start();

        $sql = "SELECT scores.*, users.user_username 
            FROM scores 
            JOIN users ON scores.score_user_id = users.user_id 
            ORDER BY scores.score_value DESC";

        $resultaat = $conn->query($sql);
        $scores = [];

        if ($resultaat && $resultaat->num_rows > 0) {
            while ($rij = $resultaat->fetch_assoc()) {
                $score = new stdClass(); // Of je eigen Score class
                $score->id = $rij['score_id'];
                $score->user_id = $rij['score_user_id'];
                $score->username = $rij['user_username']; // Voeg de username toe!
                $score->value = $rij['score_value'];
                $score->date = $rij['score_date'];
                $scores[] = $score;
            }
        }
        $conn->close();
        return $scores;
    }
    public function insert()
    {
        $conn = Database::start();

        $userId = mysqli_real_escape_string($conn, $this->user_id);
        $value = mysqli_real_escape_string($conn, $this->value);
        $date = date("Y-m-d H:i:s");

        $query = "
        INSERT INTO scores (score_user_id, score_value, score_date)
        VALUES ('$userId', '$value', '$date')
    ";

        $result = $conn->query($query);

        if (!$result) {
            die(json_encode([
                "success" => false,
                "error" => $conn->error
            ]));
        }

        $conn->close();
    }
}
