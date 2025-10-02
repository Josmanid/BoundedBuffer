using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoundedBuffer.Models
{
    public class Item
    {   
        public int Id { get; set; }
        public int Value { get; set; }
        private static int nextId = 0; //giver unikke Id’er på tværs af alle instanser.adgang til data storage

        public Item(int value) {
           Id = nextId++;
           Value = value;
        }


      
    }
}
