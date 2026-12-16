using UnityEngine;

namespace Stingraye.HOV.Core.ValueWrappers
{
    public abstract class BaseValueWrapper<T> : ScriptableObject
    {
        public T Value;
    }
}