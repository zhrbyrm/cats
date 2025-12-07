using Unity.Netcode;
using Unity.Netcode.Components;

public class ClientNetworkTransform : NetworkTransform
{
    // Bu override ile authority server yerine owner olur
    protected override bool OnIsServerAuthoritative()
    {
        return false;
    }
}
