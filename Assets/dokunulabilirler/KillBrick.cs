using UnityEngine;

public class KillBrick : Root
{
   
        public override void Activate(GameObject target)
    {
        target.transform.position =  new Vector3(10f, 0f, 5f);
        Debug.Log("I love unity");
    }
}
