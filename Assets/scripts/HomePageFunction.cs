using System.Threading.Tasks;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class HomePageFunction : MonoBehaviour
{

    [SerializeField]
    private TMP_Text reccoTitle;
    [SerializeField]
    private TMP_Text reccoDesc;
    [SerializeField]
    private Image reccoIMG;
    [SerializeField]
    private TMP_Text reccoZodiac;
    
    public void Toggle_AR_Ring()
    {
        UIManager.Instance.SwitchScreens(-1);
    }

    public void Toggle_Scanner()
    {
        UIManager.Instance.SwitchScreens(-1);
    }

    public async Task Show_Zodiac_Recommendation()
    {
        ZodiacRec recData = await DatabaseReadWrite.Instance.GetZodiacRec();

        if (recData != null)
        {
            reccoTitle.text = recData.name;
            reccoDesc.text = recData.desc;
            reccoIMG.sprite = Resources.Load<Sprite>($"{recData.img_name}");
            reccoZodiac.text = $"In 2026, those born in the year of the {UserManager.Instance.zodiac} should buy...";
            UIManager.Instance.SwitchScreens(5);
        }
    }
}
