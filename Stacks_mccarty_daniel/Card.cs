using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Stacks_mccarty_daniel
{
    internal class Card
    {
        //number

        public string Number { get; }


        //suit

        public string Suit { get; }

        public Card(string numParam, string suitParam) 
        {
            Number = numParam;
            Suit = suitParam;
        }

    }
}
