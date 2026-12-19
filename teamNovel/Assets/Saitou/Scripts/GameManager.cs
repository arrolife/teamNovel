using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Android;

public class gameManager : MonoBehaviour
{

    public TMP_Text Main1Text; //メイン1テキスト
    public TMP_Text Main2Text; //メイン2テキスト
    public TMP_Text Main3Text; //メイン3テキスト
    public TMP_Text Main4Text; //【追加】メイン4テキスト
    public GameObject Choice1Button; //選択肢１ボタン
    public GameObject Choice2Button; //選択肢２ボタン
    public GameObject Choice3Button; //選択肢３ボタン
    public GameObject NameInput; //名前入力のInputField
    public TMP_Text Choice1Text; //選択肢１テキスト
    public TMP_Text Choice2Text; //選択肢２テキスト
    public TMP_Text Choice3Text; //選択肢３テキスト
    public Image LeftImage; //左側に立つキャラ
    public Image RightImage; //右側に立つキャラ
    public Image DownImage; //【追加】下に表示する画像
    public Image Bubble1; //吹き出し1
    public Image Bubble2; //吹き出し2
    public Image Bubble3; //吹き出し3
    public Image Bubble4; //【追加】吹き出し4
    public Image SubBubble;  //【追加】downのキャラ用の吹き出し
    public TMP_Text SubText; //【追加】downのキャラ用のテキスト
    public TMP_Text LeftName; //左側に立つキャラの名前
    public TMP_Text RightName; //右側に立つキャラの名前

    public Image BackGround;
    [SerializeField] private string _titleSceneName = "TitleScene"; //タイトルのシーン名

    private int NextBubble = 1; //次表示する吹き出し（1〜4）
    private int NowText = 1; //現在再生中のテキスト（1〜4）
    private TMP_Text _currentText; //【追加】今文字送りしているテキスト

    public ScreenFadeController Fade; // 暗転用
    public HeartMove Heart; //【追加】ハート

    [SerializeField]
    private float _delayDuration = 0.1f; // 次の文字を表示するまでの時間[s]
    private Coroutine _showCoroutine; //二重実行を防ぐ

    //吹き出しの移動用
    [Header("吹き出しの移動")]
    [SerializeField] private float _bubbleMoveDistance = 300f; // 1段上げる距離（吹き出しの高さ＋余白）
    [SerializeField] private float _bubbleMoveDuration = 0.25f; // 移動にかける時間[s]
    [SerializeField] private int _maxVisibleStep = 2; //【追加】画面に残す最大の段数（3段なら 0,1,2 なので 2）

    private Image[] _bubbles;                   //【追加】吹き出し1〜4をまとめた配列
    private TMP_Text[] _mainTexts;              //【追加】メインテキスト1〜4をまとめた配列
    private RectTransform[] _bubbleRects;       // 各吹き出しのRectTransform
    private CanvasGroup[] _bubbleGroups;        //【追加】フェード用のCanvasGroup（自動で追加される）
    private int[] _bubbleStep;                  //【追加】各吹き出しが今何段目にいるか（0=一番下）
    private bool[] _bubbleLeaving;              //【追加】消えている最中かどうか
    private Coroutine[] _bubbleMoveCoroutines;  // 各吹き出しの移動コルーチン
    private Vector2 _bubbleBottomPos;           // 一番下の位置（Bubble1の初期位置）

    //【追加】キャラ別の吹き出し
    [SerializeField] private int _bubbleDownStep = 2; //この段数に来たら下向きにする（0=一番下）
    private Dictionary<string, string> _bubblePass = new Dictionary<string, string>(); //BubbleImage.csv: id → pass
    private Dictionary<string, Sprite> _bubbleSpriteCache = new Dictionary<string, Sprite>();
    private Sprite[] _defaultBubbleSprites; //Inspectorで設定されている元の画像
    private int[] _bubbleChara;                 //各吹き出しを使っているキャラ番号（0=未指定）
    private bool[] _bubbleIsRight;              //右の吹き出しかどうか
    private bool[] _bubbleAlwaysUp;             //常に上向き（downのキャラ）
    private string _leftId = "", _rightId = "", _downId = ""; //今表示中のキャラID


    private int _lineNum = 1; //行番号
    // private int ColumnNum = 0; //列番号 //まだいらなさそう

    private bool _isChoice = false; //選択肢が表示されているかどうか

    //main
    private int _idColumn = 0; //idの列番号 //どのcsvもidを一番左に書くので全部これ使う
    private int _leftColumn = 1; //leftの列番号
    private int _rightColumn = 2; //rightの列番号
    private int _textColumn = 4; //textの列番号
    private int _jump1Column = 5; //jump1の列番号
    private int _jump2Column = 6; //jump2の列番号
    private int _jump3Column = 7; //jump3の列番号
    private int _choice1Column = 11; //choice1の列番号
    private int _choice2Column = 12; //choice2の列番号
    private int _choice3Column = 13; //choice3の列番号
    private int _backgroundColumn = 15;
    private int _comandColumn = -1; //【追加】comandの列番号（無ければ -1）
    private int _downColumn = -1; //【変更】0 → -1（列が無いシナリオで id列を読まないため
    private int _speakerColumn = -1; //【追加】speakerの列番号
    private int _leftheartColumn = 0;
    private int _rightheartColumn = 0;

    
    //character //background
    private int _passColumn = 1; //passの列番号
    private int _nameColumn = 2; //nameの列番号


    private TextAsset MainCsvFile; //MainCSVファイル
    private string CurrentScenario; //現在のシナリオ
    private List<string[]> MainCsvData = new List<string[]>(); //MainCSVファイルの中身を入れるリスト

    private TextAsset CharacterCsvFile; //CharacterCSVファイル
    private List<string[]> CharacterCsvData = new List<string[]>(); //CharacterCSVファイルの中身を入れるリスト

