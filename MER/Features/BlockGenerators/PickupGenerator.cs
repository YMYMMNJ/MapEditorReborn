using LabApi.Features.Wrappers;
using MER.Features.Interfaces;
using MER.Events.Handlers.Internal;
using MER.Features.Enums;
using MER.Features.Objects;
using MER.Features.Serializable.Schematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using InventorySystem.Items;

namespace MER.Features.BlockGenerators
{
    public class PickupGenerator : ISchematicBlockGenerator
    {
        public BlockType TargetBlock => BlockType.Pickup;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            if (Properties.TryGetValue("Chance", out object property) && UnityEngine.Random.Range(0, 101) > Convert.ToSingle(property))
                return new("Empty Pickup");

            Pickup pickup = Pickup.Create((ItemType)Convert.ToInt32(Properties["ItemType"]), Vector3.zero)!;
            if (Properties.ContainsKey("Locked"))
                PickupEventsHandler.ButtonPickups.Add(pickup.Serial, schematicObject);

            return pickup.GameObject;

        }
    }
}
