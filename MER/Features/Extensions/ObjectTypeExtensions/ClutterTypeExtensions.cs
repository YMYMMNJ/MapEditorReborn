using AdminToys;
using MapGeneration.RoomConnectors;
using MER.Features.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MER.Features.Extensions.ObjectTypeExtensions
{
    public static class ClutterTypeExtensions
    {
        public static GameObject GetClutterPrefab(this ClutterType clutterType)
        {
            GameObject prefab = clutterType switch
            {
                ClutterType.SimpleBoxes => PrefabManager.SimpleBoxes,
                ClutterType.PipesShort => PrefabManager.PipesShort,
                ClutterType.BoxesLadder => PrefabManager.BoxesLadder,
                ClutterType.TankSupportedShelf => PrefabManager.TankSupportedShelf,
                ClutterType.AngledFences => PrefabManager.AngledFences,
                ClutterType.HugeOrangePipes => PrefabManager.HugeOrangePipes,
                ClutterType.PipesLongOpen => PrefabManager.PipesLong,
                ClutterType.BrokenElectricalBox => PrefabManager.BrokenElectricalBox,
                _ => throw new InvalidOperationException(),
            };
            return prefab;
        }
    }
}
