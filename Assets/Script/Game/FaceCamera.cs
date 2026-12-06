using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (this.enabled)
            FocusEffectUIToCamera();
    }

    public void FocusEffectUIToCamera()
    {
        transform.LookAt(transform.position + Camera.main.transform.forward);
    }
}
