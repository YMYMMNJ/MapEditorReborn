
using UnityEngine;

namespace MER.Events.Arguments;

public class CustomObjectSpawnedEventArgs : EventArgs
{
	public CustomObjectSpawnedEventArgs(Vector3 pos, Quaternion rot, string name, string label)
	{
        GlobalPosition = pos;
        GlobalRotation = rot;
		Name = name;
        Label = label;
	}
	public Vector3 GlobalPosition { get; }
	public Quaternion GlobalRotation { get; }
	public string Name { get; }
	public string Label { get; }
}
