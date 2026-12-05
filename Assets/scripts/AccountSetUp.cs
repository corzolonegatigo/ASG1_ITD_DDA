using System;
using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class AccountSetUp : MonoBehaviour
{

    // init refs
    public TMP_InputField emailField;
    public TMP_InputField passwordField;
    public TMP_Text error_msg_em_pw; 
    public TMP_Text error_msg_username;
    public TMP_Text error_msg_dob;
    
    [SerializeField]
    private TMP_InputField usernameField;

    // d.o.b input thing
    [SerializeField]
    private TMP_InputField dobDayField;
    [SerializeField]
    private TMP_Dropdown dobMonthField;
    [SerializeField]
    private TMP_InputField dobYearField;

    public User user;
    public FirebaseUser mUser;


    // usage explained in Start()
    private string regexPattern; 
    private Regex validatePasswordInputStrength;

    // key vars for writing / reading from db. kept priv for now (because all this info should be easily extratible anyways). assign here to 
    private string UID;
    private string password;


    private bool ValidateSignIn(string email, string password)
    {
        if (password.Length < 8)
        {
            error_msg_em_pw.text = "Please set a password with 8 or more characters";
            return false;
        } else if (email.Length < 6 || !email.Contains("@") || !email.Contains(".")) // if too short or missing key characters
        {
            error_msg_em_pw.text = "Please set a valid email";
            return false;
        } else if (!validatePasswordInputStrength.IsMatch(password)) // runs the regex on my poor little string
        {
            error_msg_em_pw.text = "Please use a stronger password, include lowercase, uppercase, and numbers";
            return false;
        }

        // if miss all fail cases = not fail = true = valid
        return true;
    }

    private void setErrorMessage (AuthError errorCode) // firebase errors or stuff not caught by ValidateSignIn (which are still firebase errors mind)
    {
         switch (errorCode)
        {
            case AuthError.MissingEmail:
                error_msg_em_pw.text = "Please enter a valid email";
                break;
            case AuthError.MissingPassword:
                error_msg_em_pw.text = "Please enter a valid password";
                break;
            case AuthError.WrongPassword:
                error_msg_em_pw.text = "Password is incorrect";
                break;
            case AuthError.InvalidEmail:
                error_msg_em_pw.text = "Please enter a valid email";
                break;
            case AuthError.EmailAlreadyInUse:
                error_msg_em_pw.text = "This email is already in use";
                break;
            default:
                error_msg_em_pw.text = "Undefined Error";
                Debug.Log(errorCode);
                break;
        }
    }

    public void SignUp()
    {
        UserManager.Instance.email = emailField.text;
        password = passwordField.text;

        if (ValidateSignIn(UserManager.Instance.email, password))
        {
            FirebaseAuth
                .DefaultInstance
                .CreateUserWithEmailAndPasswordAsync(UserManager.Instance.email, password)
                .ContinueWithOnMainThread(task =>
                 {
                     if (task.IsFaulted)
                     {
                        // get fb error code, feed into func to set correct error text
                        FirebaseException firebaseException = task.Exception.GetBaseException() as FirebaseException;
                        AuthError errorCode = (AuthError)firebaseException.ErrorCode;
                        setErrorMessage(errorCode);
                     } else if (task.IsCanceled) // explode
                     {
                         Debug.Log("uhm");
                     } else // no other cases i guess
                     {
                         AuthResult authResult = task.Result;

                        // gets uid
                        UID = authResult.User.UserId;

                        // enable other part of user setup (set username)
                        UserManager.Instance.usernameSetupPanel.SetActive(true);
                        UserManager.Instance.signupPanel.SetActive(false);

                        // reset error msg
                        error_msg_em_pw.text = "";
                        
                     }
                 });
        }
    }

    public void SetUsername()
    {
        UserManager.Instance.username = usernameField.text;

        if (UserManager.Instance.username.Length < 8 || UserManager.Instance.username.Length > 20)
        {
            error_msg_username.text = "Please create a username between 8 to 20 characters.";
        } else
        {
            // can pass to next section. this part is p simple

            UserManager.Instance.usernameSetupPanel.SetActive(false);
            UserManager.Instance.dobSetupPanel.SetActive(true);
        }
    }

    public void DetermineZodiac() // base of https://time.now/tool/gregorian-lunar-calendar-converter/; offset (which is 35) is an approx and will have edge cases (also the offseting is way easier in js omg)
    {
        string[] zodiacs = {"Monkey", "Rooster", "Dog", "Pig", "Rat", "Ox", "Tiger", "Rabbit", "Dragon", "Snake", "Horse", "Goat"};
        

        UserManager.Instance.dateOfBirth = UserManager.Instance.dateOfBirth.Subtract(TimeSpan.FromDays(35));
        int lunarYear = UserManager.Instance.dateOfBirth.Year;
        
        UserManager.Instance.zodiac = zodiacs[lunarYear % 12]; // i believe in my heart this works


    }

    public void SetDOB() // 1 dropdowns + 2 textfield for now. might set up as a calendar datepicker, who knows
    {
        Debug.Log("calendar ja");

        string day = dobDayField.text;
        int monthIdx = dobMonthField.value;
        string year = dobYearField.text;
        

        int dayInt = Int32.Parse(day);
        int yearInt = Int32.Parse(year);
        if (dayInt < 1 || dayInt > 31)
        {
            error_msg_dob.text = "Please enter a valid day (between 1 and 31)";
        } else if (yearInt < 1900 || yearInt > 2027)
        {
            error_msg_dob.text = "Please enter your actual birth year";
        } else
        {
            // dropdowns can only return the index value of the selected option (i think according to docs)
            // regardless, all you need is the month in numerical > basic math can format it for us
            // p sure theres a nicer way i can write this using {() ? : } but should work? 
            string month = (monthIdx + 1).ToString();
            if (month.Length == 1) { month = "0" + month;}

            UserManager.Instance.dateOfBirth = DateTime.ParseExact(String.Concat(year, month, day), "yyyyMMdd", CultureInfo.InvariantCulture);
            
            
            DetermineZodiac();
            UserManager.Instance.dobSetupPanel.SetActive(false);
            user = new User(UserManager.Instance.username, UserManager.Instance.email, UserManager.Instance.dateOfBirth, UserManager.Instance.zodiac);


            UserManager.Instance.homePanel.SetActive(true);
        }     
    }

    

    void Start()
    {

        // im sorry i gpt'ed the regex pattern i just dont feel like figuring out regex rn 
        // https://chatgpt.com/share/6b10367c-1f08-83ec-8e99-c63ade4628d8
        // essentially, check for presence of lowercase, uppercase, and numerics together in one string (hopefully i dont need to validate for injections or something idk how firebase deals with this) 
        regexPattern = @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d).+$";
        validatePasswordInputStrength = new Regex(regexPattern);
        
        // set vis of screens
        UserManager.Instance.signupPanel.SetActive(true);
        UserManager.Instance.usernameSetupPanel.SetActive(false);
        UserManager.Instance.dobSetupPanel.SetActive(false);
        
        // reset error msg (in case but shouldnt need lah)
        error_msg_em_pw.text = "";
        error_msg_username.text = "";

    }
}
