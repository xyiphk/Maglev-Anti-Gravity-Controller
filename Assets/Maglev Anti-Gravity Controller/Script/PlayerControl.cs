using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PowerPlant {
    public class PlayerControl : MonoBehaviour
    {
        public MaglevAntiGravityController MAGC;
        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            MAGC.SetVertical(Input.GetAxis("Vertical"));
            MAGC.SetHorizontal(Input.GetAxis("Horizontal"));
            MAGC.SetRotational(Input.GetAxis("Rotational"));
        }
    }
}