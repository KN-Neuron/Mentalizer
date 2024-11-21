using System.Collections.Generic;

namespace Local.BNMManager.Device.Streamers.utils
{
    public class FreezableList<T>: List<T>
    {
        private List<T> _queue = new ();
        private bool _frozen = false;

        public List<T> GetQueue() => _queue;
        public void Freeze()
        {
            _frozen = true;
        }
        
        public new void Add(T item)
        {
            if (_frozen)
            {
                _queue.Add(item);
            }
            else
            {
                base.Add(item);
            }
        }
        
        public void Unfreeze()
        {
            _frozen = false;
            foreach (var item in _queue)
            {
                Add(item);
            }
            _queue.Clear();
        }
    }
}