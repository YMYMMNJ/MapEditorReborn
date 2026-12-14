using Interactables.Interobjects.DoorUtils;
using LabApi.Features.Wrappers;
using MapGeneration;
using MER.Features.Extensions.ObjectTypeExtensions;
using MER.Features.Interfaces;
using Mirror;
using MER.Commands.Modifying.Rotation;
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
    public class DoorGenerator : ISchematicBlockGenerator, ICustomBlockCreator
    {
        public BlockType TargetBlock => BlockType.Door;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            DoorType doortype = (DoorType)Convert.ToInt32(Properties["DoorType"]);

            var door = GameObject.Instantiate(doortype.GetDoorPrefab());

            if (door.TryGetComponent(out DoorRandomInitialStateExtension doorRandomInitialStateExtension))
                GameObject.Destroy(doorRandomInitialStateExtension);

            SetupDoor();

            return door.gameObject;

            void SetupDoor()
            {
                bool reqAll = Convert.ToBoolean(Properties["RequireAll"]);
                var perm = (DoorPermissionFlags)Convert.ToInt16(Properties["RequiredPermissions"]);
                bool IsOpen = Convert.ToBoolean(Properties["IsOpen"]);
                bool IsLocked = Convert.ToBoolean(Properties["IsLocked"]);

                door.NetworkTargetState = IsOpen;
                door.ServerChangeLock(DoorLockReason.SpecialDoorFeature, IsLocked);
                door.RequiredPermissions = new DoorPermissionsPolicy(perm, reqAll);
            }
        }

        public GameObject OnCreate(SchematicBlockData data, SchematicObject schematicObject, Transform parentTransform, GameObject gameObject)
        {
            //なぜ正しい部屋に沸かせるためにこんな回りくどいことをしなければならないのか。

            NetworkServer.UnSpawn(gameObject);
            Room? room = Room.GetRoomAtPosition(schematicObject.Position) ?? Room.Get(FacilityZone.Surface).First();

            var door = gameObject.GetComponent<DoorVariant>();
            door.Rooms = [room?.Base];


            data.SetTransform(gameObject.transform, parentTransform);
            data.SetPositionAndRotation(gameObject.transform, data.Position, data.QuaternionRotation);
            data.SetScale(gameObject.transform, data.Scale);

            data.SetTransform(gameObject.transform, null);

            NetworkServer.Spawn(gameObject);

            return gameObject;
        }
    }
}
