
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;

// CLASS BORROWED FROM UDEMY COURSE 
// Adapted to work for the current project


namespace NerdMonkeysPrototype.Editor
{
    public class SceneNamesGenerator
    {


        private const string NameSpaceName = "NerdMonkeysPrototype.Generated";
        private const string GeneratedFolderPath = "__Scripts/Generated/";

        private const string SceneNamesClassName = "SceneNames";

        private const string DotCs = ".cs";
        private const string SceneNamesFileName = SceneNamesClassName + DotCs;

        private const string warningComment = "// This class is auto generated, do not modify!";

        private const string ConstantsComment = " // == constants == ";

        [MenuItem("PixelRPG/Generate Scene Names")]
        public static void GenerateSceneNames()
        {
            var folderPath = Path.Combine(Application.dataPath, GeneratedFolderPath);
            var filePath = Path.Combine(folderPath, SceneNamesFileName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            File.WriteAllText(filePath, BuildSceneNamesContent());
            AssetDatabase.Refresh();
        }


        private static string BuildSceneNamesContent()
        {
            var sb = new StringBuilder();

            sb.AppendLine(warningComment);

            sb.AppendLine($"namespace {NameSpaceName} {{");

            sb.AppendLine();

            sb.AppendLine($"\tpublic static class {SceneNamesClassName} {{");

            sb.AppendLine();

            sb.AppendLine("\t\t"+ConstantsComment);

            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                {
                    var sceneName = Path.GetFileNameWithoutExtension(scene.path);
                    var variableName = GetValidVariableName(sceneName);

                    var line = $"public const string {variableName}= \"{sceneName}\";";
                    Debug.LogWarning($"Adding Scene Name to SceneNames class = {sceneName}");
                    sb.AppendLine("\t\t"+line);
                }
            }
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }


        private static string GetValidVariableName(string name)
        {
            name = name.Replace(" ", "_");
            var firstChar = name[0];

            if (char.IsDigit(firstChar))
            {
                name = "_" + name;
            }
            return name;
        }
    }
}