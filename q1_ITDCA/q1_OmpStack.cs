using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace q1_ITDCA
{
    public class q1_OmpStack <T>
    {
        T[] array;

        private int baseCapacity = 11;
        private int index = -1;
        int Count;

        public int size;


        public q1_OmpStack()
        {
            array = new T[baseCapacity];
        }
        private void Resize()
        {
            T[] newArray = new T[array.Length * 2];

            Array.Copy(array, newArray, array.Length);

            array = newArray;

            Console.WriteLine("Stack size doubled to " + array.Length);
        }
        public T Peek()
        {
            if (index == -1)
                throw new Exception("Stack is empty");
            else
                return array[index];
        }
        public T Pop()
        {
            if (index == -1)
                throw new Exception("Stack is empty");
            else
                return array[index--];
        }

        public void Push(T item)
        {
            array[++index] = item;
            Count = index + 1;

            if (Count == array.Length)
            {
                Resize();
            }
        }

        public Boolean IsEmpty()
        {
            return index == -1;
        }

        public int Size()
        {
            return index + 1;
        }
        
    }
}
