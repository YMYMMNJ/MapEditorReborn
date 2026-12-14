using MER.Features.Enums;
using MER.Features.Objects;
using MER.Features.Serializable.Schematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MER.Features.Interfaces
{
    public interface ISchematicBlockGenerator
    {
        public BlockType TargetBlock { get; }
        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties);
    }
}
