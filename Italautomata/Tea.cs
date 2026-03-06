using System;
using System.Collections.Generic;
using System.Text;

namespace Italautomata
{
    internal class Tea : Forroital
    {
        private bool citrommal;
        //base(nev,ar,cukor): meghívom az ősosztály konstruktorát, és átadom neki az adattagokat
        public Tea(string nev, int ar, int cukor, bool citrommal) : base(nev, ar, cukor)
        {
            this.citrommal = citrommal;
        }

        public bool Citrommal { get => citrommal; set => citrommal = value; }

        public override void Aremeles()
        {
            this.ar = (int)(this.ar + this.ar * 0.15);
        }
        public override string ToString()
        {
            return base.ToString() + (this.citrommal?" citrommal":" citrom nélkül");
        }
    }
}
