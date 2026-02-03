using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public void OnButtonPressed()
    {
        Debug.Log("Button was pressed!");
        SceneManager.LoadScene("SampleScene");
    }
}