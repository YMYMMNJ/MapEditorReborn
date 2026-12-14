using LabApi.Features.Wrappers;
using MapGeneration;
using MER.Features.Enums;
using MER.Features.Extensions.ObjectTypeExtensions;
using MER.Features.Interfaces;
using MER.Features.Objects;
using MER.Features.Serializable.Schematics;
using UnityEngine;
using CameraType = MER.Features.Enums.CameraType;

namespace MER.Features.BlockGenerators
{
    public class CameraGenerator : ISchematicBlockGenerator
    {
        public BlockType TargetBlock => BlockType.Camera;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            var room = Room.GetRoomAtPosition(schematicObject.Position);

            CameraType camtype = (CameraType)Convert.ToInt32(Properties["CameraType"]);
            var cam = GameObject.Instantiate(camtype.GetCameraPrefab());
            cam.NetworkMovementSmoothing = 60;
            cam.NetworkRoom = room == null ? Room.Get(FacilityZone.Surface).First().Base : room.Base;

            if (Properties.TryGetValue("Label", out object val))
            {
                string label = Convert.ToString(val);
                cam.NetworkLabel = label;
            }

            return cam.gameObject;
        }
    }
}
