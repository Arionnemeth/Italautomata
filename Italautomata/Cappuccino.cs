using System;
using System.Collections.Generic;
using System.Text;

namespace Italautomata
{
    internal class Cappuccino : Kave
    {
        private bool tejszinhab;

        public Cappuccino(string nev, int ar, int cukor, string tej, bool tejszinhab) : base(nev, ar, cukor, tej) // kávé konstruktorát hívja
        {
            this.tejszinhab = tejszinhab;
        }

        public bool Tejszinhab { get => tejszinhab; set => tejszinhab = value; }

        public override string ToString()
        {
            return base.ToString() + (this.tejszinhab? " tejszínhabbal, színes cukorszórással": " tejszínhab nélül");
        }
    }
}
