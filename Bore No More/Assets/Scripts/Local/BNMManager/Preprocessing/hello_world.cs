using UnityEditor;
using UnityEditor.Scripting.Python;

public class MenuItem_Printhelloworld_Class
{
   [MenuItem("Python Scripts/Print hello world")]
   public static void Printhelloworld()
   {
       PythonRunner.RunFile("Assets/Scripts/Local/BNMManager/Preprocessing/hello_world.py");
       }
};
