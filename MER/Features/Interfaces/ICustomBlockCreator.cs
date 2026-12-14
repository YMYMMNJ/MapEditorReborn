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
    public interface ICustomBlockCreator
    {
        public GameObject OnCreate(SchematicBlockData data, SchematicObject schematicObject, Transform parentTransform, GameObject gameObject);
    }
}
