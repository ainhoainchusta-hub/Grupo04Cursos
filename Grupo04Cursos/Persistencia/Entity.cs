using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class Entity<T>
    {
        private T id;
        internal Entity(T id)
        {
            this.id = id;

        }

        internal T Id
        {
            get
            {
                return this.id;

            }

        }
    }
}