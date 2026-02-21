using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    Rigidbody rb;
   
    void Start(){
        rb = GetComponent<Rigidbody>();
    }
    
    
    void OnCollisionEnter(Collision col){
        if(col.gameObject.tag == "good"){
            print("хороший");
            rb.AddForce(200f, 0 , 0);
        }
        if(col.gameObject.tag == "bad"){
            print("плохой");
            Destroy(col.gameObject);
        }
    }
}
