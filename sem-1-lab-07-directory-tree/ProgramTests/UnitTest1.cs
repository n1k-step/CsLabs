using Microsoft.VisualStudio.TestPlatform.TestHost;
using NUnit.Framework;
using sem_1_lab_07_directory_tree;

namespace ProgramTests;

public class TreeBuilderTests
{
    [Test]
    public void BuildTree_PreservesNesting()
    {
        string[] lines =
        {
            "A",
            "",
            "BEGIN B",
            "BEGIN C",
            "END",
            "",
            "BEGIN D",
            "END",
            "END",
            "",
            "BEGIN E",
            "END"
        };

        string expected =
            "A" + System.Environment.NewLine +
            "├─B" + System.Environment.NewLine +
            "│ ├─C" + System.Environment.NewLine +
            "│ └─D" + System.Environment.NewLine +
            "└─E";

        var tree = sem_1_lab_07_directory_tree.Program.BuildTree(lines);

        Assert.That(tree, Is.EqualTo(expected));
    }
}