using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework
{
    public interface IDisposableCollection
    {
        public void Add(IDisposable disposable);
    }

    public static class DisposableCollectionExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddTo(this IDisposable disposable, ICollection<IDisposable> collection)
        {
            collection.Add(disposable);
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddTo(this IDisposable disposable, IDisposableCollection collection)
        {
            collection.Add(disposable);
        }
    }
}