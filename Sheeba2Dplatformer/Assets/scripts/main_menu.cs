using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class main_menu : MonoBehaviour
{
    [SerializeField] private string new_level;


   public void loadlevel()
    {
        SceneManager.LoadScene(new_level);
       
    }
    

    public void quit()
    {
        EditorApplication.ExitPlaymode();
    }
    
}
