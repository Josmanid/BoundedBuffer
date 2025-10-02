using BoundedBuffer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoundedBuffer
{
    /// <summary>
    /// Der er meget ASS.af typen generiks så alle passer til den
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BoundedBuffer<T>
    {
        //Step 2: Lav fire instans felter  
        //Hver gang der laves et nyt BoundedBuffer-objekt,oprettes automatisk en ny tom kø.
        private Queue<Item> _buffer = new Queue<Item>(); 
        private Semaphore _empty; // Holder styr hvor mange pladser der er ledige
        private Semaphore _full;  // Holder styr på hvor mange pladser der fyldte
        private Object _lock = new Object(); // man kunne lave EnQueue istedet for at undgå Lock objekt

        //Gør den klar meget at initalisere
        public BoundedBuffer(int capacity) {
            // tom buffer → 0 items, så empty starter på 0
            _empty = new Semaphore(0,capacity);

            // fuld kapacitet ledig i starten
            _full = new Semaphore(capacity,capacity); 
            
        }
        public void Insert(Item item) {
            // vent hvis bufferen er fuld
            _full.WaitOne();
            lock (_lock)
            {
                _buffer.Enqueue(item);
            }
            // signalér til consumer
            // kunne optimeres med egen loop
            _empty.Release();
        }

        public Item Take() {
            // 1. Vent hvis bufferen er tom
            _empty.WaitOne();

            Item item;


            lock (_lock)
            {
                item = _buffer.Dequeue();
            }
            // 3. Signalér at der nu er en ledig plads
            _full.Release();
            return item;
            
        }




    }
}
