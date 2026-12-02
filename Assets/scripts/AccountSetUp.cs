using System;
using System.Collections;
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
    public TMP_Text error_msg; // in theory if this is outside of all the panels it SHOULD work globally.
    
    [SerializeField]
    private TMP_InputField usernameField;

    // d.o.b input thing
    [SerializeField]
    private TMP_InputField dobDayField;
    [SerializeField]
    private TMP_InputField dobMonthField;
    [SerializeField]
    private TMP_InputField dobYearField;

    // panels
    [SerializeField]
    private GameObject usernameSetupPanel;
    [SerializeField]
    private GameObject dobSetupPanel;
    [SerializeField]
    private GameObject signupPanel;

    public User user;
    public FirebaseUser mUser;


    // usage explained in Start()
    private string regexPattern; 
    private Regex validatePasswordInputStrength;

    // key vars for writing / reading from db. kept priv for now (because all this info should be easily extratible anyways). assign here to 
    private string username;
    private string password;
    private string email;
    private DateTime dateOfBirth;
    private string zodiac;



    private bool ValidateSignIn(string email, string password)
    {
        if (password.Length < 8)
        {
            error_msg.text = "Please set a password with 8 or more characters";
            return false;
        } else if (email.Length < 6 || !email.Contains("@") || !email.Contains(".")) // if too short or missing key characters
        {
            error_msg.text = "Please set a valid email";
            return false;
        } else if (!validatePasswordInputStrength.IsMatch(password)) // runs the regex on my poor little string
        {
            error_msg.text = "Please use a stronger password, include lowercase, uppercase, and numbers";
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
                error_msg.text = "Please enter a valid email";
                break;
            case AuthError.MissingPassword:
                error_msg.text = "Please enter a valid password";
                break;
            case AuthError.WrongPassword:
                error_msg.text = "Password is incorrect";
                break;
            case AuthError.InvalidEmail:
                error_msg.text = "Please enter a valid email";
                break;
            case AuthError.EmailAlreadyInUse:
                error_msg.text = "This email is already in use";
                break;
            default:
                error_msg.text = "Undefined Error";
                Debug.Log(errorCode);
                break;
        }
    }

    public void SignUp()
    {
        email = emailField.text;
        password = passwordField.text;

        if (ValidateSignIn(email, password))
        {
            FirebaseAuth
                .DefaultInstance
                .CreateUserWithEmailAndPasswordAsync(email, password)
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
                        string UID = authResult.User.UserId;

                        // enable other part of user setup (set username)
                        usernameSetupPanel.SetActive(true);
                        signupPanel.SetActive(false);

                        // reset error msg
                        error_msg.text = "";
                        
                     }
                 });
        }
    }

    public void SetUsername()
    {
        username = usernameField.text;

        if (username.Length < 8 || username.Length > 20)
        {
            error_msg.text = "Please create a username between 8 to 20 characters.";
        } else
        {
            // can pass to next section. this part is p simple

            usernameSetupPanel.SetActive(false);
            dobSetupPanel.SetActive(true);
        }
    }

    public void SetDOB() // 3 dropdowns for now. might set up as a calendar datepicker, who knows
    {
        Debug.Log("calendar ja");
    }

    public void determineZodiac() // base of https://time.now/tool/gregorian-lunar-calendar-converter/; offset (which is 35) is an approx and will have edge cases (also the offseting is way easier in js omg)
    {
        string[] zodiacs = {"Monkey", "Rooster", "Dog", "Pig", "Rat", "Ox", "Tiger", "Rabbit", "Dragon", "Snake", "Horse", "Goat"};
        

        dateOfBirth = dateOfBirth.Subtract(TimeSpan.FromDays(35));
        int lunarYear = dateOfBirth.Year;
        
        zodiac = zodiacs[lunarYear % 12]; // i believe in my hear this works


    }

    void Start()
    {

        // im sorry i gpt'ed the regex pattern i just dont feel like figuring out regex rn 
        // https://chatgpt.com/share/6b10367c-1f08-83ec-8e99-c63ade4628d8
        // essentially, check for presence of lowercase, uppercase, and numerics together in one string (hopefully i dont need to validate for injections or something idk how firebase deals with this) 
        regexPattern = @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d).+$";
        validatePasswordInputStrength = new Regex(regexPattern);
        
        // set vis of screens
        signupPanel.SetActive(true);
        usernameSetupPanel.SetActive(false);
        dobSetupPanel.SetActive(false);
        
        // reset error msg (in case but shouldnt need lah)
        error_msg.text = "";

    }
}
