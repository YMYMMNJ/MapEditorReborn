using AdminToys;
using InventorySystem.Items;
using InventorySystem.Items.Firearms.Attachments;
using LabApi.Features.Wrappers;
using MER.Events.Handlers.Internal;
using MER.Features.BlockGenerators;
using MER.Features.Enums;
using MER.Features.Extensions;
using MER.Features.Interfaces;
using MER.Features.Objects;
using UnityEngine;
using LightSourceToy = AdminToys.LightSourceToy;
using PrimitiveObjectToy = AdminToys.PrimitiveObjectToy;
using TextToy = AdminToys.TextToy;
using WaypointToy = AdminToys.WaypointToy;

namespace MER.Features.Serializable.Schematics;

public class SchematicBlockData
{
	public virtual string Name { get; set; }

	public virtual int ObjectId { get; set; }

	public virtual int ParentId { get; set; }

	public virtual string AnimatorName { get; set; }

	public virtual Vector3 Position { get; set; }

	public virtual Vector3 Rotation { get; set; }

	public virtual Vector3 Scale { get; set; }

	public virtual BlockType BlockType { get; set; }

	public virtual Dictionary<string, object> Properties { get; set; }
    public Quaternion QuaternionRotation => Quaternion.Euler(Rotation);

    public static Dictionary<BlockType, ISchematicBlockGenerator> Generators = new()
    {
        [BlockType.Empty] = new EmptyGenerator(),
        [BlockType.Primitive] = new PrimitiveGenerator(),
        [BlockType.Light] = new LightGenerator(),
        [BlockType.Pickup] = new PickupGenerator(),
        [BlockType.Workstation] = new WorkstationGenerator(),
        [BlockType.Text] = new TextGenerator(),
        [BlockType.Interactable] = new InteractableGenerator(),
        [BlockType.Waypoint] = new WaypointGenerator(),
        [BlockType.Custom] = new CustomGenerator(),

        [BlockType.Door] = new DoorGenerator(),
        [BlockType.Camera] = new CameraGenerator(),
        [BlockType.Locker] = new LockerGenerator(),
        [BlockType.Clutter] = new ClutterGenerator(),
    };
    private static FallBackGenerator FallBack = new();

    public GameObject Create(SchematicObject schematicObject, Transform parentTransform)
    {
        int i = 0;

        try
        {
            i++;

            if (Properties == null)
            {
                Properties = new();

                return null;
            }

            if (Properties.TryGetValue("SpawnChance", out object val) && UnityEngine.Random.Range(0, 100) >= Convert.ToSingle(val))
            {
                return null;
            }
            i++;

            if (!Generators.TryGetValue(BlockType, out var generator))
            {
                Properties[FallBackGenerator.Id] = BlockType.ToString();
                generator = FallBack;
            }
            i++;

            var gameObject = generator.Create(schematicObject, parentTransform, this, Properties);
            if (gameObject == null)
                return null;
            i++;

            gameObject.name = Name;
            i++;

            var pos = Position;
            var rot = QuaternionRotation;
            i++;

            Transform transform = gameObject.transform;

            i++;
            if (generator is ICustomBlockCreator process)
            {
                gameObject = process.OnCreate(this, schematicObject, parentTransform, gameObject);
            }
            else
            {
                SetTransform(transform, parentTransform);
                SetPositionAndRotation(transform, pos, rot);
                SetScale(transform, Scale);
            }
            i++;

            if (gameObject.TryGetComponent(out AdminToyBase adminToyBase))
            {
                if (Properties != null && Properties.TryGetValue("Static", out object isStatic) && Convert.ToBoolean(isStatic))
                {
                    adminToyBase.NetworkIsStatic = true;
                }
                else
                {
                    adminToyBase.NetworkMovementSmoothing = 60;
                }
            }
            i++;
            return gameObject;

        }
        catch (Exception e)
        {
            Logger.Error(e);
            Logger.Error(i);
        }

        return null;
    }

    public void SetTransform(Transform transform, Transform parent)
    {
        transform.SetParent(parent);
    }
    public void SetPositionAndRotation(Transform transform, Vector3 pos, Quaternion rot)
    {
        transform.SetLocalPositionAndRotation(pos, rot);
    }
    public void SetScale(Transform transform, Vector3 scale)
    {

        transform.localScale = BlockType switch
        {
            BlockType.Empty when Scale == Vector3.zero => Vector3.one,
            _ => Scale
        };
    }
}
