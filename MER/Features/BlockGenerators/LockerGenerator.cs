using Interactables.Interobjects.DoorUtils;
using InventorySystem.Items.Pickups;
using LabApi.Features.Wrappers;
using MapGeneration;
using MapGeneration.Distributors;
using MEC;
using MER.Features.Extensions.ObjectTypeExtensions;
using MER.Features.Interfaces;
using Mirror;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using MER.Features.Enums;
using MER.Features.Extensions;
using MER.Features.Objects;
using MER.Features.Serializable.Lockers;
using MER.Features.Serializable.Schematics;
using UnityEngine;
using LabApiLocker = LabApi.Features.Wrappers.Locker;
using LabApiLockerChamber = LabApi.Features.Wrappers.LockerChamber;
using Locker = MapGeneration.Distributors.Locker;
using InventorySystem.Items;
namespace MER.Features.BlockGenerators
{
    public class SerializableLockerChamber
    {
        public List<ItemType> AcceptableItems { get; set; } = new();

        public bool IsOpen { get; set; }

        public DoorPermissionFlags RequiredPermissions { get; set; }
    }

    public class LockerGenerator : ISchematicBlockGenerator
    {
        public BlockType TargetBlock => BlockType.Locker;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            Room? room = Room.GetRoomAtPosition(schematicObject.Position) ?? Room.Get(FacilityZone.Surface).First();

            LockerType lockerType = (LockerType)Convert.ToInt32(Properties["LockerType"]);
            Locker locker = UnityEngine.Object.Instantiate(lockerType.GetLockerPrefab());

            List<SerializableLockerLoot> lootList = ReadList<SerializableLockerLoot>(Properties, "Loot");
            List<SerializableLockerChamber> chamberList = ReadList<SerializableLockerChamber>(Properties, "Chambers");

            Vector3 position = room != null ? room.GetAbsolutePosition(data.Position) : data.Position;
            Quaternion rotation = room != null ? room.GetAbsoluteRotation(data.Rotation) : Quaternion.Euler(data.Rotation);

            locker.transform.SetPositionAndRotation(position, rotation);
            locker.transform.localScale = data.Scale;
            /*
            if (locker.TryGetComponent(out StructurePositionSync structurePositionSync))
            {
                structurePositionSync.Network_position = locker.transform.position;
                structurePositionSync.Network_rotationY = (sbyte)Mathf.RoundToInt(locker.transform.rotation.eulerAngles.y / 5.625f);
            }
            */
            LabApiLocker labApiLocker = LabApiLocker.Get(locker);

            labApiLocker.ClearLockerLoot();
            foreach (SerializableLockerLoot loot in lootList)
            {
                labApiLocker.AddLockerLoot(loot.TargetItem, loot.RemainingUses, loot.ProbabilityPoints, loot.MinPerChamber, loot.MaxPerChamber);
            }

            labApiLocker.ClearAllChambers();

            int chamberIndex = 0;
            foreach (LabApiLockerChamber chamber in labApiLocker.Chambers)
            {
                if (chamberIndex >= chamberList.Count)
                    break;

                SerializableLockerChamber source = chamberList[chamberIndex];
                chamber.AcceptableItems = source.AcceptableItems?.ToArray() ?? Array.Empty<ItemType>();
                chamber.RequiredPermissions = source.RequiredPermissions;
                chamberIndex++;
            }

            NetworkServer.Spawn(locker.gameObject);

            Timing.CallDelayed(0.25f, () =>
            {
                if (locker == null)
                    return;

                foreach (ItemPickupBase itemPickupBase in locker.GetComponentsInChildren<ItemPickupBase>())
                {
                    if (itemPickupBase.TryGetComponent(out Rigidbody rigidbody))
                        rigidbody.isKinematic = false;
                }

                int index = 0;
                foreach (LabApiLockerChamber chamber in labApiLocker.Chambers)
                {
                    if (index >= chamberList.Count)
                        break;

                    chamber.IsOpen = chamberList[index].IsOpen;
                    index++;
                }
            });

            return locker.gameObject;
        }

        private static List<T> ReadList<T>(Dictionary<string, object> properties, string key)
        {
            if (!properties.TryGetValue(key, out object value) || value == null)
                return new List<T>();

            if (value is List<T> typedList)
                return typedList;

            List<T> result = new();

            // JArray でも List<object> でも、要素を1つずつ読む
            IEnumerable<object> items = value is JArray jArray
                ? jArray.Cast<object>()
                : value as IEnumerable<object>;

            if (items == null)
            {
                Logger.Warn($"[Locker] '{key}' has unsupported type: {value.GetType().FullName}");
                return result;
            }

            foreach (object element in items)
            {
                T item = element switch
                {
                    string s => JsonConvert.DeserializeObject<T>(s),
                    JToken token when token.Type == JTokenType.String => JsonConvert.DeserializeObject<T>(token.Value<string>()),
                    JToken token => token.ToObject<T>(),
                    null => default,
                    _ => JToken.FromObject(element).ToObject<T>(),
                };

                if (item != null)
                    result.Add(item);
            }

            return result;
        }
    }
}