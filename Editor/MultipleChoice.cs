using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bonk.StandardLibrary.Editor
{
    [AttributeUsage (AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
    public class MultipleChoice : PropertyAttribute
    {
        public readonly List<string> choices; 

        public MultipleChoice(params string[] choices)
        {
            this.choices = new List<string>(choices);
        }
    }
}
