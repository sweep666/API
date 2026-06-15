<?php
class Score
{
    public string $id;
    public string $user_id;
    public string $value;
    public string $date;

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

    // 🏆 HIGHSCORE TOP 10
    public static function getTop10(): array
    {
        $conn = Database::start();

        $query = "
            SELECT * FROM scores
            ORDER BY score_value DESC
            LIMIT 10
        ";

        $result = $conn->query($query);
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
}
?>