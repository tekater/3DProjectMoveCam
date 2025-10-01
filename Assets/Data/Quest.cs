using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quest : MonoBehaviour
{
    private void OnTriggerStay(Collider collider)
    {
        if(collider.gameObject.TryGetComponent<Cube>(out Cube questItemCube))
        {
            if (questItemCube.isActivated)
            {
                questItemCube.transform.position = transform.position;
                questItemCube.transform.rotation = Quaternion.identity;
                Debug.Log("Quest start");
            }
        }
    }
}
