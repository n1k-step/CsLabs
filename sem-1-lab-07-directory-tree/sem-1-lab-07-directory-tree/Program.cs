using System;
using System.IO;
using System.Collections.Generic;
namespace sem_1_lab_07_directory_tree
{
    public class Program
    {
        private static List<string> _result = new List<string>();

        // Current line in file
        private static int _lineIndex;

        // Current nesting level
        private static int _depth;

        // File content
        private static string[] _lines = null!;

        private static void Main()
        {
            _lines = File.ReadAllLines("tree.txt");

            _result.Add(_lines[0]);

            _lineIndex = 1;

            PrintTree();

            Console.WriteLine(string.Join(Environment.NewLine, _result));

            Console.ReadLine();
        }

        private static void PrintTree()
        {
            while (_lineIndex < _lines.Length)
            {
                var line = _lines[_lineIndex].Trim();

                if (line == "")
                {
                    _lineIndex++;
                    continue;
                }

                if (line == "END")
                {
                    _depth--;

                    _lineIndex++;

                    return;
                }

                if (line.StartsWith("BEGIN "))
                {
                    var name = line.Substring(6);

                    string branch = IsLastDirectory(_lineIndex) ? "└─" : "├─";

                    _result.Add(GetIndent() + branch + name);

                    _depth++;
                    _lineIndex++;

                    PrintTree();
                    continue;
                }

            }
        }

        public static string BuildTree(string[] lines)
        {
            _lines = lines;
            _lineIndex = 1;
            _depth = 0;
            _result = new List<string>();

            _result.Add(_lines[0]);

            PrintTree();

            return string.Join(Environment.NewLine, _result);
        }

        private static bool IsLastDirectory(int index)
        {
            int depth = 1;

            for (int i = index + 1; i < _lines.Length; i++)
            {
                string line = _lines[i].Trim();

                if (line.StartsWith("BEGIN "))
                    depth++;

                if (line == "END")
                {
                    depth--;

                    if (depth == 0)
                    {
                        for (int j = i + 1; j < _lines.Length; j++)
                        {
                            string nextLine = _lines[j].Trim();

                            if (nextLine != "")
                                return nextLine == "END";
                        }

                        return true;
                    }
                }
            }

            return true;
        }

        private static string GetIndent()
        {
            var result = "";

            for (var i = 0; i < _depth; i++)
            {
                result += "│ ";
            }

            return result;
        }
    }
}
