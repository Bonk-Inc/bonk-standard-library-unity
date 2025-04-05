using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Bonk.StandardLibrary.Collections
{
    public static class ListExtensions
    {
        public static T GetRandom<T>(this IList<T> list)
        {
            if(list.Count == 0) 
                throw new System.Exception("Cannot get random element from empty list");
        
            var randomIndex = Random.Range(0, list.Count);
            return list[randomIndex];
        }
    
        public static bool UnorderedEqual<T>(this ICollection<T> a, ICollection<T> b)
        {
            if (a.Count != b.Count)
                return false;
        
            var d = new Dictionary<T, int>();
            foreach (var item in a)
            {
                if (d.TryGetValue(item, out var c))
                    d[item] = c + 1;
                else 
                    d.Add(item, 1);
            }

            foreach (var item in b)
            {
                if (!d.TryGetValue(item, out var c) || c == 0)
                    return false;

                d[item] = c - 1;
            }

            return d.Values.All(v => v == 0);
        }
    }
}
