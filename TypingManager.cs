using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Jobs;
using TMPro;
using System.Threading;
using UnityEngine.UI;

public class TypingManager : MonoBehaviour
{
    //MorseSystem

    [SerializeField] private AudioSource audioSource;
    private AudioClip clip_dot, clip_dash;
    [SerializeField] private TextMeshProUGUI morseCodeText;
    [SerializeField] private Slider[] settingSlider;
    public float duration; //1マーク及び1スペースの秒数
    public float ratio; //1長音に対しての単音の比率
    public float frequency ;
    private float timer;
    private bool dotTriger;
    void Start(){
        duration = 0.2f;
        ratio = 3.0f;
        frequency = 1000.0f;

        settingSlider[0].value = 0.2f;
        settingSlider[1].value = 3.0f / 5.0f;
        settingSlider[2].value = 1000.0f / 1500.0f;

        morseCodeText.text = "";

        Setting();

        GetCSV();
        CreateWord();
    }

    void Update(){
        if(Input.GetKeyDown(KeyCode.LeftArrow)) dotTriger = true;
        if(timer > 0) timer -= Time.deltaTime;
        else if(Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow)){
            if(Input.GetKey(KeyCode.RightArrow) && !dotTriger){
                SendMorse(1);
                timer = duration * ratio + duration;
            }
            if((Input.GetKey(KeyCode.LeftArrow) &&  !Input.GetKey(KeyCode.RightArrow)) || dotTriger){
                dotTriger = false;
                SendMorse(0);
                timer = duration * 2;
            }
        }
        else {
            dotTriger = false;
        }

        if(Input.GetKeyDown(KeyCode.Space)) SendMorse(2);

        if(Input.GetKeyDown(KeyCode.Z)) morseCodeText.text = "";


