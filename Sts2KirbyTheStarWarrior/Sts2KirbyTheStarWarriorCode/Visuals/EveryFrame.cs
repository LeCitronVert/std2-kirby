using Godot;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Runs an update every frame while a node is in the tree (without a custom node script).</summary>
public static class EveryFrame
{
    public static void While(Node node, Action update)
    {
        if (node.IsInsideTree()) Start();
        node.TreeEntered += Start;

        void Start()
        {
            var tree = node.GetTree();
            tree.ProcessFrame += Update;
            node.TreeExiting += Stop;

            void Stop()
            {
                tree.ProcessFrame -= Update;
                node.TreeExiting -= Stop;
            }
        }

        void Update()
        {
            if (GodotObject.IsInstanceValid(node) && node.IsInsideTree()) update();
        }
    }
}
