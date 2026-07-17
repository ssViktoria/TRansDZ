using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

public class Blockchain
{
    public List<Block> Chain { get; private set; } = new List<Block>();
    public int MaxBlockSizeBytes { get; } = 256;
    private int _difficulty = 2;
    private TransactionService _transactionService = new TransactionService();

    public Blockchain()
    {
        Block genesis = new Block(0, "0");
        genesis.Mine(_difficulty);
        Chain.Add(genesis);
    }

    public string GetLatestBlockHash()
    {
        return Chain[Chain.Count - 1].Hash;
    }

    public void ProcessTransactions(List<Transaction> incomingTransactions)
    {
        Block currentBlock = new Block(Chain.Count, GetLatestBlockHash());
        int currentBlockSize = 0;

        foreach (var tx in incomingTransactions)
        {
            if (!_transactionService.Validate(tx))
            {
                Console.WriteLine($"Invalid format: {tx.From} -> {tx.To}");
                continue;
            }

            string json = JsonSerializer.Serialize(tx);
            int txSize = Encoding.UTF8.GetByteCount(json);

            if (txSize > MaxBlockSizeBytes)
            {
                Console.WriteLine($"Transaction size ({txSize} bytes) exceeds MaxBlockSizeBytes.");
                continue;
            }

            if (currentBlockSize + txSize > MaxBlockSizeBytes)
            {
                Console.WriteLine($" Block #{currentBlock.Index} reached capacity ({currentBlockSize} bytes). Mining...");
                currentBlock.Mine(_difficulty);
                Chain.Add(currentBlock);

                currentBlock = new Block(Chain.Count, GetLatestBlockHash());
                currentBlockSize = 0;
            }

            currentBlock.Transactions.Add(tx);
            currentBlockSize += txSize;
        }

        if (currentBlock.Transactions.Count > 0)
        {
            Console.WriteLine($"Final Block #{currentBlock.Index} with {currentBlockSize} bytes. Mining... ");
            currentBlock.Mine(_difficulty);
            Chain.Add(currentBlock);
        }
    }
}