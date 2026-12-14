using AdminToys;
using LabApi.Features.Wrappers;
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
using Primitive = LabApi.Features.Wrappers.PrimitiveObjectToy;
using PrimitiveObjectToy = AdminToys.PrimitiveObjectToy;

namespace MER.Features.BlockGenerators
{
    public class EmptyGenerator : ISchematicBlockGenerator
    {
        public BlockType TargetBlock => BlockType.Empty;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            /*
            if (fallback)
                Logger.Warn($"{BlockType} is not yet implemented. Object will be an empty GameObject instead.");
            */
            PrimitiveObjectToy primitive = GameObject.Instantiate(PrefabManager.PrimitiveObject);
            primitive.NetworkPrimitiveType = PrimitiveToyType.Quad;
            primitive.NetworkPrimitiveFlags = PrimitiveFlags.None;

            return primitive.gameObject;
        }
    }
}
