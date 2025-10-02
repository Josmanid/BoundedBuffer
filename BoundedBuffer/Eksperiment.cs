using BoundedBuffer.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoundedBuffer
{
    public class Eksperiment
    {
        //public Queue<Item> Items {  get; set; }
        public BoundedBuffer<Item> Items { get; set; }
        private Object _lock = new Object();    
        Random _randomValue = new Random();
        /// <summary>
        /// laver et Item og lægger det i køen.
        /// </summary>
        public void Producer() {
            // 1. Create a random value for the new Item
            int value = _randomValue.Next(1,20);
            // 2. Create the Item
            Item items = new Item(value);
            // 3. Add the Item to the queue safely
            //lock (_lock)
            //{
            //    Items.Enqueue(items);
            //}
            Items.Insert(items);
            // 5. Sleep for a random interval (simulate random production time)
            Thread.Sleep(_randomValue.Next(20));
        }

        /// <summary>
        /// tager fra køen og printer.
        /// </summary>
        public void Consumer(object? id) {
            // Caster object-parameteren 'id' til int og bruger null-forgiving operatoren (!) 
            // for at undgå compiler-advarsler (vi ved, at 'id' aldrig er null i dette tilfælde).
            int consumerId = (int)id!;

            while (true)
            {
                //variable to store the item you take from the queue.
                //Item? item = null;
                //// Take an item from the queue safely
                //lock (_lock)
                //{
                //    if (Items.Count > 0) // if their is something in the list
                //    {
                //        item = Items.Dequeue();// remove the first item
                //    }
                //}
                //if (item != null)
                //{
                Item item = Items.Take(); 
                  Console.WriteLine($"Consumer {consumerId} Consumed: Id={item.Id}, Value={item.Value}");
                //}
                // Sleep for a random interval to simulate processing
                Thread.Sleep(_randomValue.Next(10));
            }


        }

        public void Start() {
            //opretter en kø(initialisér feltet)
            //Items = new Queue<Item>();
            //bufferen kan indeholde max 10 Items ad gangen.
            Items = new BoundedBuffer<Item> (10);

            // starter 4 producenter i hver sin tråd
            //Hvis producenterne er hurtigere → køen vokser uendeligt.
            // med buffer:
            //Hvis der startes 10 producers,
            //bliver producenterne ofte blokeret, fordi bufferen fyldes.
            for (int i=0; i<4; i++)
            {
                new Thread(Producer).Start();
            }


            //samt starter 2 konsumere i hver sin tråd. 
            //Hvis consumerne er hurtigere → køen står ofte tom, og de sidder bare og venter/spinner.
            // Med Buffer
            // Hvis der startes 10 consummer sidder de og venter, fordi bufferen er tom
            for (int i = 0; i < 2; i++)
            {
                new Thread(Consumer).Start(i+1);
            }

        }
        //Uden bounded buffer: køen kan vokse uendeligt,
        //eller consumers spinner forgæves.

        //Med bounded buffer: systemet regulerer sig selv med semaforerne.
        //Som sørger for, at ingen af trådene bare kan løbe derudad –
        //de bliver sat på pause, indtil betingelserne er opfyldt.


    }
}
