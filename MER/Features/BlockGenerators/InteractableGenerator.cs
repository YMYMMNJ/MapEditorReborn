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
    public class InteractableGenerator : ISchematicBlockGenerator
    {
        public BlockType TargetBlock => BlockType.Interactable;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            InvisibleInteractableToy interactable = GameObject.Instantiate(PrefabManager.Interactable);
            interactable.NetworkShape = (InvisibleInteractableToy.ColliderShape)Convert.ToInt32(Properties["Shape"]);
            interactable.NetworkInteractionDuration = Convert.ToSingle(Properties["InteractionDuration"]);
            interactable.NetworkIsLocked = Properties.TryGetValue("IsLocked", out object isLocked) && Convert.ToBoolean(isLocked);

            return interactable.gameObject;
        }
    }
}
