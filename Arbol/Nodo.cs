using System;

namespace Programa1_Arbol
{
    class Nodo
    {
        public int Dato;
        public Nodo Izquierdo;
        public Nodo Derecho;

        public Nodo(int dato)
        {
            Dato = dato;
            Izquierdo = null;
            Derecho = null;
        }
    }
}