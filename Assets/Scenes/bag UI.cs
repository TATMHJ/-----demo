using UnityEngine;

public class bagUI : MonoBehaviour
{
    [SerializeField] private GameObject bagPanel;
    [SerializeField] private GameObject bagItem;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bagPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OpenBag()
    {
        bagPanel.SetActive(true);
        
    }
}
