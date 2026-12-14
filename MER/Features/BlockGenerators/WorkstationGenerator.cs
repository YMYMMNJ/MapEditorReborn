using InventorySystem.Items.Firearms.Attachments;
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
    public class WorkstationGenerator : ISchematicBlockGenerator
    {
        public BlockType TargetBlock => BlockType.Workstation;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            WorkstationController workstation = GameObject.Instantiate(PrefabManager.Workstation);
            workstation.NetworkStatus = (byte)(Properties.TryGetValue("IsInteractable", out object isInteractable) && Convert.ToBoolean(isInteractable) ? 0 : 4);

            return workstation.gameObject;
        }
    }
}
