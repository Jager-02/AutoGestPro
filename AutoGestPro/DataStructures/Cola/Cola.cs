using AutoGestPro.Models;
using System.Collections.Generic;
using System;

namespace AutoGestPro.DataStructures.Cola
{
    public class ColaServicio
    {
        private NodoServicio? frente;
        private NodoServicio? final;

        public ColaServicio()
        {
            frente = null;
            final = null;
        }

        public void Encolar(Servicio servicio)
        {
            NodoServicio nuevoNodo = new NodoServicio(servicio);
            if (final == null)
            {
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                final.Sig = nuevoNodo;
                final = nuevoNodo;
            }
        }

        public Servicio? Desencolar()
        {
            if (frente == null)
                return null;

            Servicio data = frente.Data;
            frente = frente.Sig;
            if (frente == null)
                final = null;
            return data;
        }

        public void Print()
        {
            NodoServicio? temp = frente;
            while (temp != null)
            {
                Console.Write(temp.Data.ToString() + " <- ");
                temp = temp.Sig;
            }
            Console.WriteLine("NULL");
        }

        // === Nuevo método: retorna todos los servicios en la cola como una lista. ===
        public List<Servicio> GetAllServices()
        {
            List<Servicio> lista = new List<Servicio>();
            NodoServicio? temp = frente;
            while (temp != null)
            {
                lista.Add(temp.Data);
                temp = temp.Sig;
            }
            return lista;
        }
    }
}