    private TextAsset BackGroundCsvFile; //BackGroundCSVファイル
    private List<string[]> BackGroundCsvData = new List<string[]>(); //BackGroundCSVファイルの中身を入れるリスト

    //縦書き用
    private static readonly HashSet<char> SmallChars = new HashSet<char>(
        "ぁぃぅぇぉっゃゅょゎゕゖ" +
        "ァィゥェォッャュョヮヵヶ"
    );

    private static readonly HashSet<char> PunctuationChars = new HashSet<char>(
        "、。"
    );

    private static readonly HashSet<char> SentenceChars = new HashSet<char>(
        "ー～「」()（）…"
    );

    //===== キャラ枠(leftBox / rightBox の背景画像) =====
    public Image LeftBox;  //左のキャラが乗っている箱(Imageを持つもの)
    public Image RightBox; //右のキャラが乗っている箱(Imageを持つもの)

    private Dictionary<string, string> _framePass = new Dictionary<string, string>();
    private Dictionary<string, Sprite> _frameSpriteCache = new Dictionary<string, Sprite>();
    private bool _frameCsvLoaded = false;

    //FrameImage.csv を読み込む(最初の1回だけ)
    private void LoadFrameCsv()
    {
        if (_frameCsvLoaded) return;
        _frameCsvLoaded = true;

        TextAsset csv = Resources.Load<TextAsset>("FrameImage");
        if (csv == null)
        {
            Debug.LogWarning("FrameImage.csv が見つかりません。枠は元の画像のままになります");
            return;
        }

        StringReader reader = new StringReader(csv.text);
        bool isHeader = true;
        while (reader.Peek() != -1)
        {
            string line = reader.ReadLine();
            if (isHeader) { isHeader = false; continue; }
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] cols = line.Split(',');
            if (cols.Length < 2) continue;
            _framePass[cols[0].Trim()] = cols[1].Trim();
        }
    }

    //idのキャラに合わせて、箱の枠画像を切り替える(空欄・9・キャラ番号が無いときは変えない)
    private void SetFrameSprite(string id, Image box, string side)
    {
        if (box == null)
        {
            Debug.LogWarning("枠: " + side + " の Box が未設定です");
            return;
        }

        int chara = CharaOf(id);
        if (chara == 0) return;

        LoadFrameCsv();

        string key = chara + "_" + side;
        Sprite sprite;
        if (!_frameSpriteCache.TryGetValue(key, out sprite))
        {
            string path;
            if (!_framePass.TryGetValue(key, out path))
            {
                Debug.LogWarning("FrameImage.csv にidがありません: " + key);
                return;
            }

            sprite = Resources.Load<Sprite>(path);
            if (sprite == null)
            {
                Debug.LogWarning("枠画像が読み込めません: Resources/" + path + "(Texture Type が Sprite か確認)");
                return;
            }
            _frameSpriteCache[key] = sprite;
        }

        box.sprite = sprite;
        Debug.Log("枠を変更: " + box.name + " → " + key);
    }


    void Start()
    {
        //【追加】吹き出し関連の配列を準備（BubbleHideより前に必要）
        _bubbles = new Image[] { Bubble1, Bubble2, Bubble3, Bubble4 };
        _mainTexts = new TMP_Text[] { Main1Text, Main2Text, Main3Text, Main4Text };

        int n = _bubbles.Length;
        _bubbleRects = new RectTransform[n];
        _bubbleGroups = new CanvasGroup[n];
        _bubbleStep = new int[n];
        _bubbleLeaving = new bool[n];
        _bubbleMoveCoroutines = new Coroutine[n];

        _defaultBubbleSprites = new Sprite[n]; //【追加】
        _bubbleChara = new int[n];             //【追加】
        _bubbleIsRight = new bool[n];          //【追加】
        _bubbleAlwaysUp = new bool[n];         //【追加】

        for (int i = 0; i < n; i++)
        {
            _bubbleRects[i] = _bubbles[i].rectTransform;

            _defaultBubbleSprites[i] = _bubbles[i].sprite; //【追加】

            //CanvasGroupが無ければ自動で追加
            CanvasGroup g = _bubbles[i].GetComponent<CanvasGroup>();
            if (g == null) g = _bubbles[i].gameObject.AddComponent<CanvasGroup>();
            _bubbleGroups[i] = g;
        }

        //一番下の位置 = Bubble1の初期位置
        _bubbleBottomPos = _bubbleRects[0].anchoredPosition;

        //吹き出しを隠す
        BubbleHide();

        //選択肢ボタンを隠す
        ChoiceButtonHide();

        //NameInputを隠す
        NameInput.SetActive(false);

        //Character CSV
        CharacterCsvFile = Resources.Load("CharacterImage") as TextAsset;

        StringReader characterreader = new StringReader(CharacterCsvFile.text);

        while (characterreader.Peek() != -1)
        {
            string line = characterreader.ReadLine();
            CharacterCsvData.Add(line.Split(','));
        }

        //Background CSV
        BackGroundCsvFile = Resources.Load("BackGround") as TextAsset;

        StringReader backgroundreader = new StringReader(BackGroundCsvFile.text);

        while (backgroundreader.Peek() != -1)
        {
            string line = backgroundreader.ReadLine();
            BackGroundCsvData.Add(line.Split(','));
        }

        //【追加】Bubble CSV（キャラ別の吹き出し）
        TextAsset bubbleCsv = Resources.Load<TextAsset>("BubbleImage");
        if (bubbleCsv == null)
        {
            Debug.LogWarning("BubbleImage.csv が見つかりません。吹き出しは元の画像のままになります");
        }
        else
        {
            StringReader bubbleReader = new StringReader(bubbleCsv.text);
            bool isHeader = true;
            while (bubbleReader.Peek() != -1)
            {
                string line = bubbleReader.ReadLine();
                if (isHeader) { isHeader = false; continue; }
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] cols = line.Split(',');
                if (cols.Length < 2) continue;
                _bubblePass[cols[0].Trim()] = cols[1].Trim();
            }
        }

        //Character CSVの列番号をセット
        CharacterColumnSet();

        //最初に再生するシナリオ
        //LoadScenario(ScenarioList.PROLOGUE);
        LoadScenario(ScenarioList.LILY);


    }

    public void LoadScenario(string scenarioName)
    {
        //文字送りが実行中なら停止
        if (_showCoroutine != null)
        {
            StopCoroutine(_showCoroutine);
            _showCoroutine = null;
        }

        //前のシナリオデータを削除
        MainCsvData.Clear();

        //状態をリセット
        _lineNum = 1;
        NextBubble = 1;
        NowText = 1;
        _isChoice = false;

        //吹き出し・選択肢を隠す
        BubbleHide();
        ChoiceButtonHide();
        ResetCharacters(); //【追加】

        //CSVを読み込む
        MainCsvFile = Resources.Load<TextAsset>(scenarioName);

        if (MainCsvFile == null)
        {
            Debug.LogError("シナリオが見つかりません: " + scenarioName);
            return;
        }

        //CSVを1行ずつ読み込む
        StringReader reader = new StringReader(MainCsvFile.text);

        while (reader.Peek() != -1)
        {
            string line = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) continue; //【追加】空行は無視
            MainCsvData.Add(line.Split(','));
        }

        //CSVの列番号をセット
        MainColumnNumSet();

        //データが存在するか確認
        if (MainCsvData.Count <= 1)
        {
            Debug.LogError("シナリオCSVにデータがありません");
            return;
        }

        //memo行をスキップ
        if (MainCsvData[_lineNum][_idColumn] == "memo")
        {
            _lineNum++;
        }

        //現在のシナリオを保存
        CurrentScenario = scenarioName;

        Debug.Log("シナリオ開始: " + CurrentScenario);

        //シナリオを表示
        AllSet();
    }

    private void Update()
    {
        //【変更】ハートを触っている間、またはHeartPanelが表示中は会話送りを無視する
        if (!_isChoice && !_isStill && !Fade.IsFading && !HeartMove.IsTouching && !Heart.IsPanelOpen)
        {
            if (ClickInput.WasClicked())
            {
                MainButtonClick();
            }
        }
    }


    //character内の各columnの位置を探す //background内も同じ位置のためこれでセットしたことにする
    private void CharacterColumnSet()
    {
        //""の中身が正しいか必ず確認
        for (int i = 0; i < CharacterCsvData[0].Length; i++)
        {

            if (CharacterCsvData[0][i] == "pass")
            {
                _passColumn = i;
            }

            if (CharacterCsvData[0][i] == "name")
            {
                _nameColumn = i;
            }
        }
    }


    //maincsv内の各columnの位置を探す
    private void MainColumnNumSet()
    {

        //""の中身が正しいか必ず確認
        _comandColumn = -1; //シナリオごとにリセット
        _downColumn = -1;
        _speakerColumn = -1; //【追加】
        for (int i = 0; i < MainCsvData[0].Length; i++)
        {


            if (MainCsvData[0][i] == "id")
            {
                _idColumn = i;
            }
            else if (MainCsvData[0][i] == "left")
            {
                _leftColumn = i;
            }
            else if (MainCsvData[0][i] == "right")
            {
                _rightColumn = i;
            }
            else if (MainCsvData[0][i] == "text")
            {
                _textColumn = i;
            }
            else if (MainCsvData[0][i] == "choice1")
            {
                _choice1Column = i;
            }
            else if (MainCsvData[0][i] == "choice2")
            {
                _choice2Column = i;
            }
            else if (MainCsvData[0][i] == "choice3")
            {
                _choice3Column = i;
            }
            else if (MainCsvData[0][i] == "jump1")
            {
                _jump1Column = i;
            }
            else if (MainCsvData[0][i] == "jump2")
            {
                _jump2Column = i;
            }
            else if (MainCsvData[0][i] == "jump3")
            {
                _jump3Column = i;
            }
            else if (MainCsvData[0][i] == "back")
            {
                _backgroundColumn = i;
            }
            else if (MainCsvData[0][i] == "speaker") //【追加】
            {
                _speakerColumn = i;
            }
            else if (MainCsvData[0][i] == "down")
            {
                _downColumn = i;
            }
            else if (MainCsvData[0][i] == "leftheart") //【変更】
            {
                _leftheartColumn = i;
            }
            else if (MainCsvData[0][i] == "rightheart") //【変更】
            {
                _rightheartColumn = i;
            }
            else if (MainCsvData[0][i] == "comand" || MainCsvData[0][i] == "command") //【追加】
            {
                _comandColumn = i;
            }

        }
    }


    //===== 選択肢はクリックしてから出す =====
    private bool _choicePending = false; //会話が終わって、クリックされたら選択肢を出す状態

    //今の行に選択肢があるか
    private bool HasChoice()
    {
        return GetCell(_lineNum, _choice1Column) != "";
    }

    //次の会話に進む処理
    public void MainButtonClick()
    {
        if (_showCoroutine == null)
        {
            //会話が終わっていて、選択肢があるなら、クリックで選択肢を出す
            if (_choicePending)
            {
                _choicePending = false;
                ChoiceCheck();
                return;
            }

            //この行のcomandを確認
            string comand = GetComand(_lineNum);

            if (comand == "next")
            {
                //暗転して、タイトルへ戻る
                StartCoroutine(Fade.FadeTransition(() => SceneManager.LoadScene(_titleSceneName)));
                return;
            }

            if (comand == "fade")
            {
                //暗転して、真っ暗な間に次の会話へ進む
                StartCoroutine(Fade.FadeTransition(() =>
                {
                    BubbleHide(); //前の吹き出しを消す
                    ResetCharacters(); //【変更】キャラ・downの画像・名前もまとめて消す
                    NextBubble = 1;
                    GoNextLine();
                }));
                return;
            }

            GoNextLine();
        }
        else //現在の会話のスキップ処理
        {
            StopCoroutine(_showCoroutine);
            _showCoroutine = null;

            //現在再生中のテキストを全部表示
            if (_currentText != null) _currentText.maxVisibleCharacters = int.MaxValue;

            _choicePending = HasChoice(); //スキップしたときも、選択肢はもう一回クリックしてから出す
        }
    }

    //呼び出すときはこっち
    private void Show()
    {
        _choicePending = false;

        // 前回の演出処理が走っていたら、停止
        if (_showCoroutine != null)
        {
            StopCoroutine(_showCoroutine);
        }

        // １文字ずつ表示する演出のコルーチンを実行する
        _showCoroutine = StartCoroutine(ShowCoroutine());
    }

    //１文字ずつ表示する演出のコルーチン
    private IEnumerator ShowCoroutine()
    {
        var delay = new WaitForSeconds(_delayDuration);

        TMP_Text targetText = _currentText;

        // テキスト全体の長さ
        var length = targetText.text.Length;

        // １文字ずつ表示する演出
        for (var i = 0; i < length; i++)
        {
            // 徐々に表示文字数を増やしていく
            targetText.maxVisibleCharacters = i;

            // 一定時間待機
            yield return delay;
        }

        // 演出が終わったら全ての文字を表示する
        targetText.maxVisibleCharacters = length;

        _showCoroutine = null;

        _choicePending = HasChoice(); //選択肢があれば、次のクリックで出す
    }

    //【追加】次の行へ進める（jumpがあればジャンプ、CSVの最後なら次のシナリオへ）
    private void GoNextLine()
    {
        if (MainCsvData[_lineNum][_jump1Column] == "")
        {
            _lineNum++;
        }
        else
        {
            for (int i = 0; i < MainCsvData.Count; i++)
            {
                if (MainCsvData[i][_idColumn] == MainCsvData[_lineNum][_jump1Column])
                {
                    _lineNum = i;
                    break;
                }
            }
        }

        //CSVの最後まで来た場合
        if (_lineNum >= MainCsvData.Count)
        {
            string next = GetNextScenarioName();
            if (next != null)
            {
                LoadScenario(next);
            }
            else
            {
                _lineNum = MainCsvData.Count - 1; //範囲外にならないよう戻す
            }
            return;
        }

        AllSet();
    }

    //【追加】指定した行のcomandを返す（無ければ空文字）
    private string GetComand(int line)
    {
        if (_comandColumn < 0) return "";
        if (_comandColumn >= MainCsvData[line].Length) return "";
        return MainCsvData[line][_comandColumn].Trim().ToLower();
    }

    //【追加】次のシナリオ名を返す（無い・CSVが見つからないときは null）
    private string GetNextScenarioName()
    {
        string next = ScenarioList.GetNext(CurrentScenario);

        if (next == null)
        {
            Debug.Log("次のシナリオがありません: " + CurrentScenario);
            return null;
        }

        if (Resources.Load<TextAsset>(next) == null)
        {
            Debug.LogWarning("次のシナリオCSVが見つかりません: " + next);
            return null;
        }

        return next;
    }


    //選択肢がその会話にあるかチェック
    private void ChoiceCheck()
    {
        if (MainCsvData[_lineNum][_choice1Column] != "") //次の行の選択肢の有無を確認
        {
            //選択肢があった場合
            BubbleHide();
            Choice1Button.SetActive(true);
            NextBubble = 1;
            Choice1Text.text = MainCsvData[_lineNum][_choice1Column];
            _isChoice = true;

        }
        if (MainCsvData[_lineNum][_choice2Column] != "")
        {
            Choice2Button.SetActive(true);
            Choice2Text.text = MainCsvData[_lineNum][_choice2Column];

        }
        if (MainCsvData[_lineNum][_choice3Column] != "")
        {
            Choice3Button.SetActive(true);
            Choice3Text.text = MainCsvData[_lineNum][_choice3Column];

        }
    }


    //テキストに表示
    //この処理にはShow()を含む
    //Main1Textの_lineNumや_textColumnの値はこの関数外で指定したい
    private void TextSet()
    {
        //Show()の前に文字送りさせたい文章を指定
        //そのうちこの処理をShow()の中に入れる可能性あり

        //縦書き用　今はいらない
        /*
        string src = MainCsvData[_lineNum][_textColumn];
        var sb = new System.Text.StringBuilder();

        sb.Append("<rotate=90>");

        foreach (var c in src)
        {
            switch (c)
            {
                case var _ when SentenceChars.Contains(c):
                    sb.Append($"</rotate>{c}<rotate=90>");
                    break;

                case var _ when SmallChars.Contains(c):
                    sb.Append($"<voffset=0.2em>{c}</voffset>");
                    break;

                case var _ when PunctuationChars.Contains(c):
                    sb.Append($"<voffset=0.5em>{c}</voffset>");
                    break;

                default:
                    sb.Append(c);
                    break;
            }
        }

        sb.Append("</rotate>");

        string preText = sb.ToString();

        Main1Text.text = preText;
        */

        //【変更】speakerがdownならSubBubble、それ以外はメインの吹き出し
        int speakerChara;
        int speakerPos = FindSpeaker(out speakerChara);
        bool isSub = (speakerPos == 2 && SubBubble != null && SubText != null);

        if (isSub)
        {
            ShowSubBubble(speakerChara);
        }
        else
        {
           
            int index = NextBubble - 1; //NextBubble 1〜4 → 配列の番号 0〜3
            NowText = NextBubble;
            NextBubble = (NextBubble % _bubbles.Length) + 1; //【移動】次に使う吹き出しへ進める
            ShowBubble(index);
            _mainTexts[index].text = MainCsvData[_lineNum][_textColumn];
            _currentText = _mainTexts[index];
        }

        //文字送り
        Show();

        //Leftの名前をセット
        //ifの条件がImageSetと同じだからそのうち一緒にまとめてもいいかも
        if (MainCsvData[_lineNum][_leftColumn] != "")
        {
            for (int i = 0; i < CharacterCsvData.Count; i++)
            {

                if (CharacterCsvData[i][_idColumn] == MainCsvData[_lineNum][_leftColumn])
                {
                    LeftName.text = CharacterCsvData[i][_nameColumn];
                }
            }
        }

        //Rightの名前をセット
        if (MainCsvData[_lineNum][_rightColumn] != "")
        {
            for (int i = 0; i < CharacterCsvData.Count; i++)
            {
                if (CharacterCsvData[i][_idColumn] == MainCsvData[_lineNum][_rightColumn])
                {
                    RightName.text = CharacterCsvData[i][_nameColumn];
                }
            }
        }
    }


    //それぞれの選択に応じた処理を行う
    public void Choice1Click()
    {
        ChoiceButtonHide();
        Bubble1.gameObject.SetActive(true);

        //ジャンプ先のIDを検索してそこの会話に飛ぶ
        for (int i = 0; i < MainCsvData.Count; i++) //csvDataリストの条件を満たす値の数（全て)
        {

            if (MainCsvData[i][_idColumn] == MainCsvData[_lineNum][_jump1Column])
            {

                _lineNum = i;
                AllSet();
                break;
            }

        }

    }

    public void Choice2Click()
    {
        ChoiceButtonHide();
        Bubble1.gameObject.SetActive(true);

        for (int i = 0; i < MainCsvData.Count; i++) //csvDataリストの条件を満たす値の数（全て)
        {

            if (MainCsvData[i][_idColumn] == MainCsvData[_lineNum][_jump2Column])
            {

                _lineNum = i;
                AllSet();
                break;
            }

        }

    }

    public void Choice3Click()
    {
        ChoiceButtonHide();
        Bubble1.gameObject.SetActive(true);

        for (int i = 0; i < MainCsvData.Count; i++) //csvDataリストの条件を満たす値の数（全て)
        {

            if (MainCsvData[i][_idColumn] == MainCsvData[_lineNum][_jump3Column])
            {

                _lineNum = i;
                AllSet();
                break;
            }

        }

    }

    //選択肢ボタンを隠す
    private void ChoiceButtonHide()
    {
        Choice1Button.SetActive(false);
        Choice2Button.SetActive(false);
        Choice3Button.SetActive(false);
        _isChoice = false;
    }

    //【変更】吹き出しを全部隠して、位置・透明度・段数も初期状態に戻す
    private void BubbleHide()
    {
        for (int i = 0; i < _bubbles.Length; i++)
        {
            StopBubbleMove(i);
            ResetBubble(i);
            _bubbles[i].gameObject.SetActive(false);
        }
        HideSubBubble(); //【追加】
    }

    //【追加】吹き出しを初期状態（一番下・不透明・0段目）に戻す
    private void ResetBubble(int index)
    {
        _bubbleStep[index] = 0;
        _bubbleLeaving[index] = false;
        _bubbleRects[index].anchoredPosition = _bubbleBottomPos;
        _bubbleGroups[index].alpha = 1f;
    }

    //【変更】index番目の吹き出しを一番下に表示し、表示中の他の吹き出しを1段上げる
    //上げた結果「最大段数」を超えた吹き出しは、上に動きながらフェードアウトして消える
    //index番目の吹き出しを一番下に表示し、表示中の他の吹き出しを1段上げる
    //上げた結果「最大段数」を超えた吹き出しは、上に動きながらフェードアウトして消える
    private void ShowBubble(int index)
    {
        for (int i = 0; i < _bubbles.Length; i++)
        {
            if (i == index) continue;                         //【復活】新しい吹き出し自身は対象外
            if (!_bubbles[i].gameObject.activeSelf) continue; //【復活】非表示のものは対象外
            if (_bubbleLeaving[i]) continue;                  //【復活】消えている最中のものは対象外

            _bubbleStep[i]++;
            bool leave = _bubbleStep[i] > _maxVisibleStep;    //最大段数を超えたら消える
            if (leave)
            {
                _bubbleLeaving[i] = true;
            }
            else
            {
                ApplyBubbleSprite(i); //段数が変わったので向きを更新
            }
            StartBubbleMove(i, leave);
        }

        StopBubbleMove(index);
        ResetBubble(index);
        AssignBubbleSpeaker(index); //話しているキャラを決めて画像をセット

        //4つの吹き出しの中で、一番手前（Hierarchyの一番下）の位置を探す
        int frontIndex = 0;
        for (int i = 0; i < _bubbles.Length; i++)
        {
            frontIndex = Mathf.Max(frontIndex, _bubbles[i].transform.GetSiblingIndex());
        }
        //新しい吹き出しを、吹き出しの中で一番手前に移動
        _bubbles[index].transform.SetSiblingIndex(frontIndex);

        _bubbles[index].gameObject.SetActive(true);
    }

    //吹き出しの移動開始（fadeOut が true なら、移動しながらフェードアウトして消す）
    private void StartBubbleMove(int index, bool fadeOut)
    {
        if (_bubbleMoveCoroutines[index] != null)
        {
            StopCoroutine(_bubbleMoveCoroutines[index]);
        }

        //今の段数から移動先を計算
        Vector2 end = _bubbleBottomPos + new Vector2(0f, _bubbleMoveDistance * _bubbleStep[index]);
        _bubbleMoveCoroutines[index] = StartCoroutine(BubbleMoveRoutine(index, end, fadeOut));
    }

    //吹き出しの移動停止
    private void StopBubbleMove(int index)
    {
        if (_bubbleMoveCoroutines[index] != null)
        {
            StopCoroutine(_bubbleMoveCoroutines[index]);
            _bubbleMoveCoroutines[index] = null;
        }
    }

    //【変更】この行のspeakerから、吹き出しのキャラ・左右を決めて画像をセットする
    private void AssignBubbleSpeaker(int index)
    {
        _bubbleChara[index] = 0;
        _bubbleIsRight[index] = false;
        _bubbleAlwaysUp[index] = false;

        int chara;
        int pos = FindSpeaker(out chara);

        if (pos < 0)
        {
            if (chara > 0)
            {
                Debug.LogWarning("speaker " + chara + " のキャラが left/right/down に見つかりません: " + MainCsvData[_lineNum][_idColumn]);
            }
            ApplyBubbleSprite(index); //speakerが無い・見つからないときは元の画像
            return;
        }

        _bubbleChara[index] = chara;
        _bubbleIsRight[index] = (pos == 1);
        _bubbleAlwaysUp[index] = (pos == 2);
        ApplyBubbleSprite(index);
    }

    //【追加】話しているキャラの位置を返す（0=left 1=right 2=down、見つからなければ -1）
    //chara にはspeakerの数字が入る（speaker列が空欄なら 0）
    private int FindSpeaker(out int chara)
    {
        chara = 0;
        string speaker = GetCell(_lineNum, _speakerColumn);
        if (speaker == "" || !int.TryParse(speaker, out chara) || chara < 1)
        {
            chara = 0;
            return -1;
        }

        string[] rowCells = { GetCell(_lineNum, _leftColumn), GetCell(_lineNum, _rightColumn), GetCell(_lineNum, _downColumn) };
        string[] nowIds = { _leftId, _rightId, _downId };

        //この行で指定された位置を優先
        for (int p = 0; p < 3; p++)
        {
            if (rowCells[p] != "9" && CharaOf(rowCells[p]) == chara) return p;
        }
        //なければ今表示中のキャラから探す
        for (int p = 0; p < 3; p++)
        {
            if (CharaOf(nowIds[p]) == chara) return p;
        }
        return -1;
    }

    //【追加】downのキャラ用の吹き出しを表示して、台詞をセットする
    private void ShowSubBubble(int chara)
    {
        Sprite sprite = GetBubbleSprite(chara + "_left_up"); //downのキャラは左・上向き固定
        if (sprite != null) SubBubble.sprite = sprite;

        SubBubble.gameObject.SetActive(true);
        SubText.text = MainCsvData[_lineNum][_textColumn];
        _currentText = SubText;
    }

    //【追加】
    private void HideSubBubble()
    {
        if (SubBubble != null) SubBubble.gameObject.SetActive(false);
    }

    //【追加】downの画像を隠して、downのキャラ情報もリセットする
    private void HideDownImage()
    {
        if (DownImage != null) DownImage.gameObject.SetActive(false);
        _downId = "";
    }

    //【追加】キャラ・名前の表示と記録をリセットする
    private void ResetCharacters()
    {
        if (LeftImage != null) LeftImage.gameObject.SetActive(false);
        if (RightImage != null) RightImage.gameObject.SetActive(false);
        HideDownImage(); //downの画像を隠して _downId もリセット
        if (LeftName != null) LeftName.text = "";
        if (RightName != null) RightName.text = "";
        _leftId = "";
        _rightId = "";
    }

    //【追加】キーに対応する吹き出し画像を返す（無ければ null）
    private Sprite GetBubbleSprite(string key)
    {
        Sprite sprite;
        if (_bubbleSpriteCache.TryGetValue(key, out sprite)) return sprite;

        string path;
        if (!_bubblePass.TryGetValue(key, out path))
        {
            Debug.LogWarning("BubbleImage.csv にidがありません: " + key);
            return null;
        }

        sprite = Resources.Load<Sprite>(path);
        if (sprite == null)
        {
            Debug.LogWarning("吹き出し画像が読み込めません: Resources/" + path);
            return null;
        }

        _bubbleSpriteCache[key] = sprite;
        return sprite;
    }

    //【追加】IDの一番左の数字（キャラ番号）を返す（空欄・9・数字以外は0）
    private int CharaOf(string id)
    {
        if (string.IsNullOrEmpty(id) || id == "9") return 0;
        char c = id[0];
        return (c >= '1' && c <= '6') ? c - '0' : 0;
    }

    //右のキャラの吹き出しで、テキストを左へずらす量
    [SerializeField] private float _rightTextShift = 9.5f;
    private Vector2[] _mainTextBasePos; //各テキストの元の位置

    //【変更】キャラ・左右・段数に合った画像をセットし、右のキャラならテキストを左へずらす
    private void ApplyBubbleSprite(int index)
    {
        //初回だけ、各テキストの元の位置を覚える
        if (_mainTextBasePos == null)
        {
            _mainTextBasePos = new Vector2[_mainTexts.Length];
            for (int i = 0; i < _mainTexts.Length; i++)
            {
                _mainTextBasePos[i] = _mainTexts[i].rectTransform.anchoredPosition;
            }
        }

        //右のキャラのときだけずらす(それ以外は元の位置)
        bool shift = _bubbleChara[index] != 0 && _bubbleIsRight[index];
        _mainTexts[index].rectTransform.anchoredPosition =
            _mainTextBasePos[index] + (shift ? new Vector2(-_rightTextShift, 0f) : Vector2.zero);

        if (_bubbleChara[index] == 0)
        {
            _bubbles[index].sprite = _defaultBubbleSprites[index];
            return;
        }

        string side = _bubbleIsRight[index] ? "right" : "left";
        bool faceDown = !_bubbleAlwaysUp[index] && _bubbleStep[index] >= _bubbleDownStep;
        string key = _bubbleChara[index] + "_" + side + (faceDown ? "_down" : "_up");

        Sprite sprite = GetBubbleSprite(key);
        if (sprite != null) _bubbles[index].sprite = sprite;
    }

    //【変更】吹き出しを滑らかに移動させるコルーチン（フェードアウト対応）
    private IEnumerator BubbleMoveRoutine(int index, Vector2 end, bool fadeOut)
    {
        Vector2 start = _bubbleRects[index].anchoredPosition;
        float startAlpha = _bubbleGroups[index].alpha;
        float elapsed = 0f;

        while (elapsed < _bubbleMoveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _bubbleMoveDuration);

            //透明度は等速で変える
            if (fadeOut)
            {
                _bubbleGroups[index].alpha = Mathf.Lerp(startAlpha, 0f, t);
            }

            //位置は ease out（最初速く、最後ゆっくり）
            float easedT = 1f - (1f - t) * (1f - t);
            _bubbleRects[index].anchoredPosition = Vector2.Lerp(start, end, easedT);
            yield return null;
        }

        _bubbleRects[index].anchoredPosition = end;
        _bubbleMoveCoroutines[index] = null;

        //フェードアウトが終わったら、非表示にして初期状態に戻す
        if (fadeOut)
        {
            _bubbles[index].gameObject.SetActive(false);
            ResetBubble(index);
        }
    }

    //テキスト・キャラクター・背景をまとめてセット
    //===== スチル(一枚絵) =====
    public Image StillImage; //スチルを表示するImage(Hierarchyの still)
    [SerializeField] private float _stillFadeDuration = 1f; //フェードにかける時間[s]
    [SerializeField] private float _stillHoldTime = 3f;     //表示したままにする時間[s]

    private bool _isStill = false; //スチル表示中(この間は操作を受け付けない)
    private CanvasGroup _stillGroup;
    private Dictionary<string, string> _stillPass = new Dictionary<string, string>();
    private Dictionary<string, Sprite> _stillSpriteCache = new Dictionary<string, Sprite>();
    private bool _stillCsvLoaded = false;

    //テキスト・キャラクター・背景をまとめてセット(行にstillがあればスチルを先に出す)
    private void AllSet()
    {
        string still = GetCell(_lineNum, FindHeaderColumn("still"));
        if (still != "" && StillImage != null)
        {
            StartCoroutine(StillRoutine(still));
            return;
        }

        CharacterImageSet();
        BackGroundSet();
        TextSet();
    }

    //スチルを「フェードイン → 数秒表示 → フェードアウト」で出して、終わったら操作を再開する
    private IEnumerator StillRoutine(string id)
    {
        Sprite sprite = GetStillSprite(id);
        if (sprite == null)
        {
            //画像が無いときはスチルなしで普通に進める
            CharacterImageSet();
            BackGroundSet();
            TextSet();
            yield break;
        }

        _isStill = true;

        if (_stillGroup == null)
        {
            _stillGroup = StillImage.GetComponent<CanvasGroup>();
            if (_stillGroup == null) _stillGroup = StillImage.gameObject.AddComponent<CanvasGroup>();
        }

        //スチルを、暗転用パネルのすぐ手前(他のものより前)に出す
        StillImage.sprite = sprite;
        _stillGroup.alpha = 0f;
        _stillGroup.blocksRaycasts = true;
        StillImage.gameObject.SetActive(true);
        StillImage.transform.SetAsLastSibling();
        if (Fade != null) Fade.transform.SetAsLastSibling();

        //フェードイン
        yield return FadeStill(0f, 1f, _stillFadeDuration);

        //表示したまま待つ(操作は受け付けない)
        yield return new WaitForSeconds(_stillHoldTime);

        //真っ白に覆われている間に、吹き出し・ハート文章をリセットして、キャラと背景を切り替える
        HideHeartText();
        BubbleHide();
        NextBubble = 1;
        CharacterImageSet();
        BackGroundSet();

        //フェードアウト
        yield return FadeStill(1f, 0f, _stillFadeDuration);

        StillImage.gameObject.SetActive(false);
        _stillGroup.blocksRaycasts = false;
        _isStill = false;

        //操作を再開して、この行の会話を表示する
        TextSet();
    }

    //スチルの透明度を変える
    private IEnumerator FadeStill(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            _stillGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        _stillGroup.alpha = to;
    }

    //StillImage.csv を読み込む(最初の1回だけ)
    private void LoadStillCsv()
    {
        if (_stillCsvLoaded) return;
        _stillCsvLoaded = true;

        TextAsset csv = Resources.Load<TextAsset>("StillImage");
        if (csv == null)
        {
            Debug.LogWarning("StillImage.csv が見つかりません");
            return;
        }

        StringReader reader = new StringReader(csv.text);
        bool isHeader = true;
        while (reader.Peek() != -1)
        {
            string line = reader.ReadLine();
            if (isHeader) { isHeader = false; continue; }
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] cols = line.Split(',');
            if (cols.Length < 2) continue;
            _stillPass[cols[0].Trim()] = cols[1].Trim();
        }
    }

    //idに対応するスチル画像を返す(無ければ null)
    private Sprite GetStillSprite(string id)
    {
        LoadStillCsv();

        Sprite sprite;
        if (_stillSpriteCache.TryGetValue(id, out sprite)) return sprite;

        string path;
        if (!_stillPass.TryGetValue(id, out path))
        {
            Debug.LogWarning("StillImage.csv にidがありません: " + id);
            return null;
        }

        sprite = Resources.Load<Sprite>(path);
        if (sprite == null)
        {
            Debug.LogWarning("スチル画像が読み込めません: Resources/" + path + "(Texture Type が Sprite か確認)");
            return null;
        }

        _stillSpriteCache[id] = sprite;
        return sprite;
    }

    //キャラクターのimageをセットする
    private void CharacterImageSet()
    {
        string left = GetCell(_lineNum, _leftColumn);
        string right = GetCell(_lineNum, _rightColumn);
        string down = GetCell(_lineNum, _downColumn);


        SetCharacterSprite(left, LeftImage);
        SetCharacterSprite(right, RightImage);
        SetCharacterSprite(down, DownImage);
        SetFrameSprite(left, LeftBox, "left");
        SetFrameSprite(right, RightBox, "right");

        if (down == "9") HideSubBubble(); //【追加】downに9が入ったら、downの吹き出しも消す

        //【追加】今表示中のキャラIDを記録（空欄は変更なし、9は非表示）
        TrackCurrentId(left, ref _leftId);
        TrackCurrentId(right, ref _rightId);
        TrackCurrentId(down, ref _downId);
    }

    //【追加】
    private void TrackCurrentId(string cell, ref string current)
    {
        if (cell == "") return;
        current = (cell == "9") ? "" : cell;
    }

    //【追加】指定した行・列のセルを返す（列が無い・範囲外のときは空文字）
    private string GetCell(int line, int column)
    {
        if (column < 0) return "";
        if (column >= MainCsvData[line].Length) return "";
        return MainCsvData[line][column].Trim();
    }

    //【変更】idに対応する画像をセットする（"9" なら非表示、空欄なら今のまま）
    private void SetCharacterSprite(string id, Image target)
    {
        if (target == null) return;
        if (id == "") return; //空欄は何も変えない

        //"9" のときは画像を非表示にする
        if (id == "9")
        {
            target.gameObject.SetActive(false);
            return;
        }

        for (int i = 0; i < CharacterCsvData.Count; i++)
        {
            if (CharacterCsvData[i][_idColumn] == id)
            {
                string path = CharacterCsvData[i][_passColumn];
                Sprite sprite = Resources.Load<Sprite>(path);

                if (sprite == null)
                {
                    Debug.LogWarning("画像が読み込めません: Resources/" + path + "  (id=" + id + ")");
                    return;
                }

                target.sprite = sprite;
                target.gameObject.SetActive(true); //【追加】非表示だった場合は再表示
                return;
            }
        }

        Debug.LogWarning("CharacterImage.csv にidがありません: " + id);
    }

    private void BackGroundSet()//ここ調整
    {

        if (MainCsvData[_lineNum][_backgroundColumn] != "")
        {
            for (int i = 0; i < BackGroundCsvData.Count; i++)
            {

                if (BackGroundCsvData[i][_idColumn] == MainCsvData[_lineNum][_backgroundColumn])
                {
                    if (Resources.Load<Sprite>(BackGroundCsvData[i][_passColumn]) == null)
                    {
                        Debug.LogError($"{_passColumn}::is link to null");
                        return;
                    }
                    BackGround.sprite = Resources.Load<Sprite>(BackGroundCsvData[i][_passColumn]);

                }
            }
        }

    }

    

    //===== ハートを置いたときの文章表示 =====
    public TMP_Text HeartText; //ハートを置いたときに出す文章(HeartPanelの手前)
    private Coroutine _heartCoroutine;

    //最初は隠しておく
    private void Awake()
    {
        HideHeartText();
    }

    //ハートを置いたときに呼ぶ(isLeft=true なら leftheart、false なら rightheart の文を出す)
    public void ShowHeartText(bool isLeft)
    {
        HideHeartText();

        if (HeartText == null)
        {
            Debug.LogWarning("HeartText が未設定です(GameManager の Inspector を確認)");
            return;
        }

        string colName = isLeft ? "leftheart" : "rightheart";
        int column = FindHeaderColumn(colName);
        if (column < 0)
        {
            Debug.LogWarning("このシナリオに " + colName + " 列がありません");
            return;
        }

        string s = GetCell(_lineNum, column);
        if (s == "")
        {
            Debug.Log(colName + " が空です: " + MainCsvData[_lineNum][_idColumn]);
            return;
        }

        Debug.Log("ハート文章を表示: " + s);

        HeartText.text = s;
        HeartText.maxVisibleCharacters = 0;
        HeartText.gameObject.SetActive(true);
        HeartText.transform.SetAsLastSibling(); //一番手前に出す(重なり順で隠れないように)
        _heartCoroutine = StartCoroutine(HeartTextRoutine());
    }

    //ハートを持ち上げたときに呼ぶ
    public void HideHeartText()
    {
        if (_heartCoroutine != null)
        {
            StopCoroutine(_heartCoroutine);
            _heartCoroutine = null;
        }
        if (HeartText != null) HeartText.gameObject.SetActive(false);
    }

    //ハート用の文字送り
    private IEnumerator HeartTextRoutine()
    {
        var delay = new WaitForSeconds(_delayDuration);
        int length = HeartText.text.Length;

        for (int i = 0; i < length; i++)
        {
            HeartText.maxVisibleCharacters = i;
            yield return delay;
        }

        HeartText.maxVisibleCharacters = length;
        _heartCoroutine = null;
    }

    //今のシナリオのヘッダー行から、列名の位置を探す(無ければ -1)
    private int FindHeaderColumn(string name)
    {
        if (MainCsvData.Count == 0) return -1;
        string[] header = MainCsvData[0];
        for (int i = 0; i < header.Length; i++)
        {
            if (header[i].Trim() == name) return i;
        }
        return -1;
    }

    

}