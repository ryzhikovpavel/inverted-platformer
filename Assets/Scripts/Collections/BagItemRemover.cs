using System;

namespace Framework.Collections
{
    public sealed class BagItemRemover : IDisposable
    {
        private IBag _collection;
        private object _item;

        public BagItemRemover(IBag collection, object item)
        {
            _collection = collection;
            _item = item;
        }

        public void Dispose()
        {
            _collection?.Remove(_item);
            _collection = null;
            _item = null;
        }
    }
}
