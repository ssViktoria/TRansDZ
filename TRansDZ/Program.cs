using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Blockchain blockchain = new Blockchain();
        List<Transaction> txList = new List<Transaction>();

        string sender = "0x1111111111111111111111111111111111111111";
        string receiver = "0x2222222222222222222222222222222222222222";

        for (int i = 1; i <= 15; i++)
        {
            txList.Add(new Transaction(sender, receiver, i * 10));
        }

        Console.WriteLine("Processing 15 valid transactions");
        blockchain.ProcessTransactions(txList);

        Console.WriteLine("\nTesting invalid validation");
        List<Transaction> invalidTxList = new List<Transaction>
        {
            new Transaction("Bob", receiver, 100),
            new Transaction(sender, "0xInvalidShortAddress123", 50)
        };

        blockchain.ProcessTransactions(invalidTxList);
    }
}