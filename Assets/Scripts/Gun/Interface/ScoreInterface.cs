
/// <summary>
/// スコアを加算できるオブジェクトが実装するインターフェース。
/// </summary>
public interface ScoreInterface
{
    /// <summary>
    /// スコアを加算する。
    /// </summary>
    /// <param name="score">加算するスコア</param>
    void AddScore(int score);
}
