using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using TMPro;
using UnityEngine;

// both login and pw reset function
public class LogInOutHandler : MonoBehaviour
{

    public TMP_InputField emailField;
    public TMP_InputField passwordField;

    [SerializeField]
    private TMP_Text error_msg;

    [SerializeField]
    private GameObject pw_reset_text;

    private bool ValidateSignIn(string email, string password)
    {
        if (password.Length < 8)
        {
            error_msg.text = "Please enter a valid password (8 ir more characters)";
            return false;
        } else if (email.Length < 6 || !email.Contains("@") || !email.Contains(".")) // if too short or missing key characters
        {
            error_msg.text = "Please set a valid email";
            return false;
        } 

        // if miss all fail cases = not fail = true = valid
        return true;
    }

    public void LogIn()
    {
        string email = emailField.text;
        string password = passwordField.text;

        if (ValidateSignIn(email, password))
        {
            FirebaseAuth
                .DefaultInstance
                .SignInWithEmailAndPasswordAsync(email, password)
                .ContinueWithOnMainThread(task =>
                {
                    if (task.IsCanceled)
                    {
                        Debug.Log("login cancelled");;
                        error_msg.text = "Your log in failed. Please try again.";
                    } else if (task.IsFaulted)
                    {
                        FirebaseException firebaseException = task.Exception.GetBaseException() as FirebaseException;
                        AuthError errorCode = (AuthError)firebaseException.ErrorCode;
                        UserManager.Instance.setErrorMessage(errorCode, error_msg);

                    } else
                    {
                        AuthResult authResult = task.Result;

                        // get uid
                        string UID = authResult.User.UserId;
                        DatabaseReadWrite.Instance.GetUserDat(UID);

                        // could make the function an async bool, but i can also check if some variables are filled;
                        // edge case were user is authenticated, but no user dat exists (which is a case that shouldnt exist, but yea could happen lol)
                        // so if no user dat exists, we can just tell them to make a new account.
                        if (!(UserManager.Instance.zodiac == ""))
                        {
                            UIManager.Instance.SwitchScreens(4);
                        } else
                        {
                            error_msg.text = "Account does not exist. Please try another account or make a new one";
                            
                        }

                        emailField.text = "";
                        passwordField.text = "";

                    }
                });
        }
    }

    public void ResetPassword()
    {
        string email = emailField.text;

        if (email.Length < 6 || !email.Contains("@") || !email.Contains("."))
        {
            error_msg.text = "Please enter a valid email address";
        }

        FirebaseAuth
            .DefaultInstance
            .SendPasswordResetEmailAsync(email)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    FirebaseException firebaseException = task.Exception.GetBaseException() as FirebaseException;
                    AuthError errorCode = (AuthError)firebaseException.ErrorCode;
                    UserManager.Instance.setErrorMessage(errorCode, error_msg);
                } else if (task.IsCanceled)
                {
                    Debug.Log("reset failed");;
                    error_msg.text = "password resets are temporarily disabled.";
                } else
                {
                    UIManager.Instance.ResetPWSuccessNotif();
                }
                
            });
    }

    
    public void LogOut()
    {
        FirebaseAuth.DefaultInstance.SignOut();
        UIManager.Instance.SwitchScreens(0);
    }
    void Start()
    {
        error_msg.text = "";
        pw_reset_text.SetActive(false);
    }
}
