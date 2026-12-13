using Nucleus.Managers.Rpc;
using Nucleus.Serializers;

namespace Nucleus.Integrations.Unity.KinematicCharacterController.Demo
{
    /// <summary>
    /// A client's request that a <see cref="NetworkPrefabLauncher"/> fire.
    /// </summary>
    [NetworkType]
    public struct LaunchRequestedRpc : IRpc
    {
    }
}
