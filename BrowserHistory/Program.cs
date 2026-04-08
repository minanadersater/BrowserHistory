namespace BrowserHistory
{
    class Program
    {
        static void Main()
        {
            var history = new Stack<string>();

            // Step 1: Push 5 URLs (last pushed = current page = top)
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");  // ← current page (top)

            Console.WriteLine("History (top = current):");
            foreach (var url in history)
                Console.WriteLine($"  {url}");

            // Step 2: Peek — see current page without going back
            Console.WriteLine($"\nCurrent page (Peek): {history.Peek()}");

            // Step 3: Press "back" 3 times — Pop removes and returns top
            Console.WriteLine("\n--- Going back 3 times ---");
            for (int i = 0; i < 3; i++)
            {
                string leaving = history.Pop();
                Console.WriteLine($"Leaving: {leaving}");
            }

            // Step 4: Current page after going back 3 times
            Console.WriteLine($"\nNow on: {history.Peek()}"); // github.com

            // Step 5: Empty the stack then TryPop safely
            history.Pop(); // github.com
            history.Pop(); // google.com — now empty

            bool popped = history.TryPop(out string page);
            Console.WriteLine($"\nTryPop on empty → success: {popped}");
            Console.WriteLine($"Value: '{page ?? "null"}'");
            // TryPop never throws — returns false + null
            // Compare: Pop() on empty THROWS InvalidOperationException
        }
    }
}