using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generic
{
    internal class DataList<T> where T: BaseEntity
    {
        private  T[] _arr = [];
        public void Add(T data)
        {
            Array.Resize(ref _arr, _arr.Length + 1);
            _arr[_arr.Length - 1] = data;
        }

        public T GetById(int id)
        {
            return _arr.FirstOrDefault(m => m.Id == id);
        }

        public void Delete(int id)
        {
            _arr=_arr.Where(m => m.Id != id).ToArray();
        }

        public T[] GetAll()
        {
            return _arr;
        }
    }
}



    


    