        if(morseCodeText.text + "　" == typingMorseCode){
            CreateWord();
            morseCodeText.text = "";
        }

    }

    void SendMorse(int morseCode){
        switch(morseCode){
            case 0:
                audioSource.PlayOneShot(clip_dot);
                morseCodeText.text += '・';
                break;
            case 1:
                audioSource.PlayOneShot(clip_dash);
                morseCodeText.text += 'ー';
                break;
            case 2:
                morseCodeText.text += '　';
                break;
        }
    }


    public void Setting(){
        duration = settingSlider[0].value * 0.3f;
        ratio = settingSlider[1].value * 5.0f;
        frequency = settingSlider[2].value * 1500.0f;

        int sampleRate = 44100;
        int sampleLength_dot = Mathf.CeilToInt(sampleRate * duration);
        int sampleLength_dash = Mathf.CeilToInt(sampleRate * duration * ratio);
        float[] samples_dot = new float[sampleLength_dot];
        float[] samples_dash = new float[sampleLength_dash];

        // 正弦波を生成
        for (int i = 0; i < sampleLength_dot; i++){
            samples_dot[i] = Mathf.Sin(2 * Mathf.PI * frequency * i / sampleRate);
        }
        for (int i = 0; i < sampleLength_dash; i++){
            samples_dash[i] = Mathf.Sin(2 * Mathf.PI * frequency * i / sampleRate);
        }

        // AudioClipを生成して再生
        clip_dot = AudioClip.Create("MorseTone_dot", sampleLength_dot, 1, sampleRate, false);
        clip_dot.SetData(samples_dot, 0);
        clip_dash = AudioClip.Create("MorseTone_dash", sampleLength_dash, 1, sampleRate, false);
        clip_dash.SetData(samples_dash, 0);
    }












    //TypingSystem

    private string typingText, typingKana, typingMorseCode;

    private string[] rows;
    void GetCSV(){ //start時
        //csv取得
        TextAsset csvFile = Resources.Load<TextAsset>("WordList");
        rows = csvFile.text.Split(new char[] { '\n' });
    }

    [SerializeField] private TextMeshProUGUI[] texts;
    private void CreateWord(){
        // ランダムな行を選択
        int randomIndex = UnityEngine.Random.Range(0, rows.Length);
        string[] columns = rows[randomIndex].Split(',');

        typingText = columns[6];
        StringBuilder hiragana = new StringBuilder();
        foreach (char c in columns[7]){
            if (c == 'ー') {
                hiragana.Append('ー');  // 伸ばし棒はそのまま追加
            } else {
                hiragana.Append((char)(c - 0x60));
            }
        }
        typingKana = hiragana.ToString();
        typingMorseCode = CreateMorseCode(columns[7]);


        //テキスト更新
        texts[0].text = typingText;
        texts[1].text = typingKana;
        texts[2].text = typingMorseCode;

    }


    private readonly List<char> _kana = new List<char>();
    string CreateMorseCode(string kana){
        _kana.Clear();

        char[] kanaCharacters = kana.ToCharArray();
        foreach (char character in kanaCharacters){
            _kana.Add(character);
        }
        _kana.Add('@');

        return ConvertToMorseCode();
    }
    string ConvertToMorseCode(){
        string morseCode = "";
        for(int i = 0; i < _kana.Count; i++){
            if(_kana[i] != '@'){
                if(_kana[i] =='イ') morseCode += "・ー";
                else if(_kana[i] =='ロ') morseCode += "・ー・ー";
                else if(_kana[i] =='ハ' || _kana[i] =='バ' || _kana[i] =='パ') morseCode += "ー・・・";
                else if(_kana[i] =='ニ') morseCode += "ー・ー・";
                else if(_kana[i] =='ホ' || _kana[i] =='ボ' || _kana[i] =='ポ') morseCode += "ー・・";
                else if(_kana[i] =='ヘ' || _kana[i] =='ベ' || _kana[i] =='ペ') morseCode += "・";
                else if(_kana[i] =='ト' || _kana[i] =='ド') morseCode += "・・ー・・";
                else if(_kana[i] =='チ' || _kana[i] =='ヂ') morseCode += "・・ー・";
                else if(_kana[i] =='リ') morseCode += "ーー・";
                else if(_kana[i] =='ヌ') morseCode += "・・・・";
                else if(_kana[i] =='ル') morseCode += "ー・ーー・";
                else if(_kana[i] =='ヲ') morseCode += "・ーーー";
                else if(_kana[i] =='ワ') morseCode += "ー・ー";
                else if(_kana[i] =='カ' || _kana[i] =='ガ') morseCode += "・ー・・";
                else if(_kana[i] =='ヨ' || _kana[i] == 'ョ') morseCode += "ーー";
                else if(_kana[i] =='タ' || _kana[i] =='ダ') morseCode += "ー・";
                else if(_kana[i] =='レ') morseCode += "ーーー";
                else if(_kana[i] =='ソ' || _kana[i] =='ゾ') morseCode += "ーーー・";
                else if(_kana[i] =='ツ' || _kana[i] =='ヅ' || _kana[i] == 'ッ') morseCode += "・ーー・";
                else if(_kana[i] =='ネ') morseCode += "ーー・ー";
                else if(_kana[i] =='ナ') morseCode += "・ー・";
                else if(_kana[i] =='ラ') morseCode += "・・・";
                else if(_kana[i] =='ム') morseCode += "ー";
                else if(_kana[i] =='ウ' || _kana[i] =='ヴ') morseCode += "・・ー";
                else if(_kana[i] =='ノ') morseCode += "・・ーー";
                else if(_kana[i] =='オ') morseCode += "・ー・・・";
                else if(_kana[i] =='ク' || _kana[i] =='グ') morseCode += "・・・ー";
                else if(_kana[i] =='ヤ' || _kana[i] == 'ャ') morseCode += "・ーー";
                else if(_kana[i] =='マ') morseCode += "ー・・ー";
                else if(_kana[i] =='ケ' || _kana[i] =='ゲ') morseCode += "ー・ーー";
                else if(_kana[i] =='フ' || _kana[i] =='ブ' || _kana[i] =='プ') morseCode += "ーー・・";
                else if(_kana[i] =='コ' || _kana[i] =='ゴ') morseCode += "ーーーー";
                else if(_kana[i] =='エ') morseCode += "ー・ーーー";
                else if(_kana[i] =='テ' || _kana[i] =='デ') morseCode += "・ー・ーー";
                else if(_kana[i] =='ア') morseCode += "ーー・ーー";
                else if(_kana[i] =='サ' || _kana[i] =='ザ') morseCode += "ー・ー・ー";
                else if(_kana[i] =='キ' || _kana[i] =='ギ') morseCode += "ー・ー・・";
                else if(_kana[i] =='ユ' || _kana[i] == 'ュ') morseCode += "ー・・ーー";
                else if(_kana[i] =='メ') morseCode += "ー・・・ー";
                else if(_kana[i] =='ミ') morseCode += "・・ー・ー";
                else if(_kana[i] =='シ' || _kana[i] =='ジ') morseCode += "ーー・ー・";
                else if(_kana[i] =='ヒ' || _kana[i] =='ビ' || _kana[i] =='ピ') morseCode += "ーー・・ー";
                else if(_kana[i] =='モ') morseCode += "ー・・ー・";
                else if(_kana[i] =='セ' || _kana[i] =='ゼ') morseCode += "・ーーー・";
                else if(_kana[i] =='ス' || _kana[i] =='ズ') morseCode += "ーーー・ー";
                else if(_kana[i] =='ン') morseCode += "・ー・ー・";
                else if(_kana[i] =='゛') morseCode += "・・";
                else if(_kana[i] =='゜') morseCode += "・・ーー・";
                else if(_kana[i] =='ー') morseCode += "・ーー・ー";
                else if(_kana[i] =='」') morseCode += "・ー・ー・・"; //段落(改行？)
                else if(_kana[i] =='（') morseCode += "ー・ーー・ー";
                else if(_kana[i] =='）') morseCode += "・ー・・ー・";

                if("ヴガギグゲゴザジズゼゾダヂヅデドバビブベボ".Contains(_kana[i])) morseCode += "　・・";
                if("パピプペポ".Contains(_kana[i])) morseCode += "　・・ーー・";
                if("ッャュョ".Contains(_kana[i])) morseCode += "　・ー・・ー"; //ヰを小文字用に使う

                morseCode += "　";
            }
        }
        return morseCode;
    }
}
