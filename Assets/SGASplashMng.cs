using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SGASplashMng : MonoBehaviour
{
    [SerializeField] bool clearGuestData = false;

    void Awake()
    {
        if (clearGuestData)
        {
            ShefygUtils.ClearGuestInfo();
        }
    }
    

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
