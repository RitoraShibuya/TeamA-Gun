
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

/// <summary>
/// ゲーム内で使用するリソースの読み込みと管理を行う。
/// 現在はPhaseData.csvの読み込みを担当する。
/// </summary>
public class ResourceManager : MonoBehaviour
{
    private static ResourceManager instance;

    public static ResourceManager Instance => instance;

    [Header("Resource Settings")]
    [SerializeField]
    private string phaseDataFileName = "PhaseData.csv";

    // 読み込み済みPhaseデータ
    private List<PhaseData> phaseDataList = new List<PhaseData>();

    private bool isLoading;
    private bool isLoaded;

    public bool IsLoading => isLoading;
    public bool IsLoaded => isLoaded;

    /// <summary>
    /// 全リソースの読み込み完了時に通知する。
    /// </summary>
    public event Action OnLoadCompleted;

    /// <summary>
    /// リソース読み込み失敗時に通知する。
    /// </summary>
    public event Action<string> OnLoadFailed;

    /// <summary>
    /// 読み込んだPhaseの数を取得する。
    /// </summary>
    public int MaxPhaseCount => phaseDataList.Count;

    // =========================================================
    // Phase Data
    // =========================================================

    /// <summary>
    /// 1つのPhaseのデータ。
    /// </summary>
    [Serializable]
    public class PhaseData
    {
        public int PhaseNum { get; private set; }
        public int ClearRequiredCount { get; private set; }
        public List<PhaseEnemyData> Enemies { get; private set; }

        public PhaseData(int phaseNum, int clearRequiredCount)
        {
            PhaseNum = phaseNum;
            ClearRequiredCount = clearRequiredCount;
            Enemies = new List<PhaseEnemyData>();
        }
    }

    /// <summary>
    /// Phase内の敵グループのデータ。
    /// </summary>
    [Serializable]
    public class PhaseEnemyData
    {
        public string EnemyID { get; private set; }
        public int SpawnCount { get; private set; }
        public float SpawnInterval { get; private set; }

        public PhaseEnemyData(
            string enemyID,
            int spawnCount,
            float spawnInterval)
        {
            EnemyID = enemyID;
            SpawnCount = spawnCount;
            SpawnInterval = spawnInterval;
        }
    }

    // =========================================================
    // Unity Lifecycle
    // =========================================================

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    // =========================================================
    // Loading
    // =========================================================

    /// <summary>
    /// リソースの読み込みを開始する。
    /// 現在はPhaseData.csvを同期読み込みする。
    /// </summary>
    public void StartLoading()
    {
        if (isLoading)
        {
            Debug.LogWarning("ResourceManager: 既に読み込み中です。");
            return;
        }

        if (isLoaded)
        {
            Debug.LogWarning("ResourceManager: 読み込みは既に完了しています。");
            return;
        }

        isLoading = true;
        phaseDataList.Clear();

        try
        {
            LoadPhaseData();

            isLoaded = true;
            isLoading = false;

            Debug.Log("ResourceManager: リソースの読み込みが完了しました。");
            OnLoadCompleted?.Invoke();
        }
        catch (Exception e)
        {
            phaseDataList.Clear();

            isLoaded = false;
            isLoading = false;

            string errorMessage =
                $"ResourceManager: リソースの読み込みに失敗しました。\n{e.Message}";

            Debug.LogError(errorMessage);
            OnLoadFailed?.Invoke(errorMessage);
        }
    }

