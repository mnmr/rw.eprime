using System.Collections.Generic;

namespace WorkRoles.Core
{
    /// Roles offered for a multi-selection of colonists.
    public static class SharedRecommendations
    {
        /// Appends to `into` every role id present in all `recommended` lists
        /// and absent from at least one `held` list, in the first colonist's
        /// recommended order. The two lists are parallel, one entry per colonist.
        public static void Collect(IReadOnlyList<IReadOnlyList<int>> recommended,
            IReadOnlyList<IReadOnlyList<int>> held, List<int> into)
        {
            if (recommended.Count == 0) return;
            IReadOnlyList<int> first = recommended[0];
            for (int i = 0; i < first.Count; i++)
            {
                int roleId = first[i];
                bool everywhere = true;
                bool missing = false;
                for (int colonist = 0; colonist < recommended.Count && everywhere; colonist++)
                {
                    everywhere = Contains(recommended[colonist], roleId);
                    missing |= !Contains(held[colonist], roleId);
                }
                if (everywhere && missing) into.Add(roleId);
            }
        }

        private static bool Contains(IReadOnlyList<int> list, int value)
        {
            for (int i = 0; i < list.Count; i++)
                if (list[i] == value) return true;
            return false;
        }
    }
}
