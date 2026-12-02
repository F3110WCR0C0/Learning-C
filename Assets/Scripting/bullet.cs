using UnityEngine;
public class bullet : MonoBehaviour
{
    public float OnscreenDelay = 3f;
    
    void Start()
    {
        Destroy(this.gameObject, OnscreenDelay);
    }

}
