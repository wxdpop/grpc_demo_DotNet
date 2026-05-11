using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Scout.Common
{
    public static class IEnumerableExtensions
    {
        public static void ForEach<TSource>(this IEnumerable<TSource> source, Action<TSource, int> doAction)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (doAction == null) throw new ArgumentNullException(nameof(doAction));

            ForEachInterator(source, doAction);
        }

        private static void ForEachInterator<TSource>(IEnumerable<TSource> source, Action<TSource, int> doAction)
        {
            int index = -1;
            foreach (var item in source)
            {
                index = checked(index + 1);
                doAction(item, index);
            }
        }

        public static TResult[] ToArray<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource,TResult> conveter)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (conveter == null) throw new ArgumentNullException(nameof(conveter));

            return ConvertInterator(source, conveter);
        }

        private static TResult[] ConvertInterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, TResult> conveter)
        {
            var sourceArray = source.ToArray();
            TResult[] results = new TResult[sourceArray.Length];

            ForEachInterator(source, (item, index) =>
            {
                results[index] = conveter(item);
            });

            return results;
        }
    }
}
