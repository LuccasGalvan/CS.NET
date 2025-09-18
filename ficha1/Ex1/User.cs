using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Ex1
{
    public class User
    {
        private String _name;
        private List<Task> _tasks;

        public User(string name)
        {
            _name = name;
            _tasks = new List<Task>();
        }

        public String Name
        {
            get => _name; 
            set => _name = value;
        }

        public List<Task> Tasks => _tasks;

        public void AddTask(Task task)
        {
            _tasks.Add(task);
        }

        public bool RemoveTask(Task task)
        {
            return _tasks.Remove(task);
        }

        public void Clear()
        {
            _tasks.Clear();
        }

        public List<Task> getLateTasks()
        {
            List<Task> tasks = new List<Task>();
            foreach(Task t in _tasks)
            {
                if(t.DueDate < DateTime.Now)
                {
                    tasks.Add(t);
                }
            }
            return tasks;
        }

        public List<Task> sortTasksByPriority(Prio p)
        {
            List<Task> tasks = new List<Task>();
            foreach (Task t in _tasks)
            {
                if(t.Priority == p)
                {
                    tasks.Add(t);
                }
            }
            return tasks;
        }

        public List<Task> sortTasksByCategory(Category c)
        {
            List<Task> tasks = new List<Task>();
            foreach(Task t in _tasks)
            {
                if(t.Category == c)
                {
                    tasks.Add(t);
                }
            }
            return tasks;
        }

        public List<Task> sortTasksByState(State s) {
            List<Task> tasks = new List<Task>();
            foreach(Task t in _tasks)
            {
                if (t.State == s) {
                    tasks.Add(t);
                }
            }
            return tasks;
        }

        public void RemoveFinishedTasks()
        {
            _tasks = _tasks.Where(t => t.State != State.Done).ToList();
        }

        public void RemovePersonalTasks()
        {
            _tasks = _tasks.Where(t => t.Category != Category.Personal).ToList();
        }

        public void RemoveLowPrioTasks()
        {
            _tasks = _tasks.Where(t => t.Priority != Prio.Low).ToList();
        }
    }
}
