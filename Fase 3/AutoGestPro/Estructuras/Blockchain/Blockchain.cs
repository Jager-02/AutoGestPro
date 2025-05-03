using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using AutoGestPro.Entidades;

namespace AutoGestPro.Estructuras.Blockchain
{
    public class Block
    {
        public int Index { get; set; }
        public DateTime Timestamp { get; set; }
        public Usuario Data { get; set; }
        public string PreviousHash { get; set; }
        public string Hash { get; set; }
        public int Nonce { get; set; }

        public Block(int index, Usuario user, string previousHash)
        {
            Index = index;
            Timestamp = DateTime.Now;
            Data = user;
            PreviousHash = previousHash;
            Nonce = 0;
            Hash = CalculateHash();
            MineBlock();
        }

        public string CalculateHash()
        {
            string jsonData = JsonConvert.SerializeObject(Data);
            string rawData = Index + Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff") + jsonData + PreviousHash + Nonce;
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(rawData);
                byte[] hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        public void MineBlock()
        {
            while (!Hash.StartsWith("0000"))
            {
                Nonce++;
                Hash = CalculateHash();
            }
        }
    }

    public class Blockchain
    {
        public List<Block> Chain { get; set; }

        public Blockchain()
        {
            Chain = new List<Block> { CreateGenesisBlock() };
        }

        private Block CreateGenesisBlock()
        {
            Usuario dummyUser = new Usuario(0, "Genesis", "", "genesis@autogest.com", 0, "root");
            return new Block(0, dummyUser, "0");
        }

        public Block GetLatestBlock()
        {
            return Chain[Chain.Count - 1];
        }

        public void AddBlock(int id, string nombres, string apellidos, string correo, int edad, string contrasenia)
        {
            Usuario user = new Usuario(id, nombres, apellidos, correo, edad, contrasenia);
            Block newBlock = new Block(Chain.Count, user, GetLatestBlock().Hash);
            Chain.Add(newBlock);
        }

        public bool IsChainValid()
        {
            for (int i = 1; i < Chain.Count; i++)
            {
                Block currentBlock = Chain[i];
                Block previousBlock = Chain[i - 1];

                if (currentBlock.Hash != currentBlock.CalculateHash())
                    return false;

                if (currentBlock.PreviousHash != previousBlock.Hash)
                    return false;
            }

            return true;
        }

        public string GenerateDOT()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("digraph Blockchain {");
            sb.AppendLine("rankdir=LR;");
            sb.AppendLine("node [shape=record];");

            for (int i = 0; i < Chain.Count; i++)
            {
                Block block = Chain[i];
                string label = $"\"Block {block.Index}\\n{block.Timestamp}\\nHash: {block.Hash.Substring(0, 10)}...\\nPrev: {block.PreviousHash.Substring(0, 10)}...\"";
                sb.AppendLine($"block{i} [label={label}];");

                if (i > 0)
                {
                    sb.AppendLine($"block{i - 1} -> block{i};");
                }
            }

            sb.AppendLine("}");
            return sb.ToString();
        }
    }
}
