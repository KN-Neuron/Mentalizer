using System;
using System.Collections.Generic;
using System.Reflection;

namespace Local.BNMManager.DataBus
{
    public static class PredefinedAssemblyUtil
    {
        // Enum definiuj�cy r�ne typy zestaw�w (assemblies) specyficzne dla Unity
        enum AssemblyType
        {
            AssemblyCSharp,               // G��wny kod u�ytkownika
            AssemblyCSharpEditor,         // Kod specyficzny dla edytora Unity
            AssemblyCSharpEditorFirstPass, // Pierwsza faza kompilacji kodu edytora
            AssemblyCSharpFirstPass,       // Pierwsza faza kompilacji g��wnego kodu u�ytkownika
            Assets,
            Editor
        }

        // Mapuje nazw� zestawu (assembly) na odpowiadaj�cy mu typ AssemblyType
        private static AssemblyType? GetAssemblyType(string assemblyName)
        {
            return assemblyName switch
            {
                "Assembly-CSharp" => AssemblyType.AssemblyCSharp,
                "Assembly-CSharp-Editor" => AssemblyType.AssemblyCSharpEditor,
                "Assembly-CSharp-Editor-firstpass" => AssemblyType.AssemblyCSharpEditorFirstPass,
                "Assembly-CSharp-firstpass" => AssemblyType.AssemblyCSharpFirstPass,
                "Assets" =>  AssemblyType.Assets,
                "Editor" => AssemblyType.Editor,
                _ => null // Je�li nazwa nie pasuje, zwracane jest null
            };
        }

        // Dodaje typy, kt�re implementuj� dany interfejs, do listy wynik�w
        private static void AddTypesFromAssembly(Type[] assemblyTypes, Type interfaceType, ICollection<Type> results)
        {
            if (assemblyTypes == null) return; // Je�li nie ma typ�w, nic nie robimy
            for (int i = 0; i < assemblyTypes.Length; i++)
            {
                Type type = assemblyTypes[i];
                // Sprawdza, czy typ implementuje dany interfejs, ale nie jest nim samym
                if (type != interfaceType && interfaceType.IsAssignableFrom(type))
                {
                    results.Add(type); // Dodaje typ do wynik�w
                }
            }
        }

        // Zwraca list� typ�w, kt�re implementuj� podany interfejs, z wszystkich zestaw�w
        public static List<Type> GetTypes(Type interfaceType)
        {
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies(); // Pobiera wszystkie zestawy w bie��cej domenie aplikacji

            Dictionary<AssemblyType, Type[]> assemblyTypes = new Dictionary<AssemblyType, Type[]>();
            List<Type> types = new List<Type>();
            for (int i = 0; i < assemblies.Length; i++)
            {
                // Okre�la typ zestawu na podstawie jego nazwy
                AssemblyType? assemblyType = GetAssemblyType(assemblies[i].GetName().Name);
                if (assemblyType != null)
                {
                    assemblyTypes.Add((AssemblyType)assemblyType, assemblies[i].GetTypes()); // Dodaje typy do s�ownika na podstawie typu zestawu
                }
            }

            // Pobiera typy z AssemblyCSharp, kt�re implementuj� interfejs, i dodaje je do wynik�w
            assemblyTypes.TryGetValue(AssemblyType.AssemblyCSharp, out var assemblyCSharpTypes);
            AddTypesFromAssembly(assemblyCSharpTypes, interfaceType, types);

            // Pobiera typy z AssemblyCSharpFirstPass, kt�re implementuj� interfejs, i dodaje je do wynik�w
            assemblyTypes.TryGetValue(AssemblyType.AssemblyCSharpFirstPass, out var assemblyCSharpFirstPassTypes);
            AddTypesFromAssembly(assemblyCSharpFirstPassTypes, interfaceType, types);

            assemblyTypes.TryGetValue(AssemblyType.Assets, out var assemblyAssetsTypes);
            AddTypesFromAssembly(assemblyAssetsTypes, interfaceType, types);

            assemblyTypes.TryGetValue(AssemblyType.Editor, out var assemblyEditorTypes);
            AddTypesFromAssembly(assemblyEditorTypes, interfaceType, types);

            return types; // Zwraca list� znalezionych typ�w
        }
    }
}
