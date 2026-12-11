using System;
using System.Threading.Tasks;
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

    public async void LogIn()
    {
        string email = emailField.text;
        string password = passwordField.text;

        if (ValidateSignIn(email, password))
        {
            await FirebaseAuth
                .DefaultInstance
                .SignInWithEmailAndPasswordAsync(email, password)
                .ContinueWithOnMainThread(async task =>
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
                        Debug.LogError(firebaseException.ToString());   // full text incl. inner exceptions
                        var fe = firebaseException.GetBaseException() as Firebase.FirebaseException;
                        if (fe != null) Debug.LogError($"code={fe.ErrorCode} ({(AuthError)fe.ErrorCode}) msg={fe.Message}");

                    } else
                    {
                        AuthResult authResult = task.Result;

                        // get uid
                        // needs to be written like this so we only switch if there is user data.
                        UserManager.Instance.UID = authResult.User.UserId;
                        await DatabaseReadWrite.Instance.GetUserDat(UserManager.Instance.UID);

                        Debug.Log(UserManager.Instance.user);

                        // could make the function an async bool, but i can also check if some variables are filled;
                        // edge case were user is authenticated, but no user dat exists (which is a case that shouldnt exist, but yea could happen lol)
                        // so if no user dat exists, we can just tell them to make a new account.
                        if (!(UserManager.Instance.user == null))
                        {
                            UIManager.Instance.SwitchScreens(4);
                        } else
                        {
                            error_msg.text = "Account does not exist. Please try another account or make a new one";
                            
                        }

                        emailField.text = "";
                        passwordField.text = "";

                    }
                })
                .Unwrap(); // way the code is written nests a task in a task, await only waits for the outer task, using unwrap makes it wait for the entire thing to complete
                
        }
    }

    public void ResetPassword()
    {
        string email = emailField.text;

        if (email.Length < 6 || !email.Contains("@") || !email.Contains("."))
        {
            error_msg.text = "Please enter a valid email address";
        } else {error_msg.text = "";}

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
        UserManager.Instance.user = null;
        UserManager.Instance.username = "";
        UserManager.Instance.UID = "";
    }
    void Start()
    {
        error_msg.text = "";
    }
}
