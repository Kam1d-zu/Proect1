using Cysharp.Threading.Tasks;
using UnityEngine;

public class DropboxHelper : MonoBehaviour
{
    private async void Start()
    {
        await Func();
    }

    private async UniTask<float> Func()
    {
        await UniTask.Delay(1000);
        return 1;
    }
}
