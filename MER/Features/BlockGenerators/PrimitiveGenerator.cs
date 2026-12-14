using AdminToys;
using MER.Features.Interfaces;
using MER.Commands.Modifying.Scale;
using MER.Features.Enums;
using MER.Features.Extensions;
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
    public class PrimitiveGenerator : ISchematicBlockGenerator
    {
        public BlockType TargetBlock => BlockType.Primitive;
        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            PrimitiveObjectToy primitive = GameObject.Instantiate(PrefabManager.PrimitiveObject);

            primitive.NetworkPrimitiveType = (PrimitiveToyType)Convert.ToInt32(Properties["PrimitiveType"]);
            primitive.NetworkMaterialColor = Properties["Color"].ToString().GetColorFromString();

            PrimitiveFlags primitiveFlags;
            if (Properties.TryGetValue("PrimitiveFlags", out object flags))
            {
                primitiveFlags = (PrimitiveFlags)Convert.ToByte(flags);
            }
            else
            {
                // Backward compatibility
                primitiveFlags = PrimitiveFlags.Visible;
                if (data.Scale.x >= 0f)
                    primitiveFlags |= PrimitiveFlags.Collidable;
            }

            primitive.NetworkPrimitiveFlags = primitiveFlags;

            return primitive.gameObject;
        }
    }
}
