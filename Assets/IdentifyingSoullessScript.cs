using System;
using System.Collections;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

public class IdentifyingSoullessScript : MonoBehaviour
{
    public KMAudio Audio;
    public KMBombInfo Bomb;
    public KMBombModule Module;

    public KMSelectable[] TypableText;
    public KMSelectable[] ShiftButtons;
    public KMSelectable[] UselessButtons;
    public KMSelectable Backspace;
    public KMSelectable Enter;
    public KMSelectable SpaceBar;
    public KMSelectable Border;

    public SpriteRenderer MainSprite;
    public Sprite GetSmoked;
    public Material[] ImageLighting;

    public MeshRenderer[] LightBulbs;
    public Material[] TheLights;

    public TextMesh[] Text;
    public TextMesh TextBox;
    public GameObject TheBox;

    bool Shifted = false, CapsLocked = false;

    public AudioClip[] NotBuffer;
    public AudioClip[] SoullessSections;
    private AudioClip PlayTheSection;

    private KeyCode[] TypableKeys =
    {
        KeyCode.BackQuote, KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9, KeyCode.Alpha0, KeyCode.Minus, KeyCode.Equals,
        KeyCode.Q, KeyCode.W, KeyCode.E, KeyCode.R, KeyCode.T, KeyCode.Y, KeyCode.U, KeyCode.I, KeyCode.O, KeyCode.P, KeyCode.LeftBracket, KeyCode.RightBracket, KeyCode.Backslash,
        KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.F, KeyCode.G, KeyCode.H, KeyCode.J, KeyCode.K, KeyCode.L, KeyCode.Semicolon, KeyCode.Quote,
        KeyCode.Z, KeyCode.X, KeyCode.C, KeyCode.V, KeyCode.B, KeyCode.N, KeyCode.M, KeyCode.Comma, KeyCode.Period, KeyCode.Slash,
    };

    private KeyCode[] ShiftKeys =
    {
        KeyCode.LeftShift, KeyCode.RightShift,
    };

    private KeyCode[] UselessKeys =
    {
        KeyCode.Tab, KeyCode.CapsLock, KeyCode.LeftControl, KeyCode.LeftWindows,  KeyCode.LeftAlt, KeyCode.RightAlt, KeyCode.RightWindows, KeyCode.Menu, KeyCode.RightControl,
    };

    private KeyCode[] OtherKeys =
    {
        KeyCode.Backspace, KeyCode.Return, KeyCode.Space, KeyCode.CapsLock
    };

