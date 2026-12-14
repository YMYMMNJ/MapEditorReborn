using AdminToys;
using MER.Features.Interfaces;
using MER.Features.Enums;
using MER.Features.Objects;
using MER.Features.Serializable.Schematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MER.Features.BlockGenerators
{
    public class FallBackGenerator : ISchematicBlockGenerator
    {
        public const string Id = "fallback";
        public BlockType TargetBlock => BlockType.Primitive;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            string blocktype = Properties[Id] as string ?? "[コレが表示されているという事は何かがおかしいという事]";
            Logger.Warn($"{blocktype} is not yet implemented. Object will be an empty GameObject instead.");

            PrimitiveObjectToy primitive = GameObject.Instantiate(PrefabManager.PrimitiveObject);
            primitive.NetworkPrimitiveFlags = PrimitiveFlags.None;

            return primitive.gameObject;
        }
    }
}
