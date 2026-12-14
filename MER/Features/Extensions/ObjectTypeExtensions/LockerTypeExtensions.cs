using Interactables.Interobjects.DoorUtils;
using MapGeneration.Distributors;
using MER.Features.Enums;

namespace MER.Features.Extensions.ObjectTypeExtensions
{
    public static class LockerTypeExtensions
    {
        public static Locker GetLockerPrefab(this LockerType doortype)
        {

            Locker prefab = doortype switch
            {
                LockerType.PedestalScp500 => PrefabManager.PedestalScp500,
                LockerType.LargeGun => PrefabManager.LockerLargeGun,
                LockerType.RifleRack => PrefabManager.LockerRifleRack,
                LockerType.Misc => PrefabManager.LockerMisc,
                LockerType.Medkit => PrefabManager.LockerRegularMedkit,
                LockerType.Adrenaline => PrefabManager.LockerAdrenalineMedkit,
                LockerType.PedestalScp018 => PrefabManager.PedestalScp018,
                LockerType.PedestalScp207 => PrefabManager.PedstalScp207,
                LockerType.PedestalScp244 => PrefabManager.PedestalScp244,
                LockerType.PedestalScp268 => PrefabManager.PedestalScp268,
                LockerType.PedestalScp1853 => PrefabManager.PedstalScp1853,
                LockerType.PedestalScp2176 => PrefabManager.PedestalScp2176,
                LockerType.PedestalScp1576 => PrefabManager.PedestalScp1576,
                LockerType.PedestalAntiScp207 => PrefabManager.PedestalAntiScp207,
                LockerType.PedestalScp1344 => PrefabManager.PedestalScp1344,
                LockerType.ExperimentalWeapon => PrefabManager.LockerExperimentalWeapon,
                _ => throw new InvalidOperationException(),
            };

            return prefab;
        }
    }
}