    string[][] ChangedText = new string[4][]{
        new string[47] {"`", "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "-", "=", "q", "w", "e", "r", "t", "y", "u", "i", "o", "p", "[", "]", "\\", "a", "s", "d", "f", "g", "h", "j", "k", "l", ";", "'", "z", "x", "c", "v", "b", "n", "m", ",", ".", "/"},
        new string[47] {"~", "!", "@", "#", "$", "%", "^", "&", "*", "(", ")", "_", "+", "Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P", "{", "}", "|", "A", "S", "D", "F", "G", "H", "J", "K", "L", ":", "\"", "Z", "X", "C", "V", "B", "N", "M", "<", ">", "?"},
        new string[47] {"`", "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "-", "=", "Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P", "[", "]", "\\", "A", "S", "D", "F", "G", "H", "J", "K", "L", ";", "'", "Z", "X", "C", "V", "B", "N", "M", ",", ".", "/"},
        new string[47] {"~", "!", "@", "#", "$", "%", "^", "&", "*", "(", ")", "_", "+", "q", "w", "e", "r", "t", "y", "u", "i", "o", "p", "{", "}", "|", "a", "s", "d", "f", "g", "h", "j", "k", "l", ":", "\"", "z", "x", "c", "v", "b", "n", "m", "<", ">", "?"}
    };

    bool focused;
    bool Playable = false;
    bool Enterable = false;
    bool Toggleable = true;
    int Stages = 0;
    int SolveSound = 0;
    int StoredSection = 0;
    int StrikeCount = 0;

    KMAudio.KMAudioRef StrikeAudoReference;

    //Logging
    static int moduleIdCounter = 1;
    int moduleId;

    void Awake()
    {
        Debug.Log(1);
        moduleId = moduleIdCounter++;
        Debug.Log(2);
        SolveSound = UnityEngine.Random.Range(0, 50);
        Debug.Log(3);
        for (int b = 0; b < TypableText.Count(); b++)
        {
            Debug.Log(4);
            int KeyPress = b;
            TypableText[KeyPress].OnInteract += delegate
            {
                Debug.Log(5);
                TypableKey(KeyPress);
                Debug.Log(6);
                return false;
            };
        }

        Debug.Log(7);
        for (int a = 0; a < ShiftButtons.Count(); a++)
        {
            Debug.Log(8);
            int Shifting = a;
            ShiftButtons[Shifting].OnInteract += delegate
            {
                Debug.Log(9);
                PressShift(Shifting);
                Debug.Log(10);
                return false;
            };
        }

        Debug.Log(11);
        for (int c = 0; c < UselessButtons.Count(); c++)
        {
            Debug.Log(12);
            int Useless = c;
            Debug.Log(13);
            if (Useless != 1)
            {
                UselessButtons[Useless].OnInteract += delegate
                {
                    Debug.Log(14);
                    UselessButtons[Useless].AddInteractionPunch(.2f);
                    Debug.Log(15);
                    Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
                    Debug.Log(16);
                    return false;
                };
            }
        }

        Debug.Log(17);
        Backspace.OnInteract += delegate () { PressBackspace(); return false; };
        Debug.Log(18);
        Enter.OnInteract += delegate () { PressEnter(); return false; };
        Debug.Log(19);
        SpaceBar.OnInteract += delegate () { PressSpaceBar(); return false; };
        Debug.Log(20);
        Border.OnInteract += delegate () { PressBorder(); return false; };
        Debug.Log(21);
        UselessButtons[1].OnInteract += delegate () { PressCapsLock(); return false; };
        Debug.Log(22);
        GetComponent<KMSelectable>().OnFocus += delegate () { focused = true; };
        Debug.Log(23);
        GetComponent<KMSelectable>().OnDefocus += delegate () { focused = false; };
        Debug.Log(24);
        if (Application.isEditor)
        { 
            Debug.Log(25);
            focused = true;
        }
    }


    void Start()
    {
        Debug.Log(26);
        this.GetComponent<KMSelectable>().UpdateChildren();
        Debug.Log(27);
        Module.OnActivate += Introduction;
    }

    void Update()
    {
        Debug.Log(28);
        if (focused)
        {
            Debug.Log(29);
            for (int i = 0; i < TypableKeys.Count(); i++)
            {
                Debug.Log(30);
                if (Input.GetKeyDown(TypableKeys[i]))
                {
                    Debug.Log(31);
                    TypableText[i].OnInteract();
                }
            }
            Debug.Log(32);
            for (int j = 0; j < ShiftKeys.Count(); j++)
            {
                Debug.Log(33);
                if ((Input.GetKeyDown(ShiftKeys[j]) && !Shifted) || Input.GetKeyUp(ShiftKeys[j]))
                {
                    Debug.Log(34);
                    ShiftButtons[j].OnInteract();
                }
            }
            Debug.Log(35);
            for (int l = 0; l < OtherKeys.Count(); l++)
            {
                Debug.Log(36);
                if (Input.GetKeyDown(OtherKeys[l]))
                {
                    Debug.Log(37);
                    switch (l)
                    {
                        case 0:
                            Debug.Log(38);
                            Backspace.OnInteract(); break;
                        case 1:
                            Debug.Log(39);
                            Enter.OnInteract(); break;
                        case 2:
                            Debug.Log(40);
                            SpaceBar.OnInteract(); break;
                        case 3:
                            Debug.Log(41);
                            UselessButtons[1].OnInteract(); break;
                        default:
                            Debug.Log(42);
                            break;
                    }
                }
            }
        }
    }

    void Introduction()
    {
        Debug.Log(43);
        StartCoroutine(Reintroduction());
    }

    IEnumerator Reintroduction()
    {
        Debug.Log(44);
        Startup = true;
        Debug.Log(45);
        Debug.LogFormat("[Identifying Soulless #{0}] Unless you are using this log to report a bug or to check after you defused/exploded, you must now FC Soulless 4.", moduleId);
        Debug.Log(46);
        AudioClip intro = NotBuffer[0];
        Debug.Log(47);
        Audio.PlaySoundAtTransform(intro.name, transform);
        Debug.Log(48);
        yield return new WaitForSecondsRealtime(intro.length);
        Debug.Log(49);
        Playable = true;
        Debug.Log(50);
        Startup = false;
    }

    void TypableKey(int KeyPress)
    {
        Debug.Log(51);
        TypableText[KeyPress].AddInteractionPunch(.2f);
        Debug.Log(52);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
        Debug.Log(53);
        if (Playable && Enterable)
        {
            Debug.Log(54);
            float width = 0;
            Debug.Log(55);
            foreach (char symbol in TextBox.text)
            {
                Debug.Log(56);
                CharacterInfo info;
                Debug.Log(57);
                if (TextBox.font.GetCharacterInfo(symbol, out info, TextBox.fontSize, TextBox.fontStyle))
                {
                    Debug.Log(58);
                    width += info.advance;
                }
            }
            Debug.Log(59);
            width = width * TextBox.characterSize * 0.1f;

            Debug.Log(60);
            if (width < 0.28f)
            {
                Debug.Log(61);
                TextBox.text += Text[KeyPress].text;
                Debug.Log(62);
                if (width > 0.28)
                {
                    Debug.Log(63);
                    string Copper = TextBox.text;
                    Debug.Log(64);
                    TextBox.text = Copper.Remove(Copper.Length - 1);
                }
            }
        }
    }

    void PressBackspace()
    {
        Debug.Log(65);
        Backspace.AddInteractionPunch(.2f);
        Debug.Log(66);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
        Debug.Log(67);
        if (Playable)
        {
            Debug.Log(68);
            if (TextBox.text.Length != 0)
            {
                Debug.Log(69);
                string Copper = TextBox.text;
                Debug.Log(70);
                Copper = Copper.Remove(Copper.Length - 1);
                Debug.Log(71);
                TextBox.text = Copper;
            }
        }
    }

    void PressSpaceBar()
    {
        Debug.Log(72);
        SpaceBar.AddInteractionPunch(.2f);
        Debug.Log(73);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
        Debug.Log(74);
        if (Playable && Enterable)
        {
            Debug.Log(75);
            float width = 0;
            Debug.Log(76);
            foreach (char symbol in TextBox.text)
            {
                Debug.Log(77);
                CharacterInfo info;
                Debug.Log(78);
                if (TextBox.font.GetCharacterInfo(symbol, out info, TextBox.fontSize, TextBox.fontStyle))
                {
                    Debug.Log(79);
                    width += info.advance;
                }
            }
            Debug.Log(80);
            width = width * TextBox.characterSize * 0.1f;

            Debug.Log(81);
            if (width < 0.28f)
            {
                Debug.Log(82);
                TextBox.text += " ";
                Debug.Log(83);
                if (width > 0.28)
                {
                    Debug.Log(84);
                    string Copper = TextBox.text;
                    Debug.Log(85);
                    Copper = Copper.Remove(Copper.Length - 1);
                    Debug.Log(86);
                    TextBox.text = Copper;
                }
            }
        }
    }

    void PressBorder()
    {
        Debug.Log(87);
        Border.AddInteractionPunch(.2f);
        Debug.Log(88);
        if (Playable && Toggleable)
        {
            Debug.Log(89);
            StartCoroutine(PlayTheQueue());
        }
    }

    void PressEnter()
    {
        Debug.Log(90);
        Enter.AddInteractionPunch(.2f);
        Debug.Log(91);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
        Debug.Log(92);
        if (TextBox.text == "" && Enterable)
        {
            Debug.Log(93);
            StartCoroutine(PlayTheQueue());
        }
        Debug.Log(94);
        if (Playable && Enterable)
        {
            Debug.Log(95);
            StartCoroutine(TheCorrect());
        }
    }
    void PressCapsLock()
    {
        Debug.Log(96);
        UselessButtons[1].AddInteractionPunch(.2f);
        Debug.Log(97);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
        Debug.Log(98);
        CapsLocked = !CapsLocked;
        Debug.Log(99);
        for (int b = 0; b < Text.Length; b++)
        {
            Debug.Log(100);
            Text[b].text = Shifted ? CapsLocked ? ChangedText[3][b] : ChangedText[1][b] : CapsLocked ? ChangedText[2][b] : ChangedText[0][b];
        }
    }

    void PressShift(int Shifting)
    {
        Debug.Log(101);
        ShiftButtons[Shifting].AddInteractionPunch(.2f);
        Debug.Log(102);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
        Debug.Log(103);
        StartingNumber = Shifted ? 0 : 1;
        Debug.Log(104);
        Shifted = !Shifted;
        Debug.Log(105);
        for (int b = 0; b < Text.Length; b++)
        {
            Debug.Log(106);
            Text[b].text = Shifted ? CapsLocked ? ChangedText[3][b] : ChangedText[1][b] : CapsLocked ? ChangedText[2][b] : ChangedText[0][b];
        }
    }

    IEnumerator StopStrikeAudio()
    {
        Debug.Log(107);
        yield return new WaitForSecondsRealtime(NotBuffer[4].length);
        Debug.Log(108);
        StrikeAudoReference.StopSound();
        Debug.Log(109);
        StrikeAudoReference = null;
    }

    IEnumerator PlayTheQueue()
    {
        Debug.Log(110);
        ActiveBorder = true;
        Debug.Log(111);
        Playable = false;
        Debug.Log(112);
        if (Toggleable == false)
        {
            Debug.Log(113);
            PlayTheSection = SoullessSections[StoredSection];
            Debug.Log(114);
            Debug.LogFormat("[Identifying Soulless #{0}] Replaying section...", moduleId);
        }
        else
        {
            Debug.Log(115);
            Toggleable = false;
            Debug.Log(116);
            int index = UnityEngine.Random.Range(0, SoullessSections.Length);
            Debug.Log(117);
            PlayTheSection = SoullessSections[index];
            Debug.Log(118);
            StoredSection = index;
            Debug.Log(119);
            Debug.LogFormat("[Identifying Soulless #{0}] The section played: {1}", moduleId, PlayTheSection.name);
        }
        Debug.Log(120);
        Audio.PlaySoundAtTransform(PlayTheSection.name, transform);
        Debug.Log(121);
        yield return new WaitForSecondsRealtime(PlayTheSection.length);
        Debug.Log(122);
        Playable = true;
        Debug.Log(123);
        ActiveBorder = false;
        Debug.Log(124);
        Enterable = true;
    }

    IEnumerator TheCorrect()
    {
        Debug.Log(125);
        string Analysis = TextBox.text;
        Debug.Log(126);
        TextBox.text = "";
        Debug.Log(127);
        if (Analysis == PlayTheSection.name)
        {
            Debug.Log(128);
            Stages++;
            Debug.Log(129);
            Playable = false;
            Debug.Log(130);
            Enterable = false;
            Debug.Log(131);
            if (Stages == 3)
            {
                Debug.Log(132);
                Animating1 = true;
                Debug.Log(133);
                Debug.LogFormat("[Identifying Soulless #{0}] You submitted {1}, and successfully identified three sections in a row.", moduleId, Analysis);
                Debug.Log(134);
                if (Bomb.GetTime() < 60)
                {
                    Debug.Log(135);
                    Audio.PlaySoundAtTransform(NotBuffer[10].name, transform);
                    Debug.Log(136);
                    LightBulbs[2].material = TheLights[1];
                }
                else if (SolveSound == 0)
                {
                    Debug.Log(137);
                    Audio.PlaySoundAtTransform(NotBuffer[5].name, transform);
                    Debug.Log(138);
                    yield return new WaitForSecondsRealtime(0.05f);
                    Debug.Log(139);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(140);
                    yield return new WaitForSecondsRealtime(1.05f);
                    Debug.Log(141);
                    LightBulbs[0].material = TheLights[0];
                    Debug.Log(142);
                    yield return new WaitForSecondsRealtime(0.525f);
                    Debug.Log(143);
                    LightBulbs[2].material = TheLights[0];
                    Debug.Log(144);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(145);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(146);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(147);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(148);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(149);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(150);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(151);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(152);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(153);
                    LightBulbs[2].material = TheLights[0];
                    Debug.Log(154);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(155);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(156);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(157);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(158);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(159);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(160);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(161);
                    yield return new WaitForSecondsRealtime(0.27125f);
                    Debug.Log(162);
                    LightBulbs[0].material = TheLights[0];
                    Debug.Log(163);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(164);
                    yield return new WaitForSecondsRealtime(1.525f);
                    Debug.Log(165);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(166);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(167);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(168);
                    yield return new WaitForSecondsRealtime(1.05f);
                    Debug.Log(169);
                    LightBulbs[0].material = TheLights[0];
                    Debug.Log(170);
                    yield return new WaitForSecondsRealtime(0.525f);
                    Debug.Log(171);
                    LightBulbs[2].material = TheLights[0];
                    Debug.Log(172);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(173);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(174);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(175);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(176);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(177);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(178);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(179);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(180);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(181);
                    LightBulbs[2].material = TheLights[0];
                    Debug.Log(182);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(183);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(184);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(185);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(186);
                    yield return new WaitForSecondsRealtime(0.063125f);
                    Debug.Log(187);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(188);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(189);
                    yield return new WaitForSecondsRealtime(0.27125f);
                    Debug.Log(190);
                    LightBulbs[0].material = TheLights[0];
                    Debug.Log(191);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(192);
                    yield return new WaitForSecondsRealtime(0.435f);
                    Debug.Log(193);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(194);
                    yield return new WaitForSecondsRealtime(0.025f);
                    Debug.Log(195);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(196);
                    yield return new WaitForSecondsRealtime(0.025f);
                    Debug.Log(197);
                    LightBulbs[2].material = TheLights[1];
                }
                else
                {
                    Debug.Log(198);
                    Audio.PlaySoundAtTransform(NotBuffer[3].name, transform);
                    Debug.Log(199);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(200);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(201);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(202);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(203);
                    LightBulbs[0].material = TheLights[0];
                    Debug.Log(204);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(205);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(206);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(207);
                    yield return new WaitForSecondsRealtime(0.432f);
                    Debug.Log(208);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(209);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(210);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(211);
                    yield return new WaitForSecondsRealtime(0.432f);
                    Debug.Log(212);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(213);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(214);
                    LightBulbs[2].material = TheLights[0];
                    Debug.Log(215);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(216);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(217);
                    LightBulbs[0].material = TheLights[0];
                    Debug.Log(218);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(219);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(220);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(221);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(222);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(223);
                    LightBulbs[0].material = TheLights[0];
                    Debug.Log(224);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(225);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(226);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(227);
                    yield return new WaitForSecondsRealtime(0.432f);
                    Debug.Log(228);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(229);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(230);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(231);
                    yield return new WaitForSecondsRealtime(0.432f);
                    Debug.Log(232);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(233);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(234);
                    LightBulbs[2].material = TheLights[0];
                    Debug.Log(235);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(236);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(237);
                    LightBulbs[0].material = TheLights[0];
                    Debug.Log(238);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(239);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(240);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(241);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(242);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(243);
                    LightBulbs[0].material = TheLights[0];
                    Debug.Log(244);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(245);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(246);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(247);
                    yield return new WaitForSecondsRealtime(0.432f);
                    Debug.Log(248);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(249);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(250);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(251);
                    yield return new WaitForSecondsRealtime(0.432f);
                    Debug.Log(252);
                    LightBulbs[0].material = TheLights[0];
                    Debug.Log(253);
                    LightBulbs[2].material = TheLights[0];
                    Debug.Log(254);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(255);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(256);
                    LightBulbs[1].material = TheLights[0];
                    Debug.Log(257);
                    LightBulbs[2].material = TheLights[1];
                    Debug.Log(258);
                    yield return new WaitForSecondsRealtime(0.216f);
                    Debug.Log(259);
                    LightBulbs[0].material = TheLights[1];
                    Debug.Log(260);
                    LightBulbs[1].material = TheLights[1];
                    Debug.Log(261);
                    LightBulbs[2].material = TheLights[1];
                }
                Debug.Log(262);
                Debug.LogFormat("[Identifying Soulless #{0}] The module has been solved. Great job.", moduleId);
                Debug.Log(263);
                Module.HandlePass();
                Debug.Log(264);
                Animating1 = false;
            }

            else
            {
                Debug.Log(265);
                Debug.LogFormat("[Identifying Soulless #{0}] You submitted {1}. That matches what was played. Stage passed.", moduleId, Analysis);
                Debug.Log(266);
                Animating1 = true;
                Debug.Log(267);
                if (Analysis == "Message To Blue")
                {
                    Debug.Log(268);
                    Audio.PlaySoundAtTransform(NotBuffer[9].name, transform);
                    Debug.Log(269);
                    LightBulbs[Stages - 1].material = TheLights[1];
                    Debug.Log(270);
                    TextBox.text = "Message To Blue:";
                    Debug.Log(271);
                    yield return new WaitForSecondsRealtime(0.27f);
                    Debug.Log(272);
                    TextBox.text += " H";
                    Debug.Log(273);
                    yield return new WaitForSecondsRealtime(0.27f);
                    Debug.Log(274);
                    TextBox.text += "I";
                    Debug.Log(275);
                    yield return new WaitForSecondsRealtime(0.27f);
                    Debug.Log(276);
                    TextBox.text += "T";
                    Debug.Log(277);
                    yield return new WaitForSecondsRealtime(0.54f);
                    Debug.Log(278);
                    TextBox.text += " M";
                    Debug.Log(279);
                    yield return new WaitForSecondsRealtime(0.27f);
                    Debug.Log(280);
                    TextBox.text += "O";
                    Debug.Log(281);
                    yield return new WaitForSecondsRealtime(0.27f);
                    Debug.Log(282);
                    TextBox.text += "A";
                    Debug.Log(283);
                    yield return new WaitForSecondsRealtime(0.27f);
                    Debug.Log(284);
                    TextBox.text += "R";
                    Debug.Log(285);
                    yield return new WaitForSecondsRealtime(0.54f);
                    Debug.Log(286);
                    TextBox.text += " N";
                    Debug.Log(287);
                    yield return new WaitForSecondsRealtime(0.27f);
                    Debug.Log(288);
                    TextBox.text += "O";
                    Debug.Log(289);
                    yield return new WaitForSecondsRealtime(0.27f);
                    Debug.Log(290);
                    TextBox.text += "T";
                    Debug.Log(291);
                    yield return new WaitForSecondsRealtime(0.27f);
                    Debug.Log(292);
                    TextBox.text += "E";
                    Debug.Log(293);
                    yield return new WaitForSecondsRealtime(0.27f);
                    Debug.Log(294);
                    TextBox.text += "S";
                    Debug.Log(295);
                    yield return new WaitForSecondsRealtime(0.35f);
                    Debug.Log(296);
                    TextBox.text += "!";
                    Debug.Log(297);
                    yield return new WaitForSecondsRealtime(1.55f);
                    Debug.Log(298);
                    TextBox.text = "";
                }
                else if (Analysis == "Break These Chains")
                {
                    Debug.Log(299);
                    Audio.PlaySoundAtTransform(NotBuffer[11].name, transform);
                    Debug.Log(300);
                    LightBulbs[Stages - 1].material = TheLights[1];
                    Debug.Log(301);
                    TextBox.text = "Break these chains";
                    Debug.Log(302);
                    yield return new WaitForSeconds(1.125f);
                    Debug.Log(303);
                    TextBox.text = "that take your freedom";
                    Debug.Log(304);
                    yield return new WaitForSeconds(1.875f);
                    Debug.Log(305);
                    TextBox.text = "Liberation";
                    Debug.Log(306);
                    yield return new WaitForSeconds(1.5f);
                    Debug.Log(307);
                    TextBox.text += " from your nation";
                    Debug.Log(308);
                    yield return new WaitForSeconds(1.5f);
                    Debug.Log(309);
                    TextBox.text = "Break these chains";
                    Debug.Log(310);
                    yield return new WaitForSeconds(1.125f);
                    Debug.Log(311);
                    TextBox.text = "and fly to heaven";
                    Debug.Log(312);
                    yield return new WaitForSeconds(1.875f);
                    Debug.Log(313);
                    TextBox.text = "Liberation";
                    Debug.Log(314);
                    yield return new WaitForSeconds(1.5f);
                    Debug.Log(315);
                    TextBox.text += " from your nation";
                    Debug.Log(316);
                    yield return new WaitForSeconds(1.5f);
                    Debug.Log(317);
                    TextBox.text = "";
                }
                else
                {
                    Debug.Log(318);
                    AudioClip clip;
                    Debug.Log(319);
                    if (PlayTheSection.name == "Machinations")
                    {
                        Debug.Log(320);
                        clip = NotBuffer[6];
                    }
                    else if (PlayTheSection.name == "Caged")
                    {
                        Debug.Log(321);
                        clip = NotBuffer[7];
                    }
                    else if (PlayTheSection.name == "Outro")
                    {
                        Debug.Log(322);
                        clip = NotBuffer[8];
                    }
                    else
                    { 
                        Debug.Log(323);
                        clip = NotBuffer[2];
                    }
                    Debug.Log(324);
                    Audio.PlaySoundAtTransform(clip.name, transform);
                    Debug.Log(325);
                    float time = 0f;
                    Debug.Log(326);
                    while (time < clip.length)
                    {
                        Debug.Log(327);
                        LightBulbs[Stages - 1].material = TheLights[1];
                        Debug.Log(328);
                        yield return new WaitForSecondsRealtime(0.075f);
                        Debug.Log(329);
                        LightBulbs[Stages - 1].material = TheLights[0];
                        Debug.Log(330);
                        yield return new WaitForSecondsRealtime(0.075f);
                        Debug.Log(331);
                        time += Time.deltaTime + (0.075f * 2);
                    }
                    Debug.Log(332);
                    LightBulbs[Stages - 1].material = TheLights[1];
                }
                Debug.Log(333);
                Playable = true;
                Debug.Log(334);
                Toggleable = true;
                Debug.Log(335);
                Animating1 = false;
            }
        }

        else
        {
            Debug.Log(336);
            Debug.LogFormat("[Identifying Soulless #{0}] You submitted {1}. That's sad.", moduleId, Analysis);
            Debug.Log(337);
            StrikeIncoming = true;
            Debug.Log(338);
            Animating1 = true;

            Debug.Log(339);
            StrikeAudoReference = Audio.PlaySoundAtTransformWithRef(NotBuffer[4].name, transform);
            Debug.Log(340);
            StartCoroutine(StopStrikeAudio());
            Debug.Log(341);
            Enterable = false;

            Debug.Log(342);
            LightBulbs[0].material = TheLights[2];
            Debug.Log(343);
            LightBulbs[1].material = TheLights[0];
            Debug.Log(344);
            yield return new WaitForSecondsRealtime(0.4f);
            Debug.Log(345);
            LightBulbs[1].material = TheLights[2];
            Debug.Log(346);
            yield return new WaitForSecondsRealtime(0.4f);
            Debug.Log(347);
            LightBulbs[2].material = TheLights[2];
            Debug.Log(348);
            yield return new WaitForSecondsRealtime(1.0f);
            Debug.Log(349);
            LightBulbs[0].material = TheLights[0];
            Debug.Log(350);
            yield return new WaitForSecondsRealtime(0.25f);
            Debug.Log(351);
            LightBulbs[1].material = TheLights[0];
            Debug.Log(352);
            yield return new WaitForSecondsRealtime(0.25f);
            Debug.Log(353);
            LightBulbs[2].material = TheLights[0];
            Debug.Log(354);
            yield return new WaitForSecondsRealtime(0.8f);
            Debug.Log(355);
            LightBulbs[0].material = TheLights[2];
            Debug.Log(356);
            LightBulbs[1].material = TheLights[2];
            Debug.Log(357);
            LightBulbs[2].material = TheLights[2];
            Debug.Log(358);
            yield return new WaitForSecondsRealtime(0.3f);
            Debug.Log(359);
            LightBulbs[0].material = TheLights[0];
            Debug.Log(360);
            LightBulbs[1].material = TheLights[0];
            Debug.Log(361);
            LightBulbs[2].material = TheLights[0];
            Debug.Log(362);
            yield return new WaitForSecondsRealtime(0.3f);
            Debug.Log(363);
            LightBulbs[0].material = TheLights[2];
            Debug.Log(364);
            LightBulbs[1].material = TheLights[2];
            Debug.Log(365);
            LightBulbs[2].material = TheLights[2];
            Debug.Log(366);
            yield return new WaitForSecondsRealtime(0.3f);
            Debug.Log(367);
            LightBulbs[0].material = TheLights[0];
            Debug.Log(368);
            LightBulbs[1].material = TheLights[0];
            Debug.Log(369);
            LightBulbs[2].material = TheLights[0];
            Debug.Log(370);
            yield return new WaitForSecondsRealtime(0.3f);
            Debug.Log(371);
            LightBulbs[0].material = TheLights[2];
            Debug.Log(372);
            LightBulbs[1].material = TheLights[2];
            Debug.Log(373);
            LightBulbs[2].material = TheLights[2];
            Debug.Log(374);
            yield return new WaitForSecondsRealtime(0.3f);
            Debug.Log(375);
            Debug.LogFormat("[Identifying Soulless #{0}] You did not imagine the nerves. I have given you a strike for your failure.", moduleId);
            Debug.Log(376);
            yield return new WaitForSecondsRealtime(1f);
            Debug.Log(377);
            LightBulbs[0].material = TheLights[0];
            Debug.Log(378);
            LightBulbs[1].material = TheLights[0];
            Debug.Log(379);
            LightBulbs[2].material = TheLights[0];
            Debug.Log(380);
            StrikeCount++;
            Debug.Log(381);
            if (StrikeCount % 2 == 0 && Stages < 2)
            {
                Debug.Log(382);
                Stages++;
                Debug.Log(383);
                if (StrikeCount == 2)
                {
                    Debug.Log(384);
                    Debug.LogFormat("[Identifying Soulless #{0}] Seems you might need some help. Stage skipped.", moduleId);
                }
                else if (StrikeCount == 4)
                { 
                    Debug.Log(385);
                    Debug.LogFormat("[Identifying Soulless #{0}] Further help required. Stage 2 skipped as well.", moduleId);
                }
            }
            Debug.Log(386);
            if (Stages > 0)
            { 
            
                Debug.Log(387);
                LightBulbs[0].material = TheLights[1];
            }
            Debug.Log(388);
            if (Stages > 1)
            { 
                Debug.Log(389);
                LightBulbs[1].material = TheLights[1];
            }
            Debug.Log(390);
            Playable = true;
            Debug.Log(391);
            Toggleable = true;
            Debug.Log(392);
            Animating1 = false;
            Debug.Log(393);
            Module.HandleStrike();
            Debug.Log(394);
            StrikeIncoming = false;
        }
    }

#pragma warning disable 414
    private readonly string TwitchHelpMessage = @"To start the section, use !{0} play | To type in the text box, use !{0} type <text> | To submit, use !{0} submit | To clear the text, use !{0} [clear/fastclear] | Skip animations with !{0} skip (Strike animations cannot be skipped)";
#pragma warning restore 414

    int StartingNumber = 0;
    bool Startup = false;
    bool ActiveBorder = false;
    bool Animating1 = false;
    string Current = "";

    bool StrikeIncoming = false;

    IEnumerator ProcessTwitchCommand(string command)
    {
        Debug.Log(395);
        string[] parameters = command.Split(' ');
        Debug.Log(396);
        if (Regex.IsMatch(parameters[0], @"^\s*type\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            Debug.Log(397);
            yield return null;

            Debug.Log(398);
            if (Startup == true)
            {
                Debug.Log(399);
                yield return "sendtochaterror The introduction music is still playing. Command was ignored";
                Debug.Log(400);
                yield break;
            }

            Debug.Log(401);
            if (ActiveBorder == true)
            {
                Debug.Log(402);
                yield return "sendtochaterror The module is still playing the section. Command was ignored";
                Debug.Log(403);
                yield break;
            }

            Debug.Log(404);
            if (Animating1 == true)
            {
                Debug.Log(405);
                yield return "sendtochaterror The module is performing an animation. Command was ignored";
                Debug.Log(406);
                yield break;
            }

            Debug.Log(407);
            if (Enterable == false)
            {
                Debug.Log(408);
                yield return "sendtochaterror The keys are not yet pressable. Command was ignored";
                Debug.Log(409);
                yield break;
            }

            Debug.Log(410);
            for (int x = 0; x < parameters.Length - 1; x++)
            {
                Debug.Log(411);
                foreach (char c in parameters[x + 1])
                {
                    Debug.Log(412);
                    if (!c.ToString().EqualsAny(ChangedText[0]) && !c.ToString().EqualsAny(ChangedText[1]))
                    {
                        Debug.Log(413);
                        yield return "sendtochaterror The command being submitted contains a character that is not + typable in the given keyboard";
                        Debug.Log(414);
                        yield break;
                    }
                }
            }

            Debug.Log(415);
            if (CapsLocked)
            {
                Debug.Log(416);
                UselessButtons[1].OnInteract();
                Debug.Log(417);
                yield return new WaitForSeconds(0.01f);
            }

            Debug.Log(418);
            for (int y = 0; y < parameters.Length - 1; y++)
            {
                Debug.Log(419);
                yield return "trycancel The command to type the text given was halted due to a cancel request";
                Debug.Log(420);
                foreach (char c in parameters[y + 1])
                {
                    Debug.Log(421);
                    yield return "trycancel The command to type the text given was halted due to a cancel request";
                    Debug.Log(422);
                    Current = TextBox.text;
                    Debug.Log(423);
                    if (!c.ToString().EqualsAny(ChangedText[StartingNumber]))
                    {
                        Debug.Log(424);
                        ShiftButtons[0].OnInteract();
                        Debug.Log(425);
                        yield return new WaitForSecondsRealtime(0.05f);
                    }

                    Debug.Log(426);
                    for (int z = 0; z < ChangedText[StartingNumber].Count(); z++)
                    {
                        Debug.Log(427);
                        if (c.ToString() == ChangedText[StartingNumber][z])
                        {
                            Debug.Log(428);
                            TypableText[z].OnInteract();
                            Debug.Log(429);
                            yield return new WaitForSecondsRealtime(0.05f);
                            Debug.Log(430);
                            break;
                        }
                    }

                    Debug.Log(431);
                    if (Current == TextBox.text)
                    {
                        Debug.Log(432);
                        yield return "sendtochaterror The command was stopped due to the text box not able to recieve more characters";
                        Debug.Log(433);
                        yield break;
                    }
                }

                Debug.Log(434);
                if (y != parameters.Length - 2)
                {
                    Debug.Log(435);
                    SpaceBar.OnInteract();
                    Debug.Log(436);
                    yield return new WaitForSecondsRealtime(0.05f);
                }

                Debug.Log(437);
                if (Current == TextBox.text)
                {
                    Debug.Log(438);
                    yield return "sendtochaterror The command was stopped due to the text box not able to recieve more characters";
                    Debug.Log(439);
                    yield break;
                }
            }
        }

        else if (Regex.IsMatch(command, @"^\s*clear\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            Debug.Log(440);
            yield return null;

            Debug.Log(441);
            if (Startup == true)
            {
                Debug.Log(442);
                yield return "sendtochaterror The introduction music is still playing. Command was ignored";
                Debug.Log(443);
                yield break;
            }

            Debug.Log(444);
            if (ActiveBorder == true)
            {
                Debug.Log(445);
                yield return "sendtochaterror The module is still playing the section. Command was ignored";
                Debug.Log(446);
                yield break;
            }

            Debug.Log(447);
            if (Animating1 == true)
            {
                Debug.Log(448);
                yield return "sendtochaterror The module is performing an animation. Command was ignored";
                Debug.Log(449);
                yield break;
            }

            Debug.Log(450);
            if (Enterable == false)
            {
                Debug.Log(451);
                yield return "sendtochaterror The key is not yet pressable. Command was ignored";
                Debug.Log(452);
                yield break;
            }

            Debug.Log(453);
            while (TextBox.text.Length != 0)
            {
                Debug.Log(454);
                yield return "trycancel The command to clear text in the text box was halted due to a cancel request";
                Debug.Log(455);
                Backspace.OnInteract();
                Debug.Log(456);
                yield return new WaitForSecondsRealtime(0.05f);
            }
        }

        else if (Regex.IsMatch(command, @"^\s*submit\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            Debug.Log(457);
            yield return null;

            Debug.Log(458);
            if (Startup == true)
            {
                Debug.Log(459);
                yield return "sendtochaterror The introduction music is still playing. Command was ignored";
                Debug.Log(460);
                yield break;
            }

            Debug.Log(461);
            if (ActiveBorder == true)
            {
                Debug.Log(462);
                yield return "sendtochaterror The module is still playing the section. Command was ignored";
                Debug.Log(463);
                yield break;
            }

            Debug.Log(464);
            if (Animating1 == true)
            {
                Debug.Log(465);
                yield return "sendtochaterror The module is performing an animation. Command was ignored";
                Debug.Log(466);
                yield break;
            }

            Debug.Log(467);
            if (Enterable == false)
            {
                Debug.Log(468);
                yield return "sendtochaterror The key is not yet pressable. Command was ignored";
                Debug.Log(469);
                yield break;
            }
            Debug.Log(470);
            yield return "solve";
            Debug.Log(471);
            yield return "strike";
            Debug.Log(472);
            Enter.OnInteract();
        }

        else if (Regex.IsMatch(command, @"^\s*play\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            Debug.Log(473);
            yield return null;

            Debug.Log(474);
            if (Startup == true)
            {
                Debug.Log(475);
                yield return "sendtochaterror The introduction music is still playing. Command was ignored.";
                Debug.Log(476);
                yield break;
            }

            Debug.Log(477);
            if (ActiveBorder == true)
            {
                Debug.Log(478);
                yield return "sendtochaterror The module is still playing the section. Command was ignored";
                Debug.Log(479);
                yield break;
            }

            Debug.Log(480);
            if (Animating1 == true)
            {
                Debug.Log(481);
                yield return "sendtochaterror The module is performing an animation. Command was ignored";
                Debug.Log(482);
                yield break;
            }

            Debug.Log(483);
            if (Enterable == true)
            {
                Debug.Log(484);
                yield return "sendtochaterror You are not able to press the border again. Command was ignored";
                Debug.Log(485);
                yield break;
            }

            Debug.Log(486);
            Border.OnInteract();
        }

        else if (Regex.IsMatch(command, @"^\s*skip\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            Debug.Log(487);
            yield return null;

            Debug.Log(488);
            if (Startup == true)
            {
                Debug.Log(489);
                Backspace.OnInteract();
            }
            else if (ActiveBorder == true)
            {
                Debug.Log(490);
                Backspace.OnInteract();
            }
            else if (Animating1 == true)
            {
                Debug.Log(491);
                Backspace.OnInteract();
            }
            else
            {
                Debug.Log(492);
                yield return "sendtochaterror Nothing's skippable currently. Command was ignored.";
                Debug.Log(493);
                yield break;
            }
        }

        else if (Regex.IsMatch(command, @"^\s*fastclear\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            Debug.Log(494);
            yield return null;

            Debug.Log(495);
            if (Startup == true)
            {
                Debug.Log(496);
                yield return "sendtochaterror The introduction music is still playing. Command was ignored.";
                Debug.Log(497);
                yield break;
            }

            Debug.Log(498);
            if (ActiveBorder == true)
            {
                Debug.Log(499);
                yield return "sendtochaterror The module is still playing the section. Command was ignored";
                Debug.Log(500);
                yield break;
            }

            Debug.Log(501);
            if (Animating1 == true)
            {
                Debug.Log(502);
                yield return "sendtochaterror The module is performing an animation. Command was ignored";
                Debug.Log(503);
                yield break;
            }

            Debug.Log(504);
            if (Enterable == false)
            {
                Debug.Log(505);
                yield return "sendtochaterror The key is not yet pressable. Command was ignored";
                Debug.Log(506);
                yield break;
            }

            Debug.Log(507);
            while (TextBox.text.Length != 0)
            {
                Debug.Log(508);
                Backspace.OnInteract();
            }
        }
    }

    IEnumerator TwitchHandleForcedSolve()
    {
        Debug.Log(509);
        if (StrikeIncoming)
        {
            Debug.Log(510);
            StopAllCoroutines();
            Debug.Log(511);
            if (StrikeAudoReference != null)
            {
                Debug.Log(512);
                StrikeAudoReference.StopSound();
            }
            Debug.Log(513);
            LightBulbs[0].material = TheLights[1];
            Debug.Log(514);
            LightBulbs[1].material = TheLights[1];
            Debug.Log(515);
            LightBulbs[2].material = TheLights[1];
            Debug.Log(516);
            Module.HandlePass();
            Debug.Log(517);
            yield break;
        }
        Debug.Log(518);
        int start = Stages;
        Debug.Log(519);
        for (int i = start; i < 3; i++)
        {
            Debug.Log(520);
            while (!Playable) { yield return true; }
            Debug.Log(521);
            if (Toggleable)
            { 
                Debug.Log(522);
                Border.OnInteract();
            }
            Debug.Log(523);
            while (!Enterable) { yield return true; }
            Debug.Log(524);
            if (TextBox.text != PlayTheSection.name)
            {
                Debug.Log(525);
                int clearNum = -1;
                Debug.Log(526);
                for (int j = 0; j < TextBox.text.Length; j++)
                {
                    Debug.Log(527);
                    if (j == PlayTheSection.name.Length)
                    { 
                        Debug.Log(528);
                        break;
                    }
                    Debug.Log(529);
                    if (TextBox.text[j] != PlayTheSection.name[j])
                    {
                        Debug.Log(530);
                        clearNum = j;
                        Debug.Log(531);
                        int target = TextBox.text.Length - j;
                        Debug.Log(532);
                        for (int k = 0; k < target; k++)
                        {
                            Debug.Log(533);
                            Backspace.OnInteract();
                            Debug.Log(534);
                            yield return new WaitForSeconds(0.05f);
                        }
                        Debug.Log(535);
                        break;
                    }
                }
                Debug.Log(536);
                if (clearNum == -1)
                {
                    Debug.Log(537);
                    if (TextBox.text.Length > PlayTheSection.name.Length)
                    {
                        Debug.Log(538);
                        while (TextBox.text.Length > PlayTheSection.name.Length)
                        {
                            Debug.Log(539);
                            Backspace.OnInteract();
                            Debug.Log(540);
                            yield return new WaitForSeconds(0.05f);
                        }
                    }
                    else
                    {
                        Debug.Log(541);
                        yield return ProcessTwitchCommand("type " + PlayTheSection.name.Substring(TextBox.text.Length));
                    }
                }
                else
                { 
                    Debug.Log(542);
                    yield return ProcessTwitchCommand("type " + PlayTheSection.name.Substring(clearNum));
                }
            }
            Debug.Log(543);
            Enter.OnInteract();
        }
        Debug.Log(544);
        while (Animating1) { yield return true; }
        Debug.Log(555);
    }
}
