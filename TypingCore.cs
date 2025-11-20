using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class TypingCore : MonoBehaviour
{
    //コード参考 https://qiita.com/AkioMabuchi/items/a7afa292b9e47123b222

    [NonSerialized] public TypingManager _typingManager;
    [NonSerialized] public int instantiateNumber;

    [NonSerialized] public string typedColor, typingColor, unTypedColor, completeColor;
    [NonSerialized] public bool inputPossible;
    private string halfWidth = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ -^\\@[];:,./!\"#$%&'()=~|`{}+*<>?_\b\r";
    private string fullWidth = "０１２３４５６７８９ａｂｃｄｅｆｇｈｉｊｋｌｍｎｏｐｑｒｓｔｕｖｗｘｙｚＡＢＣＤＥＦＧＨＩＪＫＬＭＮＯＰＱＲＳＴＵＶＷＸＹＺ　ー＾￥＠「」；：、。・！”＃＄％＆’（）＝～｜｀｛｝＋＊＜＞？＿";


    private bool _isWindows; //追加する
    private bool _isMac; //追加する

    public string[] wordList = new string[3];

    [SerializeField] private TextMeshProUGUI textJapanese; // ここに日本語表示のTextMeshProをアタッチする。
    [SerializeField] private TextMeshProUGUI textKana; // ここにかな表示のTextMeshProをアタッチする。
    [SerializeField] private TextMeshProUGUI textRoman; // ここにローマ字表示のTextMeshProをアタッチする。
    [NonSerialized] public readonly List<char> _roman = new List<char>();
    [NonSerialized] public readonly List<char> _kana = new List<char>();

    private int _romanIndex;

    private void Start()
    {
        typedColor = ColorUtility.ToHtmlStringRGB(Setting.typedColor);
        typingColor = ColorUtility.ToHtmlStringRGB(Setting.typingColor);
        unTypedColor = ColorUtility.ToHtmlStringRGB(Setting.unTypedColor);
        completeColor = ColorUtility.ToHtmlStringRGB(Setting.completeColor);


        // 以下を追加する
        if(SystemInfo.operatingSystem.Contains("Windows"))
        {
            _isWindows = true;
        }

        if(SystemInfo.operatingSystem.Contains("Mac"))
        {
            _isMac = true;
        }
        // ここまで

        InitializeLyric();
    }

    private void OnGUI(){
        if (Event.current.type == EventType.KeyDown && inputPossible){
            switch (InputKey(GetCharFromKeyCode(Event.current.keyCode))){
                case 1: // 正解タイプ時
                    TypeLetter(_roman[_romanIndex]);
                    _romanIndex++;
                    Debug.Log(_roman[_romanIndex]);
                    if (_roman[_romanIndex] == '@'){ // 「@」がタイピングの終わりの判定となる。
                        textRoman.text = "<color=#" + completeColor + ">";
                        textKana.text = "<color=#" + completeColor + ">";
                        for (int i = 0; i < _roman.Count; i++){
                            if(_roman[i] == '@') break;
                            else textRoman.text += _roman[i];
                        }
                        for (int i = 0; i < _kana.Count; i++){
                            if(_kana[i] == '@') break;
                            else textKana.text += _kana[i];
                        }

                        inputPossible = false;
                    }
                    else textRoman.text = GenerateTextRoman();
                    break;
                case 2: // ミスタイプ時
                    break;
            }
        }
    }

    void InitializeLyric()
    {
        _kana.Clear();
        char[] kanaCharacters = wordList[1].ToCharArray();
        foreach (char character in kanaCharacters){
            _kana.Add(character);
        }
        _kana.Add('@');

        typeKanaNum = 0;
        ConvertToKana(1);



        _roman.Clear();

        _romanIndex = 0;

        char[] characters = wordList[2].ToCharArray();
        foreach (char character in characters)
        {
            _roman.Add(character);
        }

        _roman.Add('@');

        textJapanese.text = wordList[0];
        textRoman.text = GenerateTextRoman();

        if(wordList[2] != "") inputPossible = true;
    }

    string GenerateTextRoman()
    {
        string text = "<color=#" + typedColor + ">";
        for (int i = 0; i < _roman.Count; i++)
        {
            if (_roman[i] == '@')
            {
                break;
            }

            if (i == _romanIndex)
            {
                text += "</color><color=#" + typingColor + ">";
                if(_roman[_romanIndex] == ' ') text += "<u>";
            }

            if(i == _romanIndex + 1){
                if(_roman[_romanIndex] == ' ') text += "</u>";;
                text += "</color><color=#" + unTypedColor + ">";
            }


            text += _roman[i];
        }

        text += "</color>";
        text = text.Replace(" ", "_");

        return text;
    }

    int InputKey(char inputChar)
    {
        char prevChar3 = _romanIndex >= 3 ? _roman[_romanIndex - 3] : '\0';
        char prevChar2 = _romanIndex >= 2 ? _roman[_romanIndex - 2] : '\0';
        char prevChar = _romanIndex >= 1 ? _roman[_romanIndex - 1] : '\0';
        char currentChar = _roman[_romanIndex];
        char nextChar = _roman[_romanIndex + 1];
        char nextChar2 = nextChar == '@' ? '@' : _roman[_romanIndex + 2];

        if (inputChar == '\0')
        {
            return 0;
        }

        if (inputChar == currentChar)
        {
            return 1;
        }

        //「い」の柔軟な入力（Windowsのみ）
        if (_isWindows && inputChar == 'y' && currentChar == 'i' &&
            (prevChar == '\0' || prevChar == 'a' || prevChar == 'i' || prevChar == 'u' || prevChar == 'e' ||
            prevChar == 'o'))
        {
            _roman.Insert(_romanIndex, 'y');
            return 1;
        }

        if (_isWindows && inputChar == 'y' && currentChar == 'i' && prevChar == 'n' && prevChar2 == 'n' &&
            prevChar3 != 'n')
        {
            _roman.Insert(_romanIndex, 'y');
            return 1;
        }

        if (_isWindows && inputChar == 'y' && currentChar == 'i' && prevChar == 'n' && prevChar2 == 'x')
        {
            _roman.Insert(_romanIndex, 'y');
            return 1;
        }

        //「う」の柔軟な入力（「whu」はWindowsのみ）
        if (inputChar == 'w' && currentChar == 'u' && (prevChar == '\0' || prevChar == 'a' || prevChar == 'i' ||
                                                    prevChar == 'u' || prevChar == 'e' || prevChar == 'o'))
        {
            _roman.Insert(_romanIndex, 'w');
            return 1;
        }

        if (inputChar == 'w' && currentChar == 'u' && prevChar == 'n' && prevChar2 == 'n' && prevChar3 != 'n')
        {
            _roman.Insert(_romanIndex, 'w');
            return 1;
        }

        if (inputChar == 'w' && currentChar == 'u' && prevChar == 'n' && prevChar2 == 'x')
        {
            _roman.Insert(_romanIndex, 'w');
            return 1;
        }

        if (_isWindows && inputChar == 'h' && prevChar2 != 't' && prevChar2 != 'd' && prevChar == 'w' &&
            currentChar == 'u')
        {
            _roman.Insert(_romanIndex, 'h');
            return 1;
        }

        //「か」「く」「こ」の柔軟な入力（Windowsのみ）
        if (_isWindows && inputChar == 'c' && prevChar != 'k' &&
            currentChar == 'k' && (nextChar == 'a' || nextChar == 'u' || nextChar == 'o'))
        {
            _roman[_romanIndex] = 'c';
            return 1;
        }

        //「く」の柔軟な入力（Windowsのみ）
        if (_isWindows && inputChar == 'q' && prevChar != 'k' && currentChar == 'k' && nextChar == 'u')
        {
            _roman[_romanIndex] = 'q';
            return 1;
        }

        //「し」の柔軟な入力
        if (inputChar == 'h' && prevChar == 's' && currentChar == 'i')
        {
            _roman.Insert(_romanIndex, 'h');
            return 1;
        }

        //「じ」の柔軟な入力
        if (inputChar == 'j' && currentChar == 'z' && nextChar == 'i')
        {
            _roman[_romanIndex] = 'j';
            return 1;
        }

        //「しゃ」「しゅ」「しぇ」「しょ」の柔軟な入力
        if (inputChar == 'h' && prevChar == 's' && currentChar == 'y')
        {
            _roman[_romanIndex] = 'h';
            return 1;
        }

        //「じゃ」「じゅ」「じぇ」「じょ」の柔軟な入力
        if (inputChar == 'z' && prevChar != 'j' && currentChar == 'j' &&
            (nextChar == 'a' || nextChar == 'u' || nextChar == 'e' || nextChar == 'o'))
        {
            _roman[_romanIndex] = 'z';
            _roman.Insert(_romanIndex + 1, 'y');
            return 1;
        }

        if (inputChar == 'y' && prevChar == 'j' &&
            (currentChar == 'a' || currentChar == 'u' || currentChar == 'e' || currentChar == 'o'))
        {
            _roman.Insert(_romanIndex, 'y');
            return 1;
        }

        if (inputChar == 'i' && prevChar == 'j' &&
            (currentChar == 'a' || currentChar == 'u' || currentChar == 'e' || currentChar == 'o'))
        {
            _roman.Insert(_romanIndex, 'i');
            _roman.Insert(_romanIndex + 1, 'l');
            return 1;
        }

        //「し」「せ」の柔軟な入力（Windowsのみ）
        if (_isWindows && inputChar == 'c' && prevChar != 's' && currentChar == 's' &&
            (nextChar == 'i' || nextChar == 'e'))
        {
            _roman[_romanIndex] = 'c';
            return 1;
        }

        //「ち」の柔軟な入力
        if (inputChar == 'c' && prevChar != 't' && currentChar == 't' && nextChar == 'i')
        {
            _roman[_romanIndex] = 'c';
            _roman.Insert(_romanIndex + 1, 'h');
            return 1;
        }

        //「ちゃ」「ちゅ」「ちぇ」「ちょ」の柔軟な入力
        if (inputChar == 'c' && prevChar != 't' && currentChar == 't' && nextChar == 'y')
        {
            _roman[_romanIndex] = 'c';
            return 1;
        }

        //「cya」=>「cha」
        if (inputChar == 'h' && prevChar == 'c' && currentChar == 'y')
        {
            _roman[_romanIndex] = 'h';
            return 1;
        }

        //「つ」の柔軟な入力
        if (inputChar == 's' && prevChar == 't' && currentChar == 'u')
        {
            _roman.Insert(_romanIndex, 's');
            return 1;
        }

        //「つぁ」「つぃ」「つぇ」「つぉ」の柔軟な入力
        if (inputChar == 'u' && prevChar == 't' && currentChar == 's' &&
            (nextChar == 'a' || nextChar == 'i' || nextChar == 'e' || nextChar == 'o'))
        {
            _roman[_romanIndex] = 'u';
            _roman.Insert(_romanIndex + 1, 'x');
            return 1;
        }

        if (inputChar == 'u' && prevChar2 == 't' && prevChar == 's' &&
            (currentChar == 'a' || currentChar == 'i' || currentChar == 'e' || currentChar == 'o'))
        {
            _roman.Insert(_romanIndex, 'u');
            _roman.Insert(_romanIndex + 1, 'x');
            return 1;
        }

        //「てぃ」の柔軟な入力
        if (inputChar == 'e' && prevChar == 't' && currentChar == 'h' && nextChar == 'i')
        {
            _roman[_romanIndex] = 'e';
            _roman.Insert(_romanIndex + 1, 'x');
            return 1;
        }

        //「でぃ」の柔軟な入力
        if (inputChar == 'e' && prevChar == 'd' && currentChar == 'h' && nextChar == 'i')
        {
            _roman[_romanIndex] = 'e';
            _roman.Insert(_romanIndex + 1, 'x');
            return 1;
        }

        //「でゅ」の柔軟な入力
        if (inputChar == 'e' && prevChar == 'd' && currentChar == 'h' && nextChar == 'u')
        {
            _roman[_romanIndex] = 'e';
            _roman.Insert(_romanIndex + 1, 'x');
            _roman.Insert(_romanIndex + 2, 'y');
            return 1;
        }

        //「とぅ」の柔軟な入力
        if (inputChar == 'o' && prevChar == 't' && currentChar == 'w' && nextChar == 'u')
        {
            _roman[_romanIndex] = 'o';
            _roman.Insert(_romanIndex + 1, 'x');
            return 1;
        }
        //「どぅ」の柔軟な入力
        if (inputChar == 'o' && prevChar == 'd' && currentChar == 'w' && nextChar == 'u')
        {
            _roman[_romanIndex] = 'o';
            _roman.Insert(_romanIndex + 1, 'x');
            return 1;
        }

        //「ふ」の柔軟な入力
        if (inputChar == 'f' && currentChar == 'h' && nextChar == 'u')
        {
            _roman[_romanIndex] = 'f';
            return 1;
        }

        //「ふぁ」「ふぃ」「ふぇ」「ふぉ」の柔軟な入力（一部Macのみ）
        if (inputChar == 'w' && prevChar == 'f' &&
            (currentChar == 'a' || currentChar == 'i' || currentChar == 'e' || currentChar == 'o'))
        {
            _roman.Insert(_romanIndex, 'w');
            return 1;
        }

        if (inputChar == 'y' && prevChar == 'f' && (currentChar == 'i' || currentChar == 'e'))
        {
            _roman.Insert(_romanIndex, 'y');
            return 1;
        }

        if (inputChar == 'h' && prevChar != 'f' && currentChar == 'f' &&
            (nextChar == 'a' || nextChar == 'i' || nextChar == 'e' || nextChar == 'o'))
        {
            if (_isMac)
            {
                _roman[_romanIndex] = 'h';
                _roman.Insert(_romanIndex + 1, 'w');
            }
            else
            {
                _roman[_romanIndex] = 'h';
                _roman.Insert(_romanIndex + 1, 'u');
                _roman.Insert(_romanIndex + 2, 'x');
            }
            return 1;
        }

        if (inputChar == 'u' && prevChar == 'f' &&
            (currentChar == 'a' || currentChar == 'i' || currentChar == 'e' || currentChar == 'o'))
        {
            _roman.Insert(_romanIndex, 'u');
            _roman.Insert(_romanIndex + 1, 'x');
            return 1;
        }

        if (_isMac && inputChar == 'u' && prevChar == 'h' && currentChar == 'w' &&
            (nextChar == 'a' || nextChar == 'i' || nextChar == 'e' || nextChar == 'o'))
        {
            _roman[_romanIndex] = 'u';
            _roman.Insert(_romanIndex + 1, 'x');
            return 1;
        }

        //「ん」の柔軟な入力（「n'」には未対応）
        if (inputChar == 'n' && prevChar2 != 'n' && prevChar == 'n' && currentChar != 'a' && currentChar != 'i' &&
            currentChar != 'u' && currentChar != 'e' && currentChar != 'o' && currentChar != 'y')
        {
            _roman.Insert(_romanIndex, 'n');
            return 1;
        }

        if (inputChar == 'x' && prevChar != 'n' && currentChar == 'n' && nextChar != 'a' && nextChar != 'i' &&
            nextChar != 'u' && nextChar != 'e' && nextChar != 'o' && nextChar != 'y')
        {
            if (nextChar == 'n')
            {
                _roman[_romanIndex] = 'x';
            }
            else
            {
                _roman.Insert(_romanIndex, 'x');
            }
            return 1;
        }

        //「うぃ」「うぇ」「うぉ」を分解する
        if (inputChar == 'u' && currentChar == 'w' && nextChar == 'h' &&
        (nextChar2 == 'a' || nextChar2 == 'i' || nextChar2 == 'e' || nextChar2 == 'o' ))
        {
            _roman[_romanIndex] = 'u';
            _roman[_romanIndex] = 'x';
        }

        //「きゃ」「にゃ」などを分解する
        if (inputChar == 'i' && currentChar == 'y' &&
            (prevChar == 'k' || prevChar == 's' || prevChar == 't' || prevChar == 'n' || prevChar == 'h' ||
            prevChar == 'm' || prevChar == 'r' || prevChar == 'g' || prevChar == 'z' || prevChar == 'd' ||
            prevChar == 'b' || prevChar == 'p') &&
            (nextChar == 'a' || nextChar == 'u' || nextChar == 'e' || nextChar == 'o'))
        {
            if (nextChar == 'e')
            {
                _roman[_romanIndex] = 'i';
                _roman.Insert(_romanIndex + 1, 'x');
            }
            else
            {
                _roman.Insert(_romanIndex, 'i');
                _roman.Insert(_romanIndex + 1, 'x');
            }
            return 1;
        }

        //「しゃ」「ちゃ」などを分解する
        if (inputChar == 'i' &&
            (currentChar == 'a' || currentChar == 'u' || currentChar == 'e' || currentChar == 'o') &&
            (prevChar2 == 's' || prevChar2 == 'c') && prevChar == 'h')
        {
            if (nextChar == 'e')
            {
                _roman.Insert(_romanIndex, 'i');
                _roman.Insert(_romanIndex + 1, 'x');
            }
            else
            {
                _roman.Insert(_romanIndex, 'i');
                _roman.Insert(_romanIndex + 1, 'x');
                _roman.Insert(_romanIndex + 2, 'y');
            }
            return 1;
        }

        //「しゃ」を「c」で分解する（Windows限定）
        if (_isWindows && inputChar == 'c' && currentChar == 's' && prevChar != 's' && nextChar == 'y' &&
            (nextChar2 == 'a' || nextChar2 == 'u' || nextChar2 == 'e' || nextChar2 == 'o'))
        {
            if (nextChar2 == 'e')
            {
                _roman[_romanIndex] = 'c';
                _roman[_romanIndex + 1] = 'i';
                _roman.Insert(_romanIndex + 1, 'x');
            }
            else
            {
                _roman[_romanIndex] = 'c';
                _roman.Insert(_romanIndex + 1, 'i');
                _roman.Insert(_romanIndex + 2, 'x');
            }
            return 1;
        }

        //「っ」の柔軟な入力
        if ((inputChar == 'x' || inputChar == 'l') &&
            (currentChar == 'k' && nextChar == 'k' || currentChar == 's' && nextChar == 's' ||
            currentChar == 't' && nextChar == 't' || currentChar == 'g' && nextChar == 'g' ||
            currentChar == 'z' && nextChar == 'z' || currentChar == 'j' && nextChar == 'j' ||
            currentChar == 'd' && nextChar == 'd' || currentChar == 'b' && nextChar == 'b' ||
            currentChar == 'p' && nextChar == 'p'))
        {
            _roman[_romanIndex] = inputChar;
            _roman.Insert(_romanIndex + 1, 't');
            _roman.Insert(_romanIndex + 2, 'u');
            return 1;
        }

        //「っふ」の柔軟な入力（Windows限定）
        if (_isWindows && inputChar == 'f' && currentChar == 'h' && nextChar == 'h' && nextChar2 == 'u')
        {
            _roman[_romanIndex] = 'f';
            _roman[_romanIndex + 1] = 'f';
            return 1;
        }

        //「っか」「っく」「っこ」の柔軟な入力（Windows限定）
        if (_isWindows && inputChar == 'c' && currentChar == 'k' && nextChar == 'k' &&
            (nextChar2 == 'a' || nextChar2 == 'u' || nextChar2 == 'o'))
        {
            _roman[_romanIndex] = 'c';
            _roman[_romanIndex + 1] = 'c';
            return 1;
        }

        //「っく」の柔軟な入力（Windows限定）
        if (_isWindows && inputChar == 'q' && currentChar == 'k' && nextChar == 'k' && nextChar2 == 'u')
        {
            _roman[_romanIndex] = 'q';
            _roman[_romanIndex + 1] = 'q';
            return 1;
        }

        //「っし」「っせ」の柔軟な入力（Windows限定）
        if (_isWindows && inputChar == 'c' && currentChar == 's' && nextChar == 's' &&
            (nextChar2 == 'i' || nextChar2 == 'e'))
        {
            _roman[_romanIndex] = 'c';
            _roman[_romanIndex + 1] = 'c';
            return 1;
        }

        //「っじゃ」「っじゅ」「っじぇ」「っじょ」の柔軟な入力
        if (inputChar == 'z' && currentChar == 'j' && nextChar == 'j' && "aueo".Contains(nextChar2)){
            _roman[_romanIndex] = 'z';
            _roman[_romanIndex + 1] = 'z';
            _roman.Insert(_romanIndex + 2, 'y');
            return 1;
        }

        //「っちゃ」「っちゅ」「っちぇ」「っちょ」の柔軟な入力
        if (inputChar == 'c' && currentChar == 't' && nextChar == 't' && nextChar2 == 'y')
        {
            _roman[_romanIndex] = 'c';
            _roman[_romanIndex + 1] = 'c';
            return 1;
        }

        //「っち」の柔軟な入力
        if (inputChar == 'c' && currentChar == 't' && nextChar == 't' && nextChar2 == 'i')
        {
            _roman[_romanIndex] = 'c';
            _roman[_romanIndex + 1] = 'c';
            _roman.Insert(_romanIndex + 2, 'h');
            return 1;
        }

        //「l」と「x」の完全互換性
        if (inputChar == 'x' && currentChar == 'l')
        {
            _roman[_romanIndex] = 'x';
            return 1;
        }

        if (inputChar == 'l' && currentChar == 'x')
        {
            _roman[_romanIndex] = 'l';
            return 1;
        }

        return 2;
    }

    char GetCharFromKeyCode(KeyCode keyCode)
    {
        switch (keyCode)
        {
            case KeyCode.A:
                return 'a';
            case KeyCode.B:
                return 'b';
            case KeyCode.C:
                return 'c';
            case KeyCode.D:
                return 'd';
            case KeyCode.E:
                return 'e';
            case KeyCode.F:
                return 'f';
            case KeyCode.G:
                return 'g';
            case KeyCode.H:
                return 'h';
            case KeyCode.I:
                return 'i';
            case KeyCode.J:
                return 'j';
            case KeyCode.K:
                return 'k';
            case KeyCode.L:
                return 'l';
            case KeyCode.M:
                return 'm';
            case KeyCode.N:
                return 'n';
            case KeyCode.O:
                return 'o';
            case KeyCode.P:
                return 'p';
            case KeyCode.Q:
                return 'q';
            case KeyCode.R:
                return 'r';
            case KeyCode.S:
                return 's';
            case KeyCode.T:
                return 't';
            case KeyCode.U:
                return 'u';
            case KeyCode.V:
                return 'v';
            case KeyCode.W:
                return 'w';
            case KeyCode.X:
                return 'x';
            case KeyCode.Y:
                return 'y';
            case KeyCode.Z:
                return 'z';
            case KeyCode.Alpha0:
                return '0';
            case KeyCode.Alpha1:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '!';
                else return '1';
            case KeyCode.Alpha2:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '\"';
                else return '2';
            case KeyCode.Alpha3:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '#';
                else return '3';
            case KeyCode.Alpha4:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '$';
                else return '4';
            case KeyCode.Alpha5:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '%';
                else return '5';
            case KeyCode.Alpha6:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '&';
                else return '6';
            case KeyCode.Alpha7:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '\'';
                else return '7';
            case KeyCode.Alpha8:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '(';
                else return '8';
            case KeyCode.Alpha9:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return ')';
                else return '9';
            case KeyCode.Minus:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '=';
                else return '-';
            case KeyCode.Quote: //Caret
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '~';
                else return '^';
            case KeyCode.Backslash:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '|';
                else return '\\';
            case KeyCode.BackQuote: //At
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '`';
                else return '@';
            case KeyCode.LeftBracket:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '{';
                else return '[';
            case KeyCode.Equals: //Semicolon
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '+';
                else return ';';
            case KeyCode.Semicolon: //Colon
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '*';
                else return ':';
            case KeyCode.RightBracket:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '}';
                else return ']';
            case KeyCode.Comma:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '<';
                else return ',';
            case KeyCode.Period:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '>';
                else return '.';
            case KeyCode.Slash:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '?';
                else return '/';
/*          case KeyCode.Underscore:
                if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) return '_';
                else return '_';    */
            case KeyCode.Backspace:
                return '\b';
            case KeyCode.Return: //Enter
                return '\r';
            case KeyCode.Space:
                return ' ';
            default: //上記以外のキーが押された場合は「null文字」を返す。
                return '\0';
        }
    }


    private int typeKanaNum;
    private string typeRoman;
    void TypeLetter(char typeLetter){
        typeRoman += typeLetter.ToString();
        if(halfWidth.Contains(_kana[typeKanaNum - 1]) || fullWidth.Contains(_kana[typeKanaNum - 1])) ConvertToKana(1);
        else if(typeRoman == "a" || typeRoman == "i" || typeRoman == "u" || typeRoman == "e" || typeRoman == "o"
        || typeRoman == "ka" || typeRoman == "ki" || typeRoman == "ku" || typeRoman == "ke" || typeRoman == "ko"
        || typeRoman == "qu"
        || typeRoman == "ga" || typeRoman == "gi" || typeRoman == "gu" || typeRoman == "ge" || typeRoman == "go"
        || typeRoman == "sa" || typeRoman == "si" || typeRoman == "su" || typeRoman == "se" || typeRoman == "so"
        || typeRoman == "ci" || typeRoman == "shi"
        || typeRoman == "za" || typeRoman == "zi" || typeRoman == "zu" || typeRoman == "ze" || typeRoman == "zo"
        || typeRoman == "ji"
        || typeRoman == "ta" || typeRoman == "ti" || typeRoman == "tu" || typeRoman == "te" || typeRoman == "to"
        || typeRoman == "chi"|| typeRoman == "tsu"
        || typeRoman == "da" || typeRoman == "di" || typeRoman == "du" || typeRoman == "de" || typeRoman == "do"
        || typeRoman == "na" || typeRoman == "ni" || typeRoman == "nu" || typeRoman == "ne" || typeRoman == "no"
        || typeRoman == "ha" || typeRoman == "hi" || typeRoman == "hu" || typeRoman == "he" || typeRoman == "ho"
        || typeRoman == "fu"
        || typeRoman == "ba" || typeRoman == "bi" || typeRoman == "bu" || typeRoman == "be" || typeRoman == "bo"
        || typeRoman == "pa" || typeRoman == "pi" || typeRoman == "pu" || typeRoman == "pe" || typeRoman == "po"
        || typeRoman == "ma" || typeRoman == "mi" || typeRoman == "mu" || typeRoman == "me"|| typeRoman == "mo"
        || typeRoman == "ya" || typeRoman == "yu" || typeRoman == "yo"
        || typeRoman == "ra" || typeRoman == "ri" || typeRoman == "ru" || typeRoman == "re" || typeRoman == "ro"
        || typeRoman == "wa" || typeRoman == "wo" || typeRoman == "nn" || typeRoman == "xn"
        || typeRoman == "ltu" || typeRoman == "ltsu" || typeRoman == "xtu" || typeRoman == "xtsu"
        || typeRoman == "la" || typeRoman == "li" || typeRoman == "lu" || typeRoman == "le" || typeRoman == "lo"
        || typeRoman == "xa" || typeRoman == "xi" || typeRoman == "xu" || typeRoman == "xe" || typeRoman == "xo"
        || typeRoman == "lya" || typeRoman == "lyi" || typeRoman == "lyu" || typeRoman == "lye" || typeRoman == "lyo"
        || typeRoman == "xya" || typeRoman == "xyi" || typeRoman == "xyu" || typeRoman == "xye" || typeRoman == "xyo"
        || typeRoman == "lwa" || typeRoman == "lka" || typeRoman == "lke"
        || typeRoman == "xwa" || typeRoman == "xka" || typeRoman == "xke"
        || typeRoman == " "
        ) ConvertToKana(1);
        else if(typeRoman == "kka" || typeRoman == "kki" || typeRoman == "kku" || typeRoman == "kke" || typeRoman == "kko"
        || typeRoman == "cca" || typeRoman == "ccu" || typeRoman == "qqu" || typeRoman == "cco"
        || typeRoman == "gga" || typeRoman == "ggi" || typeRoman == "ggu" || typeRoman == "gge" || typeRoman == "ggo"
        || typeRoman == "ssa" || typeRoman == "ssi" || typeRoman == "ssu" || typeRoman == "sse" || typeRoman == "sso"
        || typeRoman == "cci" || typeRoman == "sshi" || typeRoman == "cce"
        || typeRoman == "zza" || typeRoman == "zzi" || typeRoman == "jji" || typeRoman == "zzu" || typeRoman == "zze" || typeRoman == "zzo"
        || typeRoman == "tta" || typeRoman == "tti" || typeRoman == "tti" || typeRoman == "ttu" || typeRoman == "tte" || typeRoman == "tto"
        || typeRoman == "dda" || typeRoman == "ddi" || typeRoman == "ddu" || typeRoman == "dde" || typeRoman == "ddo"
        || typeRoman == "hha" || typeRoman == "hhi" || typeRoman == "hhu" || typeRoman == "ffu" || typeRoman == "hhe" || typeRoman == "hho"
        || typeRoman == "bba" || typeRoman == "bbi" || typeRoman == "bbu" || typeRoman == "bbe" || typeRoman == "bbo"
        || typeRoman == "ppa" || typeRoman == "ppi" || typeRoman == "ppu" || typeRoman == "ppe" || typeRoman == "ppo"
        || typeRoman == "mma" || typeRoman == "mmi" || typeRoman == "mmu" || typeRoman == "mme" || typeRoman == "mmo"
        || typeRoman == "yya" || typeRoman == "yyu" || typeRoman == "yyo"
        || typeRoman == "rra" || typeRoman == "rri" || typeRoman == "rru" || typeRoman == "rre" || typeRoman == "rro"
        || typeRoman == "wwa" || typeRoman == "wwo"
        || typeRoman == "kya" || typeRoman == "kyi" || typeRoman == "kyu" || typeRoman == "kye" || typeRoman == "kyo"
        || typeRoman == "gya" || typeRoman == "gyi" || typeRoman == "gyu" || typeRoman == "gye" || typeRoman == "gyo"
        || typeRoman == "qa" || typeRoman == "qi" || typeRoman == "qe" || typeRoman == "qo"
        || typeRoman == "kwa" || typeRoman == "kwi" || typeRoman == "kwu" || typeRoman == "kwe" || typeRoman == "kwo"
        || typeRoman == "qwa"
        || typeRoman == "gwa" || typeRoman == "gwi" || typeRoman == "gwi" || typeRoman == "gwe" || typeRoman == "gwo"
        || typeRoman == "sya" || typeRoman == "syu" || typeRoman == "sye" || typeRoman == "syo"
        || typeRoman == "sha" || typeRoman == "shu" || typeRoman == "she" || typeRoman == "sho"
        || typeRoman == "zya" || typeRoman == "zyi" || typeRoman == "zyu" || typeRoman == "zye" || typeRoman == "zyo"
        || typeRoman == "jya" || typeRoman == "jyi" || typeRoman == "jyu" || typeRoman == "jye" || typeRoman == "jyo"
        || typeRoman == "ja" || typeRoman == "ju" || typeRoman == "je" || typeRoman == "jo"
        || typeRoman == "tya" || typeRoman == "tyi" || typeRoman == "tyu" || typeRoman == "tye" || typeRoman == "tyo"
        || typeRoman == "cya" || typeRoman == "cyi" || typeRoman == "cyu" || typeRoman == "cye" || typeRoman == "cyo"
        || typeRoman == "cha" || typeRoman == "chu" || typeRoman == "che" || typeRoman == "cho"
        || typeRoman == "dya" || typeRoman == "dyi" || typeRoman == "dyu" || typeRoman == "dye" || typeRoman == "dyo"
        || typeRoman == "tsa" || typeRoman == "tsi" || typeRoman == "tse" || typeRoman == "tso"
        || typeRoman == "tha" || typeRoman == "thi" || typeRoman == "thu" || typeRoman == "the" || typeRoman == "tho"
        || typeRoman == "dha" || typeRoman == "dhi" || typeRoman == "dhu" || typeRoman == "dhe" || typeRoman == "dho"
        || typeRoman == "twu" || typeRoman == "dwu"
        || typeRoman == "nya" || typeRoman == "nyi" || typeRoman == "nyu" || typeRoman == "nye" || typeRoman == "nyo"
        || typeRoman == "hya" || typeRoman == "hyi" || typeRoman == "hyu" || typeRoman == "hye" || typeRoman == "hyo"
        || typeRoman == "bya" || typeRoman == "byi" || typeRoman == "byu" || typeRoman == "bye" || typeRoman == "byo"
        || typeRoman == "pya" || typeRoman == "pyi" || typeRoman == "pyu" || typeRoman == "pye" || typeRoman == "pyo"
        || typeRoman == "fa" || typeRoman == "fi" || typeRoman == "fe" || typeRoman == "fo"
        || typeRoman == "fya" || typeRoman == "fyi" || typeRoman == "fyu" || typeRoman == "fye" || typeRoman == "fyo"
        || typeRoman == "vya" || typeRoman == "vyi" || typeRoman == "vyu" || typeRoman == "vye" || typeRoman == "vyo"
        || typeRoman == "mya" || typeRoman == "myi" || typeRoman == "myu" || typeRoman == "mye" || typeRoman == "myo"
        || typeRoman == "rya" || typeRoman == "ryi" || typeRoman == "ryu" || typeRoman == "rye" || typeRoman == "ryo"
        || typeRoman == "va" || typeRoman == "vi" || typeRoman == "vu" || typeRoman == "ve" || typeRoman == "vo"
        || typeRoman == "wi" || typeRoman == "we" || typeRoman == "wo"
        || (typeRoman.Length == 3 && typeRoman.StartsWith("n") && !"aiueo".Contains(typeRoman[1]))
        ) ConvertToKana(2);
        else if(typeRoman == "kkya" || typeRoman == "kkyi" || typeRoman == "kkyu" || typeRoman == "kkye" || typeRoman == "kkyo"
        || typeRoman == "ggya" || typeRoman == "ggyi" || typeRoman == "ggyu" || typeRoman == "ggye" || typeRoman == "ggyo"
        || typeRoman == "qqa" || typeRoman == "qqi" || typeRoman == "qqe" || typeRoman == "qqo"
        || typeRoman == "kkwa" || typeRoman == "kkwi" || typeRoman == "kkwu" || typeRoman == "kkwe" || typeRoman == "kkwo"
        || typeRoman == "qqwa"
        || typeRoman == "ggwa" || typeRoman == "ggwi" || typeRoman == "ggwi" || typeRoman == "ggwe" || typeRoman == "ggwo"
        || typeRoman == "ssya" || typeRoman == "ssyu" || typeRoman == "ssye" || typeRoman == "ssyo"
        || typeRoman == "ssha" || typeRoman == "sshu" || typeRoman == "sshe" || typeRoman == "ssho"
        || typeRoman == "zzya" || typeRoman == "zzyi" || typeRoman == "zzyu" || typeRoman == "zzye" || typeRoman == "zzyo"
        || typeRoman == "jjya" || typeRoman == "jjyi" || typeRoman == "jjyu" || typeRoman == "jjye" || typeRoman == "jjyo"
        || typeRoman == "jja" || typeRoman == "jju" || typeRoman == "jje" || typeRoman == "jjo"
        || typeRoman == "ttya" || typeRoman == "ttyi" || typeRoman == "ttyu" || typeRoman == "ttye" || typeRoman == "ttyo"
        || typeRoman == "ccya" || typeRoman == "ccyi" || typeRoman == "ccyu" || typeRoman == "ccye" || typeRoman == "ccyo"
        || typeRoman == "ccha" || typeRoman == "cchu" || typeRoman == "cche" || typeRoman == "ccho"
        || typeRoman == "ddya" || typeRoman == "ddyi" || typeRoman == "ddyu" || typeRoman == "ddye" || typeRoman == "ddyo"
        || typeRoman == "ttsa" || typeRoman == "ttsi" || typeRoman == "ttse" || typeRoman == "ttso"
        || typeRoman == "ttha" || typeRoman == "tthi" || typeRoman == "tthu" || typeRoman == "tthe" || typeRoman == "ttho"
        || typeRoman == "ddha" || typeRoman == "ddhi" || typeRoman == "ddhu" || typeRoman == "ddhe" || typeRoman == "ddho"
        || typeRoman == "ttwu" || typeRoman == "ddwu"
        || typeRoman == "hhya" || typeRoman == "hhyi" || typeRoman == "hhyu" || typeRoman == "hhye" || typeRoman == "hhyo"
        || typeRoman == "bbya" || typeRoman == "bbyi" || typeRoman == "bbyu" || typeRoman == "bbye" || typeRoman == "bbyo"
        || typeRoman == "ppya" || typeRoman == "ppyi" || typeRoman == "ppyu" || typeRoman == "ppye" || typeRoman == "ppyo"
        || typeRoman == "ffa" || typeRoman == "ffi" || typeRoman == "ffe" || typeRoman == "ffo"
        || typeRoman == "ffya" || typeRoman == "ffyi" || typeRoman == "ffyu" || typeRoman == "ffye" || typeRoman == "ffyo"
        || typeRoman == "vvya" || typeRoman == "vvyi" || typeRoman == "vvyu" || typeRoman == "vvye" || typeRoman == "vvyo"
        || typeRoman == "mmya" || typeRoman == "mmyi" || typeRoman == "mmyu" || typeRoman == "mmye" || typeRoman == "mmyo"
        || typeRoman == "rrya" || typeRoman == "rryi" || typeRoman == "rryu" || typeRoman == "rrye" || typeRoman == "rryo"
        || typeRoman == "vva" || typeRoman == "vvi" || typeRoman == "vvu" || typeRoman == "vve" || typeRoman == "vvo"
        || typeRoman == "wwi" || typeRoman == "wwe" || typeRoman == "wwo"
        ) ConvertToKana(3);
    }
    void ConvertToKana(int num){
        typeRoman = "";
        typeKanaNum += num;

        string text = "<color=#" + typedColor + ">";
        for (int i = 0; i < _kana.Count; i++){
            if (_kana[i] == '@'){
                break;
            }

            if (i == typeKanaNum - 1){
                text += "</color><color=#" + typingColor + ">";
            }

            if(i == typeKanaNum){
                text += "</color><color=#" + unTypedColor + ">";
            }

            text += _kana[i];
        }

        text += "</color>";

        textKana.text = text;
    }
}
