using AdminToys;
using MER.Features.Interfaces;
using MER.Commands.Modifying.Scale;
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
    public class WaypointGenerator : ISchematicBlockGenerator, ICustomBlockCreator
    {
        public BlockType TargetBlock => BlockType.Waypoint;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            WaypointToy waypoint = GameObject.Instantiate(PrefabManager.Waypoint);
            waypoint.NetworkPriority = byte.MaxValue;

            return waypoint.gameObject;
        }

        public GameObject OnCreate(SchematicBlockData data, SchematicObject schematicObject, Transform parentTransform, GameObject gameObject)
        {
            data.SetTransform(gameObject.transform, parentTransform);
            data.SetPositionAndRotation(gameObject.transform, data.Position, data.QuaternionRotation);
            gameObject.GetComponent<WaypointToy>().NetworkBoundsSize = data.Scale;
            return gameObject;
        }
    }
}
