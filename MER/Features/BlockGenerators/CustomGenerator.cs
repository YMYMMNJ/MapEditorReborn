using MER.Features.Interfaces;
using MER.Events.Handlers;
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
    public sealed class CustomGenerator : ISchematicBlockGenerator, ICustomBlockCreator
    {
        public BlockType TargetBlock => BlockType.Custom;
        private ISchematicBlockGenerator EmptyGenerator => SchematicBlockData.Generators[BlockType.Empty];
        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            return EmptyGenerator.Create(schematicObject, parentTransform, data, Properties);
        }

        public GameObject OnCreate(SchematicBlockData data, SchematicObject schematicObject, Transform parentTransform, GameObject gameObject)
        {
            data.SetTransform(gameObject.transform, parentTransform);
            data.SetPositionAndRotation(gameObject.transform, data.Position, data.QuaternionRotation);
            string label = Convert.ToString(data.Properties["ID"]);

            Schematic.OnCustomObjectSpawned(new(gameObject.transform.position, gameObject.transform.rotation, data.Name, label));

            return gameObject;
        }
    }
}
