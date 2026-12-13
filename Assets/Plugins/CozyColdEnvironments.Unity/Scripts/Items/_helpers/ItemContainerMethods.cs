using CommunityToolkit.Diagnostics;
using System;

#nullable enable
namespace CCEnvs.UnityX
{
    public static class ItemContainerMethods
    {
        public static int PutItem(int maxItemCount, int freeSpace, int count, Action<int> countSetter, int addCount)
        {
            Guard.IsNotNull(countSetter, nameof(countSetter));

            if (addCount <= 0)
                return 0;

            if (count >= maxItemCount || freeSpace <= 0 || maxItemCount <= 0)
                return addCount;

            int toPutCount = Math.Clamp(addCount, 0, freeSpace);
            countSetter(count + toPutCount);

            return addCount - toPutCount;
        }
    }
}
