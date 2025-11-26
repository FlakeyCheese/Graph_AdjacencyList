internal class Program
{
    private static void Main(string[] args)
    {
        Graph hexa = new Graph();
        for (int i = 0; i < 9; i++)
        {
            hexa.AddNode(i.ToString());
        }

        // Add edges with direction labels
        hexa.AddEdge("3", "2", "a"); // Add edge from node 3 to node 2 with direction 'a'
        hexa.AddEdge("2", "1", "a");
        hexa.AddEdge("1", "3", "a");
        hexa.AddEdge("3", "4", "b");
        hexa.AddEdge("4", "8", "a");
        hexa.AddEdge("8", "3", "c");
        hexa.AddEdge("1", "5", "b");
        hexa.AddEdge("5", "0", "a");
        hexa.AddEdge("0", "1", "c");
        hexa.AddEdge("2", "6", "b");
        hexa.AddEdge("6", "7", "a");
        hexa.AddEdge("7", "2", "c");

        navigate(hexa); // call the navigate method!

    }
    public static void navigate(Graph graph)
    {
        string currentFace = "3";
        Console.WriteLine("Hexahexaflexagon Simulator");
        Console.WriteLine("You start on face 3 ");
        Console.WriteLine("Enter a, b or c to move or any other key to quit");
        string choice = Console.ReadLine().ToLower();

        while (choice == "a" || choice == "b" || choice == "c")
        {
            Dictionary<string, string> neighbours = graph.GetNeighbours(currentFace);

            if (neighbours.ContainsKey(choice))
            {
                currentFace = neighbours[choice];
                Console.WriteLine("You are now on face " + currentFace);
            }
            else
            {
                Console.WriteLine("Invalid move! No edge in direction '" + choice + "' from face " + currentFace);
            }

            Console.WriteLine("Enter a, b or c to move or any other key to quit");
            choice = Console.ReadLine().ToLower();
        }
    }





    public class Graph //unweighted, directed graph
    {
        private Dictionary<string, Dictionary<string, string>> adjacencyList = new Dictionary<string, Dictionary<string, string>>();

        public void AddNode(string id)
        {
            if (!adjacencyList.ContainsKey(id))// Check if node already exists
            {
                adjacencyList[id] = new Dictionary<string, string>();// Initialize dictionary of neighbours with directions
            }
        }
        public void AddEdge(string fromId, string toId, string direction)
        {
            if (adjacencyList.ContainsKey(fromId) && adjacencyList.ContainsKey(toId))// Check if both nodes exist
            {
                adjacencyList[fromId][direction] = toId;// Add edge from fromId to toId with direction label
            }
        }
        public Dictionary<string, string> GetNeighbours(string id)
        {
            if (adjacencyList.ContainsKey(id))// Check if node exists
            {
                return adjacencyList[id];// Return dictionary of direction->neighbour mappings
            }
            return new Dictionary<string, string>();// Return empty dictionary if node not found
        }

    }
}