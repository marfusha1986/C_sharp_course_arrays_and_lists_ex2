/// <summary>
/// Ask the user to enter their name. Use an array to reverse the name and then store the result in a new string. 
/// Display the reversed name on the console.
/// </summary>


namespace C_sharp_course_arrays_and_lists_ex2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter  your name:");
            var name = Console.ReadLine();
            var name_list = name.ToCharArray();

            
            Array.Reverse(name_list);
            var reversed_name = new string(name_list);
            Console.WriteLine("Reversed name is: "+reversed_name);
            

            
        }
    }
}
