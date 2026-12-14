using LabApi.Features.Wrappers;
using MapGeneration.RoomConnectors;
using MER.Features.Extensions.ObjectTypeExtensions;
using MER.Features.Interfaces;
using Mirror;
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
    public class ClutterGenerator : ISchematicBlockGenerator, ICustomBlockCreator
    {
        public BlockType TargetBlock => BlockType.Clutter;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            ClutterType cluttype = (ClutterType)Convert.ToInt32(Properties["ClutterType"]);
            var clutter = GameObject.Instantiate(cluttype.GetClutterPrefab());

            return clutter;
        }

        public GameObject OnCreate(SchematicBlockData data, SchematicObject schematicObject, Transform parentTransform, GameObject gameObject)
        {
            NetworkServer.UnSpawn(gameObject);
            Room? room = Room.GetRoomAtPosition(schematicObject.Position);

            data.SetTransform(gameObject.transform, parentTransform);
            data.SetPositionAndRotation(gameObject.transform, data.Position, data.QuaternionRotation);
            gameObject.transform.localPosition = data.Position;
            gameObject.transform.localRotation = data.QuaternionRotation;

            data.SetTransform(gameObject.transform, null);

            NetworkServer.Spawn(gameObject);

            return gameObject;
        }
    }
}
