using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class CabinetTests
{
    [UnityTest]
    public IEnumerator SpinLocksControlsAndPaysTheVisibleResult()
    {
        yield return SceneManager.LoadSceneAsync("Jackpot");
        yield return null;
        var spin = GameObject.Find("Arcade/SPIN").GetComponent<Button>();
        var stake = GameObject.Find("Arcade/50").GetComponent<Button>();
        var balance = GameObject.Find("Arcade/Balance").GetComponent<Text>();
        stake.onClick.Invoke();
        spin.onClick.Invoke();
        Assert.IsFalse(spin.interactable);
        Assert.IsFalse(stake.interactable);
        Assert.AreEqual("450", balance.text);
        yield return new WaitForSeconds(2.2f);
        Assert.IsTrue(spin.interactable);
        Assert.IsTrue(stake.interactable);

        string[] names = new string[3];
        for (int i = 0; i < 3; i++)
        {
            var window = GameObject.Find("Arcade/Reel " + (i + 1)).transform;
            var middle = window.GetChild(2).GetComponent<RawImage>();
            Assert.AreEqual(Vector2.zero, middle.rectTransform.anchoredPosition);
            names[i] = middle.texture.name;
            StringAssert.IsMatch("^slot-symbol[1-4]$", names[i]);
        }
        int win = 0;
        if (names[0] == names[1] && names[1] == names[2])
            win = 50 * new[] {24,8,12,16}[names[0][11] - '1'];
        Assert.AreEqual((450 + win).ToString("N0"), balance.text);
    }
}
