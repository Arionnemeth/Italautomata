using System;
using System.Collections.Generic;
using System.Text;

namespace Italautomata
{
    internal class Forroital
    {
        protected string nev;
        protected int ar; //nemcsak ebben az osztályban, hanem a leszármazott osztályban is elérhető
        protected int cukor;

        public Forroital(string nev, int ar, int cukor)
        {
            this.nev = nev;
            this.ar = ar;
            this.cukor = cukor;
        }

        public string Nev { get => nev; set => nev = value; }
        public int Ar { get => ar; set => ar = value; }
        public int Cukor { get => cukor; }

        public void Aremeles(int osszeg)
        {
            this.ar += osszeg;
        }

        public virtual void Aremeles()
        {
            this.ar = (int)(this.ar + this.ar * 0.1);
        }

        public override string ToString()
        {
            return $"{this.nev} {this.cukor} cukorral {this.ar}Ft";
        }
    }
}
