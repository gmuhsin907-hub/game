using UnityEngine;

public class DetectorScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        
        if(other.CompareTag("dokunulabilir") == true)
        {
            Root root = other.GetComponent<Root>();

            if (root != null)
{
                root.Activate(transform.root.gameObject);

            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //Debug.Log($"Left detection area: {other.name}");
    }
}