using System.Runtime.InteropServices.JavaScript;

bool follow = true;

List<Task> tasks = new List<Task>();

Console.WriteLine(tasks.Count);

while (follow)
{
    Console.WriteLine(@"
Chosse an option:
1: To create a new task
2: To watch all the tasks
3: To watch a task by id
4: To update a task by id
5: To Delete a task by id
6: To exit
");

    int option = Convert.ToInt32(Console.ReadLine());
    
    switch (option)
    {
        case 1: 
            Console.WriteLine("Enter the task's name and description please");
            
            string id = Console.ReadLine();
            string name = Console.ReadLine();
            string description = Console.ReadLine();
            string status = Console.ReadLine();
            tasks.Add(new Task(id, name, description, status));
            break;
        case 2:
            foreach (var task in tasks)
            {
                Console.WriteLine("from case 2"+task.Name);
            }
            break;
        case 3:
            string idSearch = Console.ReadLine();
            var result = tasks.Where(task => task.Id == idSearch).Select(task => new { task.Name, task.Id });
            foreach (var task in result)
            {
                Console.WriteLine("from the result of where "+task.Id+ task.Name);
            }
            break;
        case 4:

            break;
        case 5:
            foreach (var task in tasks)
            {
                Console.WriteLine(task.Name,task.Id);
            }
            break;
        case 6:
            follow = false;
            break;
    }
}

class Task
{
    public string Id;
    public string Name;
    public string Description;
    public string Status;
    public DateTime CreatedAt = DateTime.Now;

    public Task(string id,string name, string description, string status)
    {
        this.Id = id;
        this.Name = name;
        this.Description = description;
        this.Status = status;
    }
}