    /// <summary>
    /// PhaseData.csvを読み込む。
    /// </summary>
    private void LoadPhaseData()
    {
        string filePath = Path.Combine(
            Application.streamingAssetsPath,
            phaseDataFileName
        );

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"PhaseData.csvが見つかりません: {filePath}"
            );
        }

        string[] lines = File.ReadAllLines(filePath);

        if (lines.Length <= 1)
        {
            throw new Exception("PhaseData.csvにデータがありません。");
        }

        // 先頭行はヘッダーとして読み飛ばす
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            ParsePhaseDataLine(line, i + 1);
        }

        if (phaseDataList.Count == 0)
        {
            throw new Exception("有効なPhaseデータがありません。");
        }

        // Phase番号順に並べる
        phaseDataList.Sort(
            (a, b) => a.PhaseNum.CompareTo(b.PhaseNum)
        );

        Debug.Log(
            $"ResourceManager: {phaseDataList.Count}個のPhaseを読み込みました。"
        );
    }

    /// <summary>
    /// CSVの1行を解析してPhaseデータに追加する。
    /// </summary>
    private void ParsePhaseDataLine(string line, int lineNumber)
    {
        string[] columns = line.Split(',');

        if (columns.Length != 5)
        {
            throw new FormatException(
                $"CSVの{lineNumber}行目の列数が不正です。"
            );
        }

        if (!int.TryParse(columns[0].Trim(), out int phaseNum))
        {
            throw new FormatException(
                $"CSVの{lineNumber}行目: PhaseNumが不正です。"
            );
        }

        string enemyID = columns[1].Trim();

        if (string.IsNullOrEmpty(enemyID))
        {
            throw new FormatException(
                $"CSVの{lineNumber}行目: EnemyIDが空です。"
            );
        }

        if (!int.TryParse(columns[2].Trim(), out int spawnCount)
            || spawnCount <= 0)
        {
            throw new FormatException(
                $"CSVの{lineNumber}行目: SpawnCountが不正です。"
            );
        }

        if (!float.TryParse(
                columns[3].Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out float spawnInterval)
            || spawnInterval < 0.0f)
        {
            throw new FormatException(
                $"CSVの{lineNumber}行目: SpawnIntervalが不正です。"
            );
        }

        if (!int.TryParse(
                columns[4].Trim(),
                out int clearRequiredCount)
            || clearRequiredCount <= 0)
        {
            throw new FormatException(
                $"CSVの{lineNumber}行目: ClearRequiredCountが不正です。"
            );
        }

        if (phaseNum <= 0)
        {
            throw new FormatException(
                $"CSVの{lineNumber}行目: PhaseNumは1以上にしてください。"
            );
        }

        // 同じPhase番号のデータを検索
        PhaseData phaseData = phaseDataList.Find(
            data => data.PhaseNum == phaseNum
        );

        // Phaseがまだ存在しない場合は新規作成
        if (phaseData == null)
        {
            phaseData = new PhaseData(
                phaseNum,
                clearRequiredCount
            );

            phaseDataList.Add(phaseData);
        }
        else
        {
            // 同一Phase内のClearRequiredCountを確認
            if (phaseData.ClearRequiredCount != clearRequiredCount)
            {
                throw new FormatException(
                    $"CSVの{lineNumber}行目: " +
                    $"Phase {phaseNum} のClearRequiredCountが一致しません。"
                );
            }
        }

        // 敵グループを追加
        PhaseEnemyData enemyData = new PhaseEnemyData(
            enemyID,
            spawnCount,
            spawnInterval
        );

        phaseData.Enemies.Add(enemyData);
    }

    // =========================================================
    // Data Access
    // =========================================================

    /// <summary>
    /// 指定したPhase番号のデータを取得する。
    /// 存在しない場合はnullを返す。
    /// </summary>
    public PhaseData GetPhaseData(int phaseNum)
    {
        if (!isLoaded)
        {
            Debug.LogWarning(
                "ResourceManager: まだリソースが読み込まれていません。"
            );

            return null;
        }

        return phaseDataList.Find(
            data => data.PhaseNum == phaseNum
        );
    }

    // =========================================================
    // Release
    // =========================================================

    /// <summary>
    /// 読み込んだリソースデータを解放する。
    /// </summary>
    public void ReleaseResources()
    {
        if (isLoading)
        {
            Debug.LogWarning(
                "ResourceManager: 読み込み中は解放できません。"
            );

            return;
        }

        phaseDataList.Clear();
        isLoaded = false;

        Debug.Log("ResourceManager: リソースを解放しました。");
    }
}
