using UnityEngine;
using UnityEngine.Rendering;

public class LoveBar : MonoBehaviour
{
    SpriteRenderer _loveBarRenderer;
    [SerializeField] SpriteRenderer _redRenderer;
    [SerializeField] float _currentLoveLevel;
    void Start()
    {
        _loveBarRenderer = GetComponent<SpriteRenderer>();
        _loveBarRenderer.size = new Vector2 (1,0);
        _redRenderer.size= new Vector2(1, 0);
    }
    private void Update()
    {
        if (_loveBarRenderer.size.y >= _currentLoveLevel)
        {
            CancelInvoke("AddLoveAnim");
        }
        if (_redRenderer.size.y <= _currentLoveLevel)
        {
            CancelInvoke("RemoveLoveAnim");
        }
    }
    public void GainLove(float loveAmount)
    {
        // maks love er 1 så derfor skal loveAmount være et LILLE tal :)
        _currentLoveLevel = _loveBarRenderer.size.y + loveAmount;
        InvokeRepeating("AddLoveAnim", 0,0.01f);
    }
    private void AddLoveAnim()
    {
        _loveBarRenderer.size += new Vector2(0, 0.001f);
        _redRenderer.size += new Vector2(0, 0.001f);
        
    }
    public void RemoveLove(float loveAmount)
    {
        _currentLoveLevel = _loveBarRenderer.size.y - loveAmount;
        _loveBarRenderer.size = new Vector2 (1,_currentLoveLevel);
        InvokeRepeating("RemoveLoveAnim", 0.6f, 0.01f);
    }
    private void RemoveLoveAnim()
    {
        
        _redRenderer.size -= new Vector2(0, 0.001f);

    }
}
