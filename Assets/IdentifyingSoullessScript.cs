using System.Collections;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

//Todo: Figure out why zooming in/out (on trackpad) causes keyboard press to play. See if it's caused by mouse wheel zoom
//Todo: Change the yield return new WaitForSecondsRealtime(.1f); back to the orignal times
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
		moduleId = moduleIdCounter++;
        SolveSound = UnityEngine.Random.Range(0, 50);
		for (int b = 0; b < TypableText.Count(); b++)
        {
            int KeyPress = b;
            TypableText[KeyPress].OnInteract += delegate
            {
                TypableKey(KeyPress);
				return false;
            };
        }
		
		for (int a = 0; a < ShiftButtons.Count(); a++)
        {
            int Shifting = a;
            ShiftButtons[Shifting].OnInteract += delegate
            {
                PressShift(Shifting);
				return false;
            };
        }
		
		for (int c = 0; c < UselessButtons.Count(); c++)
        {
            int Useless = c;
            if (Useless != 1)
            {
                UselessButtons[Useless].OnInteract += delegate
                {
                    UselessButtons[Useless].AddInteractionPunch(.2f);
                    Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
                    return false;
                };
            }
        }
		
		Backspace.OnInteract += delegate () { PressBackspace(); return false; };
		Enter.OnInteract += delegate () { PressEnter(); return false; };
		SpaceBar.OnInteract += delegate () { PressSpaceBar(); return false; };
		Border.OnInteract += delegate () { PressBorder(); return false; };
        UselessButtons[1].OnInteract += delegate () { PressCapsLock(); return false; };
        GetComponent<KMSelectable>().OnFocus += delegate () { focused = true; };
        GetComponent<KMSelectable>().OnDefocus += delegate () { focused = false; };
        if (Application.isEditor)
            focused = true;
    }
	
	
	void Start()
	{
		this.GetComponent<KMSelectable>().UpdateChildren();
		Module.OnActivate += Introduction;
	}

    void Update()
    {
        if (focused)
        {
            for (int i = 0; i < TypableKeys.Count(); i++)
            {
                if (Input.GetKeyDown(TypableKeys[i]))
                {
                    TypableText[i].OnInteract();
                }
            }
            for (int j = 0; j < ShiftKeys.Count(); j++)
            {
                if ((Input.GetKeyDown(ShiftKeys[j]) && !Shifted) || Input.GetKeyUp(ShiftKeys[j]))
                {
                    ShiftButtons[j].OnInteract();
                }
            }
            for (int k = 0; k < UselessKeys.Count(); k++)
            {
                if (Input.GetKeyDown(UselessKeys[k]) && k != 1)
                {
                    UselessButtons[k].OnInteract();
                }
            }
            for (int l = 0; l < OtherKeys.Count(); l++)
            {
                if (Input.GetKeyDown(OtherKeys[l]))
                {
                    switch (l)
                    {
                        case 0:
                            Backspace.OnInteract(); break;
                        case 1:
                            Enter.OnInteract(); break;
                        case 2:
                            SpaceBar.OnInteract(); break;
                        case 3:
                            UselessButtons[1].OnInteract(); break;
                        default:
                            break;
                    }
                }
            }
        }
    }

    void Introduction()
	{
		StartCoroutine(Reintroduction());
	}
	
	IEnumerator Reintroduction()
	{
		Startup = true;
		Debug.LogFormat("[Identifying Soulless #{0}] Unless you are using this log to report a bug or to check after you defused/exploded, you must now FC Soulless 4.", moduleId);
		AudioClip intro = NotBuffer[0];
		Audio.PlaySoundAtTransform(intro.name, transform);
        yield return new WaitForSecondsRealtime(.1f);
        //yield return new WaitForSecondsRealtime(intro.length);
		Playable = true;
		Startup = false;
	}
	
	void TypableKey(int KeyPress)
	{
		TypableText[KeyPress].AddInteractionPunch(.2f);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
		if (Playable && Enterable)
		{
			float width = 0;
			foreach (char symbol in TextBox.text)
			{
				CharacterInfo info;
				if (TextBox.font.GetCharacterInfo(symbol, out info, TextBox.fontSize, TextBox.fontStyle))
				{
					width += info.advance;
				}
			}
			width =  width * TextBox.characterSize * 0.1f;
			
			if (width < 0.28f)
			{
				TextBox.text += Text[KeyPress].text;
				if (width > 0.28)
				{
					string Copper = TextBox.text;
                    TextBox.text = Copper.Remove(Copper.Length - 1);
                }
			}
		}
	}
	
	void PressBackspace()
	{
		Backspace.AddInteractionPunch(.2f);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
        if (Playable)
		{
			if (TextBox.text.Length != 0)
			{
				string Copper = TextBox.text;
				Copper = Copper.Remove(Copper.Length - 1);
				TextBox.text = Copper;
			}
		}
	}
	
	void PressSpaceBar()
	{
		SpaceBar.AddInteractionPunch(.2f);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
        if (Playable && Enterable)
		{
			float width = 0;
			foreach (char symbol in TextBox.text)
			{
				CharacterInfo info;
				if (TextBox.font.GetCharacterInfo(symbol, out info, TextBox.fontSize, TextBox.fontStyle))
				{
					width += info.advance;
				}
			}
			width =  width * TextBox.characterSize * 0.1f;
			
			if (width < 0.28f)
			{
				TextBox.text += " ";
				if (width > 0.28)
				{
					string Copper = TextBox.text;
					Copper = Copper.Remove(Copper.Length - 1);
					TextBox.text = Copper;
				}
			}
		}
	}
	
	void PressBorder()
	{
		Border.AddInteractionPunch(.2f);
		if (Playable && Toggleable)
		{
			StartCoroutine(PlayTheQueue());
		}
	}
	
	void PressEnter()
	{
		Enter.AddInteractionPunch(.2f);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
        if (TextBox.text == "" && Enterable)
        {
            StartCoroutine(PlayTheQueue());
        }
        if (Playable && Enterable)
		{
			StartCoroutine(TheCorrect());
		}
	}
    void PressCapsLock()
    {
        UselessButtons[1].AddInteractionPunch(.2f);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
		CapsLocked = !CapsLocked;
        for (int b = 0; b < Text.Length; b++)
        {
            Text[b].text = Shifted ? CapsLocked ? ChangedText[3][b] : ChangedText[1][b] : CapsLocked ? ChangedText[2][b] : ChangedText[0][b];
        }
    }

    void PressShift(int Shifting)
	{
		ShiftButtons[Shifting].AddInteractionPunch(.2f);
        Audio.PlaySoundAtTransform(NotBuffer[1].name, transform);
        StartingNumber = Shifted ? 0 : 1;
        Shifted = !Shifted;
        for (int b = 0; b < Text.Length; b++)
        {
            Text[b].text = Shifted ? CapsLocked ? ChangedText[3][b] : ChangedText[1][b] : CapsLocked ? ChangedText[2][b] : ChangedText[0][b];
        }
	}

    IEnumerator StopStrikeAudio()
    {
        yield return new WaitForSecondsRealtime(NotBuffer[4].length);
        StrikeAudoReference.StopSound();
        StrikeAudoReference = null;
    }
	
	IEnumerator PlayTheQueue()
	{
		ActiveBorder = true;
		Playable = false;
        if (Toggleable == false)
        {
            PlayTheSection = SoullessSections[StoredSection];
            Debug.LogFormat("[Identifying Soulless #{0}] Replaying section...", moduleId);
        }
        else
        {
            Toggleable = false;
            int index = UnityEngine.Random.Range(0, SoullessSections.Length);
            PlayTheSection = SoullessSections[index];
            StoredSection = index;
            Debug.LogFormat("[Identifying Soulless #{0}] The section played: {1}", moduleId, PlayTheSection.name);
        }
        Audio.PlaySoundAtTransform(PlayTheSection.name, transform);
        //yield return new WaitForSecondsRealtime(PlayTheSection.length);
        yield return new WaitForSecondsRealtime(.1f);
        Playable = true;
		ActiveBorder = false;
		Enterable = true;
	}

    IEnumerator TheCorrect()
	{
		string Analysis = TextBox.text;
		TextBox.text = "";
		if (Analysis == PlayTheSection.name)
		{
			Stages++;
			Playable = false;
			Enterable = false;
            if (Stages == 3)
            {
                Animating1 = true;
                Debug.LogFormat("[Identifying Soulless #{0}] You submitted {1}, and successfully identified three sections in a row.", moduleId, Analysis);
                if (Bomb.GetTime() < 60)
                {
                    Audio.PlaySoundAtTransform(NotBuffer[10].name, transform);
                    LightBulbs[2].material = TheLights[1];
                }
                else if (SolveSound == 0)
                {
                    Audio.PlaySoundAtTransform(NotBuffer[5].name, transform);
                    yield return new WaitForSecondsRealtime(0.05f);
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(1.05f);
                    LightBulbs[0].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.525f);
                    LightBulbs[2].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[2].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[0].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.27125f);
                    LightBulbs[0].material = TheLights[0];
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(1.525f);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(1.05f);
                    LightBulbs[0].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.525f);
                    LightBulbs[2].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[2].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.063125f);
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[0].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.27125f);
                    LightBulbs[0].material = TheLights[0];
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.435f);
                    LightBulbs[0].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.025f);
                    LightBulbs[1].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.025f);
                    LightBulbs[2].material = TheLights[1];
                }
                else
                {
                    Audio.PlaySoundAtTransform(NotBuffer[3].name, transform);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[0].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[1].material = TheLights[0];
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.432f);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.432f);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[0];
                    LightBulbs[2].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[0].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[0].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[1].material = TheLights[0];
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.432f);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.432f);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[0];
                    LightBulbs[2].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[0].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[0].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[1].material = TheLights[0];
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.432f);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.432f);
                    LightBulbs[0].material = TheLights[0];
                    LightBulbs[2].material = TheLights[0];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[0];
                    LightBulbs[2].material = TheLights[1];
                    yield return new WaitForSecondsRealtime(0.216f);
                    LightBulbs[0].material = TheLights[1];
                    LightBulbs[1].material = TheLights[1];
                    LightBulbs[2].material = TheLights[1];
                }
                Debug.LogFormat("[Identifying Soulless #{0}] The module has been solved. Great job.", moduleId);
                Module.HandlePass();
                Animating1 = false;
            }

            else
            {
                Debug.LogFormat("[Identifying Soulless #{0}] You submitted {1}. That matches what was played. Stage passed.", moduleId, Analysis);
                Animating1 = true;
                if (Analysis == "Message To Blue")
                {
                    Audio.PlaySoundAtTransform(NotBuffer[9].name, transform);
                    LightBulbs[Stages - 1].material = TheLights[1];
                    TextBox.text = "Message To Blue:";
                    yield return new WaitForSecondsRealtime(0.27f);
                    TextBox.text += " H";
                    yield return new WaitForSecondsRealtime(0.27f);
                    TextBox.text += "I";
                    yield return new WaitForSecondsRealtime(0.27f);
                    TextBox.text += "T";
                    yield return new WaitForSecondsRealtime(0.54f);
                    TextBox.text += " M";
                    yield return new WaitForSecondsRealtime(0.27f);
                    TextBox.text += "O";
                    yield return new WaitForSecondsRealtime(0.27f);
                    TextBox.text += "A";
                    yield return new WaitForSecondsRealtime(0.27f);
                    TextBox.text += "R";
                    yield return new WaitForSecondsRealtime(0.54f);
                    TextBox.text += " N";
                    yield return new WaitForSecondsRealtime(0.27f);
                    TextBox.text += "O";
                    yield return new WaitForSecondsRealtime(0.27f);
                    TextBox.text += "T";
                    yield return new WaitForSecondsRealtime(0.27f);
                    TextBox.text += "E";
                    yield return new WaitForSecondsRealtime(0.27f);
                    TextBox.text += "S";
                    yield return new WaitForSecondsRealtime(0.35f);
                    TextBox.text += "!";
                    yield return new WaitForSecondsRealtime(1.55f);
                    TextBox.text = "";
                }
                else if (Analysis == "Break These Chains")
                {
                    Audio.PlaySoundAtTransform(NotBuffer[11].name, transform);
                    LightBulbs[Stages - 1].material = TheLights[1];
                    TextBox.text = "Break these chains";
                    yield return new WaitForSeconds(1.125f);
                    TextBox.text = "that take your freedom";
                    yield return new WaitForSeconds(1.875f);
                    TextBox.text = "Liberation";
                    yield return new WaitForSeconds(1.5f);
                    TextBox.text += " from your nation";
                    yield return new WaitForSeconds(1.5f);
                    TextBox.text = "Break these chains";
                    yield return new WaitForSeconds(1.125f);
                    TextBox.text = "and fly to heaven";
                    yield return new WaitForSeconds(1.875f);
                    TextBox.text = "Liberation";
                    yield return new WaitForSeconds(1.5f);
                    TextBox.text += " from your nation";
                    yield return new WaitForSeconds(1.5f);
                    TextBox.text = "";
                }
                else
                {
                    AudioClip clip;
                    if (PlayTheSection.name == "Machinations")
                    {
                        clip = NotBuffer[6];
                    }
                    else if (PlayTheSection.name == "Caged")
                    {
                        clip = NotBuffer[7];
                    }
                    else if (PlayTheSection.name == "Outro")
                    {
                        clip = NotBuffer[8];
                    }
                    else
                        clip = NotBuffer[2];
                    Audio.PlaySoundAtTransform(clip.name, transform);
                    float time = 0f;
                    while (time < clip.length)
                    {
                        LightBulbs[Stages - 1].material = TheLights[1];
                        yield return new WaitForSecondsRealtime(0.075f);
                        LightBulbs[Stages - 1].material = TheLights[0];
                        yield return new WaitForSecondsRealtime(0.075f);
                        time += Time.deltaTime + (0.075f * 2);
                    }
                    LightBulbs[Stages - 1].material = TheLights[1];
                }
                Playable = true;
                Toggleable = true;
                Animating1 = false;
            }
		}
		
		else
		{
			Debug.LogFormat("[Identifying Soulless #{0}] You submitted {1}. That's sad.", moduleId, Analysis);
            StrikeIncoming = true;
            Animating1 = true;

            StrikeAudoReference = Audio.PlaySoundAtTransformWithRef(NotBuffer[4].name, transform);
            Audio.PlaySoundAtTransform(NotBuffer[4].name, transform);
            StartCoroutine(StopStrikeAudio());
            Enterable = false;
			
			LightBulbs[0].material = TheLights[2];
			LightBulbs[1].material = TheLights[0];
			yield return new WaitForSecondsRealtime(0.4f);
			LightBulbs[1].material = TheLights[2];
			yield return new WaitForSecondsRealtime(0.4f);
			LightBulbs[2].material = TheLights[2];
			yield return new WaitForSecondsRealtime(1.0f);
			LightBulbs[0].material = TheLights[0];
			yield return new WaitForSecondsRealtime(0.25f);
			LightBulbs[1].material = TheLights[0];
			yield return new WaitForSecondsRealtime(0.25f);
            LightBulbs[2].material = TheLights[0];
            yield return new WaitForSecondsRealtime(0.8f);
            LightBulbs[0].material = TheLights[2];
            LightBulbs[1].material = TheLights[2];
            LightBulbs[2].material = TheLights[2];
            yield return new WaitForSecondsRealtime(0.3f);
            LightBulbs[0].material = TheLights[0];
            LightBulbs[1].material = TheLights[0];
            LightBulbs[2].material = TheLights[0];
            yield return new WaitForSecondsRealtime(0.3f);
            LightBulbs[0].material = TheLights[2];
            LightBulbs[1].material = TheLights[2];
            LightBulbs[2].material = TheLights[2];
            yield return new WaitForSecondsRealtime(0.3f);
            LightBulbs[0].material = TheLights[0];
            LightBulbs[1].material = TheLights[0];
            LightBulbs[2].material = TheLights[0];
            yield return new WaitForSecondsRealtime(0.3f);
            LightBulbs[0].material = TheLights[2];
            LightBulbs[1].material = TheLights[2];
            LightBulbs[2].material = TheLights[2];
            yield return new WaitForSecondsRealtime(0.3f);
            Debug.LogFormat("[Identifying Soulless #{0}] You did not imagine the nerves. I have given you a strike for your failure.", moduleId);
			yield return new WaitForSecondsRealtime(1f);
			LightBulbs[0].material = TheLights[0];
			LightBulbs[1].material = TheLights[0];
			LightBulbs[2].material = TheLights[0];
            StrikeCount++;
            if (StrikeCount % 2 == 0 && Stages < 2)
            {
                Stages++;
                if (StrikeCount == 2)
                    Debug.LogFormat("[Identifying Soulless #{0}] Seems you might need some help. Stage skipped.", moduleId);
                else if (StrikeCount == 4)
                    Debug.LogFormat("[Identifying Soulless #{0}] Further help required. Stage 2 skipped as well.", moduleId);
            }
            if (Stages > 0)
                LightBulbs[0].material = TheLights[1];
            if (Stages > 1)
                LightBulbs[1].material = TheLights[1];
			Playable = true;
			Toggleable = true;
			Animating1 = false;
			Module.HandleStrike();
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
		string[] parameters = command.Split(' ');
		if (Regex.IsMatch(parameters[0], @"^\s*type\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
		{
			yield return null;
			
			if (Startup == true)
			{
				yield return "sendtochaterror The introduction music is still playing. Command was ignored";
				yield break;
			}
			
			if (ActiveBorder == true)
			{
				yield return "sendtochaterror The module is still playing the section. Command was ignored";
				yield break;
			}
			
			if (Animating1 == true)
			{
				yield return "sendtochaterror The module is performing an animation. Command was ignored";
				yield break;
			}
			
			if (Enterable == false)
			{
				yield return "sendtochaterror The keys are not yet pressable. Command was ignored";
				yield break;
			}
			
			for (int x = 0; x < parameters.Length - 1; x++)
			{
				foreach (char c in parameters[x+1])
				{
					if (!c.ToString().EqualsAny(ChangedText[0]) && !c.ToString().EqualsAny(ChangedText[1]))
					{
						yield return "sendtochaterror The command being submitted contains a character that is not + typable in the given keyboard";
						yield break;
					}
				}
			}

            if (CapsLocked)
            {
                UselessButtons[1].OnInteract();
                yield return new WaitForSeconds(0.01f);
            }

            for (int y = 0; y < parameters.Length - 1; y++)
			{
				yield return "trycancel The command to type the text given was halted due to a cancel request";
				foreach (char c in parameters[y+1])
				{
					yield return "trycancel The command to type the text given was halted due to a cancel request";
					Current = TextBox.text;
					if (!c.ToString().EqualsAny(ChangedText[StartingNumber]))
					{
						ShiftButtons[0].OnInteract();
						yield return new WaitForSecondsRealtime(0.05f);
					}
					
					for (int z = 0; z < ChangedText[StartingNumber].Count(); z++)
					{
						if (c.ToString() == ChangedText[StartingNumber][z])
						{
							TypableText[z].OnInteract();
							yield return new WaitForSecondsRealtime(0.05f);
							break;
						}
					}
					
					if (Current == TextBox.text)
					{
						yield return "sendtochaterror The command was stopped due to the text box not able to recieve more characters";
						yield break;
					}
				}

				if (y != parameters.Length - 2)
				{
					SpaceBar.OnInteract();
					yield return new WaitForSecondsRealtime(0.05f);
				}
				
				if (Current == TextBox.text)
				{
					yield return "sendtochaterror The command was stopped due to the text box not able to recieve more characters";
					yield break;
				}
			}
		}
		
		else if (Regex.IsMatch(command, @"^\s*clear\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
		{
			yield return null;
			
			if (Startup == true)
			{
				yield return "sendtochaterror The introduction music is still playing. Command was ignored";
				yield break;
			}
			
			if (ActiveBorder == true)
			{
				yield return "sendtochaterror The module is still playing the section. Command was ignored";
				yield break;
			}
			
			if (Animating1 == true)
			{
				yield return "sendtochaterror The module is performing an animation. Command was ignored";
				yield break;
			}
			
			if (Enterable == false)
			{
				yield return "sendtochaterror The key is not yet pressable. Command was ignored";
				yield break;
			}
			
			while (TextBox.text.Length != 0)
			{
				yield return "trycancel The command to clear text in the text box was halted due to a cancel request";
				Backspace.OnInteract();
				yield return new WaitForSecondsRealtime(0.05f);
			}
		}
		
		else if (Regex.IsMatch(command, @"^\s*submit\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
		{
			yield return null;
			
			if (Startup == true)
			{
				yield return "sendtochaterror The introduction music is still playing. Command was ignored";
				yield break;
			}
			
			if (ActiveBorder == true)
			{
				yield return "sendtochaterror The module is still playing the section. Command was ignored";
				yield break;
			}
			
			if (Animating1 == true)
			{
				yield return "sendtochaterror The module is performing an animation. Command was ignored";
				yield break;
			}
			
			if (Enterable == false)
			{
				yield return "sendtochaterror The key is not yet pressable. Command was ignored";
				yield break;
			}
			yield return "solve";
			yield return "strike";
				Enter.OnInteract();
		}
		
		else if (Regex.IsMatch(command, @"^\s*play\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
		{
			yield return null;
			
			if (Startup == true)
			{
				yield return "sendtochaterror The introduction music is still playing. Command was ignored.";
				yield break;
			}
			
			if (ActiveBorder == true)
			{
				yield return "sendtochaterror The module is still playing the section. Command was ignored";
				yield break;
			}
			
			if (Animating1 == true)
			{
				yield return "sendtochaterror The module is performing an animation. Command was ignored";
				yield break;
			}
			
			if (Enterable == true)
			{
				yield return "sendtochaterror You are not able to press the border again. Command was ignored";
				yield break;
			}
			
			Border.OnInteract();
		}

        else if (Regex.IsMatch(command, @"^\s*skip\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            yield return null;

            if (Startup == true)
            {
                Backspace.OnInteract();
            }
            else if (ActiveBorder == true)
            {
                Backspace.OnInteract();
            }
            else if (Animating1 == true)
            {
                Backspace.OnInteract();
            }
            else
            {
                yield return "sendtochaterror Nothing's skippable currently. Command was ignored.";
                yield break;
            }
        }

        else if (Regex.IsMatch(command, @"^\s*fastclear\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
		{
			yield return null;
			
			if (Startup == true)
			{
				yield return "sendtochaterror The introduction music is still playing. Command was ignored.";
				yield break;
			}
			
			if (ActiveBorder == true)
			{
				yield return "sendtochaterror The module is still playing the section. Command was ignored";
				yield break;
			}
			
			if (Animating1 == true)
			{
				yield return "sendtochaterror The module is performing an animation. Command was ignored";
				yield break;
			}
			
			if (Enterable == false)
			{
				yield return "sendtochaterror The key is not yet pressable. Command was ignored";
				yield break;
			}
			
			while (TextBox.text.Length != 0)
			{
				Backspace.OnInteract();
			}
		}
	}

    IEnumerator TwitchHandleForcedSolve()
    {
        if (StrikeIncoming)
        {
            StopAllCoroutines();
            if (StrikeAudoReference != null)
            {
                StrikeAudoReference.StopSound();
            }
            LightBulbs[0].material = TheLights[1];
            LightBulbs[1].material = TheLights[1];
            LightBulbs[2].material = TheLights[1];
            Module.HandlePass();
            yield break;
        }
        int start = Stages;
        for (int i = start; i < 3; i++)
        {
            while (!Playable) { yield return true; }
            if (Toggleable)
                Border.OnInteract();
            while (!Enterable) { yield return true; }
            if (TextBox.text != PlayTheSection.name)
            {
                int clearNum = -1;
                for (int j = 0; j < TextBox.text.Length; j++)
                {
                    if (j == PlayTheSection.name.Length)
                        break;
                    if (TextBox.text[j] != PlayTheSection.name[j])
                    {
                        clearNum = j;
                        int target = TextBox.text.Length - j;
                        for (int k = 0; k < target; k++)
                        {
                            Backspace.OnInteract();
                            yield return new WaitForSeconds(0.05f);
                        }
                        break;
                    }
                }
                if (clearNum == -1)
                {
                    if (TextBox.text.Length > PlayTheSection.name.Length)
                    {
                        while (TextBox.text.Length > PlayTheSection.name.Length)
                        {
                            Backspace.OnInteract();
                            yield return new WaitForSeconds(0.05f);
                        }
                    }
                    else
                        yield return ProcessTwitchCommand("type " + PlayTheSection.name.Substring(TextBox.text.Length));
                }
                else
                    yield return ProcessTwitchCommand("type " + PlayTheSection.name.Substring(clearNum));
            }
            Enter.OnInteract();
        }
        while (Animating1) { yield return true; }
    }
}
