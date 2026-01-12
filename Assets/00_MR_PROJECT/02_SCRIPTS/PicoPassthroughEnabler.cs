using UnityEngine;


public class PicoPassthroughEnabler : MonoBehaviour
{
//    [Header("Enable passthrough on startup")]
//    public bool enableOnStart = true;

//    private void Awake()
//    {
//        TrySetPassthrough(enableOnStart);
//    }

//    private void OnApplicationPause(bool pause)
//    {
//        // Según la doc de PICO: al pausar se deshabilita passthrough,
//        // y conviene re-habilitar al volver.
//        if (pause)
//            TrySetPassthrough(false);
//        else
//            TrySetPassthrough(true);
//    }

//    private void TrySetPassthrough(bool enabled)
//    {
//#if UNITY_ANDROID && !UNITY_EDITOR
//        try
//        {
//            // Método documentado
//            PassthroughFeature.EnableSeeThroughManual(enabled);
//        }
//        catch (System.Exception e)
//        {
//            Debug.LogError($"[PICO] Failed to set passthrough={enabled}. Exception: {e}");
//        }
//#else
//        Debug.Log($"[PICO] Passthrough request (enabled={enabled}) ignored in Editor/non-Android.");
//#endif
//    }
}
