using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

public class Block
{
    public int Index { get; set; }
    public string PreviousHash { get; set; }
    public string Hash { get; set; }
    public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    public long Timestamp { get; set; }
    public int Nonce { get; set; }

    public Block(int index, string previousHash)
    {
        Index = index;
        PreviousHash = previousHash;
        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        Hash = CalculateHash();
    }

    public string CalculateHash()
    {
        using (var sha256 = SHA256.Create())
        {
            var rawData = $"{Index}-{PreviousHash}-{Timestamp}-{Nonce}";
            var bytes = Encoding.UTF8.GetBytes(rawData);
            var hashBytes = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hashBytes);
        }
    }

    public void Mine(int difficulty)
    {
        string target = new string('0', difficulty);
        while (!Hash.StartsWith(target))
        {
            Nonce++;
            Hash = CalculateHash();
        }
    }
}