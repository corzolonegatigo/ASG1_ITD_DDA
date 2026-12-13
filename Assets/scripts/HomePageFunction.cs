using System.Threading.Tasks;
using TMPro;
using Unity.XR.CoreUtils;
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

    private bool showed_zodiac;
    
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
        UIManager.Instance.SwitchScreens(5);
        if (recData != null)
        {
            reccoTitle.text = recData.name;
            reccoDesc.text = recData.desc;
            reccoIMG.sprite = Resources.Load<Sprite>($"{recData.img_name}");
            reccoZodiac.text = $"In 2026, those born in the year of the {UserManager.Instance.zodiac} should buy...";
            UIManager.Instance.SwitchScreens(5);
        }
    }

    async void OnEnable()
    {
        Debug.Log("hi");
        if (!showed_zodiac) {await Show_Zodiac_Recommendation();}
        showed_zodiac = true;
    }

    public void retog_show_zodiac()
    {
        showed_zodiac = false;
    }

    void Awake()
    {
        showed_zodiac = false;
    }
}
