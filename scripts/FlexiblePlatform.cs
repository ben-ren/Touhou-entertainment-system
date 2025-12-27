using Godot;
using System.Collections.Generic;

public partial class FlexiblePlatform : Node2D
{
	[Export] float platformLength = 500f;
	[Export] float segmentSpacing = 20f;
	[Export] float segmentScale = 0.1f;
	[Export] CompressedTexture2D image;
	[Export] bool freezeEndNodes;
	private readonly List<RigidBody2D> _segments = [];


	public override void _Ready()
	{
		GeneratePlatform();
	}

	public void GeneratePlatform()
	{
		int segmentCount = Mathf.RoundToInt(platformLength / segmentSpacing);

		for (int i=0; i < segmentCount; i++)
		{
			CreateRigidSegment(i);

			if (i > 0)
			{
				CreateSegmentJoint(i-1, i);
			}
		}

		if (freezeEndNodes)
		{
			_segments[0].Freeze = true;
			_segments[segmentCount-1].Freeze = true;
		}
	}

	public void CreateRigidSegment(int i)
	{
		//create RigidBody2D as Child of platform/root
		RigidBody2D body = new()
        {
			Name = $"Segment_{i}",
			GravityScale = 1f,
			Position = new Vector2(i * segmentSpacing, 0),
			Freeze = false
			
		};
		body.LockRotation = true;

		AddChild(body);
		_segments.Add(body);

		//create CollisionShape2D as child of RigidBody2D
		CollisionShape2D col = new()
		{
			Shape = new RectangleShape2D()
		};

		body.AddChild(col);

		//create Sprite2D as child of CollisionShape2D

		Sprite2D sprite = new()
		{
			Texture = image,
			Scale = new Vector2(segmentScale, segmentScale)
		};

		col.AddChild(sprite);
	}

	void CreateSegmentJoint(int indexA, int indexB)
	{
		RigidBody2D nodeA = _segments[indexA];
		RigidBody2D rootNode = _segments[0];
		RigidBody2D nodeB = _segments[indexB];

		//use groovejoint to lock segment position range while enabling free movement vertically
		GrooveJoint2D joint = new()
		{
			Name = $"grooveJoint_{indexB}",
			Position = new Vector2(nodeB.Position.X, -segmentSpacing),
			DisableCollision = false,
			Length = segmentSpacing,
			InitialOffset = segmentSpacing,
			NodeA = rootNode.GetPath(),
			NodeB = nodeB.GetPath(),
		};

		AddChild(joint);

		//Use pin joints to connect all segments together like a rope
		PinJoint2D pin = new()	
		{
			NodeA = nodeA.GetPath(),
			NodeB = nodeB.GetPath(),
			Position = nodeA.Position + new Vector2(segmentSpacing / 2f, 0),
			Softness = 5f
		};

		AddChild(pin);
	}
}
