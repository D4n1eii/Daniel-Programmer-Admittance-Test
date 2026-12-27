using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

public class LayerNamesGenerator : MonoBehaviour
{
    private const string NameSpaceName = "NerdMonkeysPrototype.Generated";
    private const string GeneratedFolderPath = "__Scripts/Generated/";

    private const string LayerNamesClassName = "LayerNames";

    private const string DotCs = ".cs";
    private const string LayerNamesFileName = LayerNamesClassName + DotCs;

    private const string warningComment = "// This class is auto generated, do not modify!";

    private const string ConstantsComment = " // == constants == ";

    [MenuItem("PixelRPG/Generate Layer Names")]
    public static void GenerateLayerNames()
    {
        var folderPath = Path.Combine(Application.dataPath, GeneratedFolderPath);
        var filePath = Path.Combine(folderPath, LayerNamesFileName);

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        File.WriteAllText(filePath, BuildLayersContent());
        AssetDatabase.Refresh();
    }


    private static string BuildLayersContent()
    {
        var sb = new StringBuilder();

        sb.AppendLine(warningComment);

        sb.AppendLine($"namespace {NameSpaceName} {{");

        sb.AppendLine();

        sb.AppendLine($"\tpublic static class {LayerNamesClassName} {{");

        sb.AppendLine();

        sb.AppendLine("\t\t" + ConstantsComment);

        foreach (var layer in new HashSet<string>(InternalEditorUtility.layers))
        {
            var variableName = GetValidVariableName(layer);

            var line = $"public const string {variableName} = \"{layer}\";";
            sb.AppendLine("\t\t" + line);
        }
        sb.AppendLine("\t}");
        sb.AppendLine("}");

        return sb.ToString();
    }


    private static string GetValidVariableName(string name)
    {
        name = name.Replace(" ", "_");

        if (string.IsNullOrEmpty(name))
            return name;

        if (char.IsDigit(name[0]))
            name = "_" + name;

        return name;
    }
}
