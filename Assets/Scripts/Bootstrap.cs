using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private GridGenerator m_gridGenerator;
    [SerializeField] private GridView m_gridView;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_gridView.SetGrid(m_gridGenerator.GetGrid(), m_gridGenerator._offsetRows, m_gridGenerator._offsetCol);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
