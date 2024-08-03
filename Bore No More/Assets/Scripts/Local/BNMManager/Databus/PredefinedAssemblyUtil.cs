using System;
using System.Collections.Generic;
using System.Reflection;

namespace DataBus
{
    public static class PredefinedAssemblyUtil
    {
        // Enum definiuj¹cy ró¿ne typy zestawów (assemblies) specyficzne dla Unity
        enum AssemblyType
        {
            AssemblyCSharp,               // G³ówny kod u¿ytkownika
            AssemblyCSharpEditor,         // Kod specyficzny dla edytora Unity
            AssemblyCSharpEditorFirstPass, // Pierwsza faza kompilacji kodu edytora
            AssemblyCSharpFirstPass       // Pierwsza faza kompilacji g³ównego kodu u¿ytkownika
        }

        // Mapuje nazwê zestawu (assembly) na odpowiadaj¹cy mu typ AssemblyType
        static AssemblyType? GetAssemblyType(string assemblyName)
        {
            return assemblyName switch
            {
                "Assembly-CSharp" => AssemblyType.AssemblyCSharp,
                "Assembly-CSharp-Editor" => AssemblyType.AssemblyCSharpEditor,
                "Assembly-CSharp-Editor-firstpass" => AssemblyType.AssemblyCSharpEditorFirstPass,
                "Assembly-CSharp-firstpass" => AssemblyType.AssemblyCSharpFirstPass,
                _ => null // Jeœli nazwa nie pasuje, zwracane jest null
            };
        }

        // Dodaje typy, które implementuj¹ dany interfejs, do listy wyników
        static void AddTypesFromAssembly(Type[] assemblyTypes, Type interfaceType, ICollection<Type> results)
        {
            if (assemblyTypes == null) return; // Jeœli nie ma typów, nic nie robimy
            for (int i = 0; i < assemblyTypes.Length; i++)
            {
                Type type = assemblyTypes[i];
                // Sprawdza, czy typ implementuje dany interfejs, ale nie jest nim samym
                if (type != interfaceType && interfaceType.IsAssignableFrom(type))
                {
                    results.Add(type); // Dodaje typ do wyników
                }
            }
        }

        // Zwraca listê typów, które implementuj¹ podany interfejs, z wszystkich zestawów
        public static List<Type> GetTypes(Type interfaceType)
        {
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies(); // Pobiera wszystkie zestawy w bie¿¹cej domenie aplikacji

            Dictionary<AssemblyType, Type[]> assemblyTypes = new Dictionary<AssemblyType, Type[]>();
            List<Type> types = new List<Type>();
            for (int i = 0; i < assemblies.Length; i++)
            {
                // Okreœla typ zestawu na podstawie jego nazwy
                AssemblyType? assemblyType = GetAssemblyType(assemblies[i].GetName().Name);
                if (assemblyType != null)
                {
                    assemblyTypes.Add((AssemblyType)assemblyType, assemblies[i].GetTypes()); // Dodaje typy do s³ownika na podstawie typu zestawu
                }
            }

            // Pobiera typy z AssemblyCSharp, które implementuj¹ interfejs, i dodaje je do wyników
            assemblyTypes.TryGetValue(AssemblyType.AssemblyCSharp, out var assemblyCSharpTypes);
            AddTypesFromAssembly(assemblyCSharpTypes, interfaceType, types);

            // Pobiera typy z AssemblyCSharpFirstPass, które implementuj¹ interfejs, i dodaje je do wyników
            assemblyTypes.TryGetValue(AssemblyType.AssemblyCSharpFirstPass, out var assemblyCSharpFirstPassTypes);
            AddTypesFromAssembly(assemblyCSharpFirstPassTypes, interfaceType, types);

            return types; // Zwraca listê znalezionych typów
        }
    }
}
