using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PowerPlant {
    public class SpeedDisplay : MonoBehaviour
    {
        public Text text;
        public new Rigidbody rigidbody;
        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            text.text = Mathf.Round(rigidbody.velocity.magnitude).ToString() + " m/s";
        }
    }
}