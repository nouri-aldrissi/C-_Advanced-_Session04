using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class CarEqualityComaprer : IEqualityComparer<Car>
    {
        public bool Equals(Car? x, Car? y)
        {
            if(x == null || y == null) return false;
            return x.Code == y.Code && x.Model == y.Model;


        }

        public int GetHashCode([DisallowNull] Car obj)
        {
            return  HashCode.Combine(obj.Code, obj.Model);
           
        }
    }
}
