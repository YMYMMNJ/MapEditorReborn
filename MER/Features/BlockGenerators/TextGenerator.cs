using AdminToys;
using MER.Features.Interfaces;
using MER.Features.Enums;
using MER.Features.Extensions;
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
    public class TextGenerator : ISchematicBlockGenerator
    {
        public BlockType TargetBlock => BlockType.Text;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            TextToy text = GameObject.Instantiate(PrefabManager.Text);

            text.TextFormat = Convert.ToString(Properties["Text"]);
            text.DisplaySize = Properties["DisplaySize"].ToVector2() * 20f;

            return text.gameObject;
        }

    }
}
