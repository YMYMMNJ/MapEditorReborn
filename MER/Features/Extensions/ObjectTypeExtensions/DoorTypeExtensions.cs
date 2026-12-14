using Interactables.Interobjects.DoorUtils;
using MER.Features.Enums;

namespace MER.Features.Extensions.ObjectTypeExtensions
{
    public static class DoorTypeExtensions
    {
        public static DoorVariant GetDoorPrefab(this DoorType doortype)
        {

            DoorVariant prefab = doortype switch
            {
                DoorType.Lcz => PrefabManager.DoorLcz,
                DoorType.Hcz => PrefabManager.DoorHcz,
                DoorType.Ez => PrefabManager.DoorEz,
                DoorType.Bulkdoor => PrefabManager.DoorHeavyBulk,
                DoorType.Gate => PrefabManager.DoorGate,
                _ => throw new InvalidOperationException(),
            };

            return prefab;
        }
    }
}
