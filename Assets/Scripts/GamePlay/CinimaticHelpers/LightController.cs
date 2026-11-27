using Stay_Home;
using UnityEngine;

public class LightController : MonoBehaviour
{
    public FlickerLight[] lights;


    public void TurnONFlikering()
    {
        foreach (var light in lights)
        {
            light.enabled = true;
            light.Active = true;
        }
    }
    public void TurnOFFlikering()
    {
        foreach (var light in lights){

            light.Active = false;
            light.enabled = true; 
        }
    }
}
