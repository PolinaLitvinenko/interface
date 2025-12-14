using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal interface IStackable
    {
        int Count 
        { 
            get;
            set;
        }
        void AddOne();
        void RemoveOne();

    }
}
