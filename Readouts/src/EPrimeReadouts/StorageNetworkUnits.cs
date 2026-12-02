using System;
using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using Verse;

namespace EPrimeReadouts
{
    /// Optional Storage Network (arimelon.storagenetwork) binding. Its storage
    /// units hold their contents unspawned and are neither slot groups nor
    /// haul sources, so the stock pass reads them through the mod's own map
    /// component. No maps or live collections are retained: the process-owned
    /// delegate depends only on the fixed loaded assemblies. Read only behind
    /// the count refresh gate.
    internal static class StorageNetworkUnits
    {
        private static bool resolved;
        private static Type? managerType;
        private static Func<MapComponent, IList>? unitsOf;

        /// The map's storage units (each an IThingHolder building), or null
        /// when the mod is absent or the map has no network manager. The list
        /// is the mod's live collection: read it immediately, never keep it.
        internal static IList? Of(Map map)
        {
            if (!resolved) Resolve();
            if (unitsOf == null) return null;
            try
            {
                MapComponent manager = map.GetComponent(managerType!);
                return manager == null ? null : unitsOf(manager);
            }
            catch (Exception exception)
            {
                Disable("unit lookup", exception);
                return null;
            }
        }

        private static void Resolve()
        {
            resolved = true;
            Type manager = GenTypes.GetTypeInAnyAssembly("StorageNetwork.NetManager");
            if (manager == null) return;
            try
            {
                PropertyInfo units = manager.GetProperty("AllUnits", BindingFlags.Instance | BindingFlags.Public)!;
                var component = Expression.Parameter(typeof(MapComponent), "component");
                unitsOf = Expression.Lambda<Func<MapComponent, IList>>(Expression.Convert(
                    Expression.Property(Expression.Convert(component, manager), units), typeof(IList)), component).Compile();
                managerType = manager;
            }
            catch (Exception exception) { Disable("API binding", exception); }
        }

        private static void Disable(string boundary, Exception exception)
        {
            unitsOf = null;
            managerType = null;
            Log.Warning("[EPrimeReadouts] Storage Network " + boundary + " failed; network contents are not counted: " + exception.Message);
        }
    }
}
