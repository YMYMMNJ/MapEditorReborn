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
    public class LightGenerator : ISchematicBlockGenerator
    {
        public BlockType TargetBlock => BlockType.Light;

        public GameObject Create(SchematicObject schematicObject, Transform parentTransform, SchematicBlockData data, Dictionary<string, object> Properties)
        {
            LightSourceToy light = GameObject.Instantiate(PrefabManager.LightSource);

            light.NetworkLightType = Properties.TryGetValue("LightType", out object lightType) ? (LightType)Convert.ToInt32(lightType) : LightType.Point;
            light.NetworkLightColor = Properties["Color"].ToString().GetColorFromString();
            light.NetworkLightIntensity = Convert.ToSingle(Properties["Intensity"]);
            light.NetworkLightRange = Convert.ToSingle(Properties["Range"]);

            if (Properties.TryGetValue("Shadows", out object shadows))
            {
                // Backward compatibility
                light.NetworkShadowType = Convert.ToBoolean(shadows) ? LightShadows.Soft : LightShadows.None;
            }
            else
            {
                light.NetworkShadowType = (LightShadows)Convert.ToInt32(Properties["ShadowType"]);
                light.NetworkLightShape = (LightShape)Convert.ToInt32(Properties["Shape"]);
                light.NetworkSpotAngle = Convert.ToSingle(Properties["SpotAngle"]);
                light.NetworkInnerSpotAngle = Convert.ToSingle(Properties["InnerSpotAngle"]);
                light.NetworkShadowStrength = Convert.ToSingle(Properties["ShadowStrength"]);
            }

            return light.gameObject;
        }
    }
}
