using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public sealed class JackpotGame : MonoBehaviour
{
    readonly Reel[] reels = new Reel[3];
    readonly int[] bets = {10, 50, 100};
    readonly Button[] choices = new Button[3];
    readonly System.Random rng = new System.Random();
    SlotRound round;
    RectTransform root, lever;
    Text balance, message, spinLabel;
    Button spin;
    Font font;
    int bet = 10;
    static readonly Color Gold = new Color32(255,198,78,255);
    static readonly Color Ink = new Color32(24,16,68,255);
    static readonly Color Violet = new Color32(70,58,143,255);

    void Start()
    {
        round = new SlotRound(rng);
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        new GameObject("Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
        var canvas = new GameObject("Arcade", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1040,624);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        root = (RectTransform)canvas.transform;
        var bg = Picture("bg_gradient",0,0,1040,624);
        bg.anchorMin = Vector2.zero;
        bg.anchorMax = Vector2.one;
        bg.sizeDelta = Vector2.zero;
        lever = Picture("slot-machine2",-186,0,816,624);
        Picture("slot-machine1",-186,0,816,624);

        var icons = new Texture[4];
        for (int i = 0; i < icons.Length; i++) icons[i] = Art("slot-symbol" + (i+1));
        for (int i = 0; i < reels.Length; i++)
        {
            var window = Box("Reel " + (i+1), -312 + i*130,-39,108,209,Color.clear);
            reels[i] = new Reel(window,icons,i+1);
        }
        for (int side = -1; side <= 1; side += 2)
            Box("Payline",-182+side*201,-39,28,5,Gold);
        Box("Readout",-182,-288,404,44,Ink);
        message = Label("Match three across the middle",-182,-288,386,22,Color.white);
        message.name = "Result";
        const int x = 350;
        Box("Panel",x,0,292,568,Ink);
        Box("Trim",x,281,292,6,Gold);
        Label("C R E D I T S",x,245,240,16,Gold);
        balance = Label("",x,200,250,44,Color.white);
        balance.name = "Balance";
        Box("Rule",x,161,246,2,Violet);
        Label("THREE OF A KIND",x,131,260,17,Gold);
        for (int i = 0; i < icons.Length; i++)
        {
            int col = x - 92 + (i % 2)*126;
            int y = 78 - (i/2)*62;
            Picture("slot-symbol"+(i+1),col,y,48,48);
            Label(SlotRound.Multiplier(i)+"x",col+55,y,58,21,Color.white);
        }
        Box("Rule",x,-31,246,2,Violet);
        Label("SELECT BET",x,-63,240,16,Gold);
        for (int i = 0; i < bets.Length; i++)
        {
            int amount = bets[i];
            choices[i] = Control(amount.ToString(),x-85+i*85,-112,76,52);
            choices[i].onClick.AddListener(() => { bet = amount; Refresh(); });
        }
        spin = Control("SPIN",x,-207,246,86);
        spin.image.color = Gold;
        spinLabel = spin.GetComponentInChildren<Text>();
        spinLabel.color = Ink;
        spinLabel.fontSize = 30;
        spin.onClick.AddListener(Play);
        Refresh();
    }

    void Play()
    {
        if (round.Credits == 0 && !round.Spinning)
        {
            round = new SlotRound(rng);
            bet = 10;
            message.text = "New game";
            message.color = Color.white;
            Refresh();
        }
        else if (round.Begin(bet)) StartCoroutine(Spin());
    }

    IEnumerator Spin()
    {
        message.color = Color.white;
        message.text = "Good luck!";
        Refresh();
        for (int i = 0; i < 3; i++) reels[i].Plan(round.Stop(i),i);
        float elapsed = 0;
        do
        {
            yield return null;
            elapsed += Time.deltaTime;
            float pull = Mathf.Sin(Mathf.PI * Mathf.Clamp01(elapsed / .42f));
            lever.anchoredPosition = new Vector2(-186,-90*pull);
            for (int i = 0; i < 3; i++) reels[i].Animate(elapsed / (1.25f + .32f*i));
        } while (elapsed < 1.9f);

        int prize = round.Settle();
        message.text = prize > 0 ? "WIN   +" + prize : round.Credits == 0 ? "Out of credits" : "No match";
        message.color = prize > 0 ? Gold : Color.white;
        if (round.Credits < bet) bet = 10;
        Refresh();
    }

    void Refresh()
    {
        balance.text = round.Credits.ToString("N0");
        spin.interactable = !round.Spinning;
        spinLabel.text = round.Spinning ? "SPINNING" : round.Credits == 0 ? "NEW GAME" : "SPIN";
        for (int i = 0; i < choices.Length; i++)
        {
            bool active = bets[i] == bet;
            choices[i].image.color = active ? Gold : Violet;
            choices[i].GetComponentInChildren<Text>().color = active ? Ink : Color.white;
            choices[i].interactable = !round.Spinning && bets[i] <= round.Credits;
        }
    }

    T Element<T>(string title,float x,float y,float w,float h) where T : Graphic
    {
        var item = new GameObject(title,typeof(RectTransform)).AddComponent<T>();
        item.transform.SetParent(root,false);
        item.rectTransform.sizeDelta = new Vector2(w,h);
        item.rectTransform.anchoredPosition = new Vector2(x,y);
        item.raycastTarget = false;
        return item;
    }

    static Texture Art(string id) => Resources.Load<Texture2D>("Jackpot/"+id);

    RectTransform Picture(string id,float x,float y,float w,float h)
    {
        var image = Element<RawImage>(id,x,y,w,h);
        image.texture = Art(id);
        return image.rectTransform;
    }

    RectTransform Box(string title,float x,float y,float w,float h,Color color)
    {
        var image = Element<Image>(title,x,y,w,h);
        image.color = color;
        return image.rectTransform;
    }

    Text Label(string value,float x,float y,float width,int size,Color color)
    {
        var label = Element<Text>(value,x,y,width,size*1.6f);
        label.font = font;
        label.fontStyle = FontStyle.Bold;
        label.fontSize = size;
        label.color = color;
        label.alignment = TextAnchor.MiddleCenter;
        label.text = value;
        return label;
    }

    Button Control(string title,float x,float y,float w,float h)
    {
        var image = Element<Image>(title,x,y,w,h);
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        Label(title,0,0,w,22,Color.white).transform.SetParent(image.transform,false);
        return button;
    }
}
