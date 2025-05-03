// Bloque.cs
using System;
using System.Security.Cryptography;
using System.Text;
using AutoGestPro.Entidades;

namespace AutoGestPro.Estructuras.Blockchain
{
    public class Bloque
    {
        public int Index { get; set; }
        public DateTime Timestamp { get; set; }
        public Usuario Data { get; set; }
        public string PreviousHash { get; set; }
        public string Hash { get; set; }
        public int Nonce { get; set; }

        public Bloque(int index, Usuario data, string previousHash)
        {
            Index = index;
            Timestamp = DateTime.Now;
            Data = data;
            PreviousHash = previousHash;
            Nonce = 0;
            Hash = CalcularHash();
            RealizarProofOfWork();
        }

        public string CalcularHash()
        {
            string datos = Index + Timestamp.ToString("o") +
                           (Data?.Id ?? 0) + Data?.Correo + Data?.Contrasenia +
                           PreviousHash + Nonce;
            using SHA256 sha = SHA256.Create();
            byte[] hashBytes = sha.ComputeHash(Encoding.UTF8.GetBytes(datos));
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }

        public void RealizarProofOfWork()
        {
            while (!Hash.StartsWith("0000"))
            {
                Nonce++;
                Hash = CalcularHash();
            }
        }
    }
}
