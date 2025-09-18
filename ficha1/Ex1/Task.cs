using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex1
{
    public enum Prio 
    { 
        Low, 
        Medium, 
        High 
    }

    public enum Category
    {
        Personal,
        Work
    }

    public enum State
    {
        ToDo,
        Doing,
        Done
    }

    public class Task
    {
        private string _name;
        private Prio _priority;
        private Category _category;
        private State _state;
        private DateTime _created;
        private DateTime _dueDate;
        public Task(string name, Prio priority, Category category, State state, DateTime created, DateTime dueDate)
        {
            _name = name;
            _priority = priority;
            _category = category;
            _state = state;
            _created = created;
            _dueDate = dueDate;
        }

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public Prio Priority
        {
            get => _priority;
            set => _priority = value;
        }

        public Category Category
        {
            get => _category;
            set => _category = value;
        }

        public State State
        {
            get => _state;
            set => _state = value;
        }

        public DateTime Created
        {
            get => _created;
            set => _created = value;
        }

        public DateTime DueDate
        {
            get => _dueDate;
            set => _dueDate = value;
        }

    }
}
