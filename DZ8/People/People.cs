using System.Collections.Generic;

namespace DZ8.Peoplee
{
    public abstract class People
    {
        public string Name { get; set; }


        protected People(string name)
        {
            Name = name;
        }

        public override string ToString() => Name;
    }

    public class Initiator : People
    {
        public Initiator(string name) : base(name) { }
    }

    public class Leader : People
    {
        public Leader(string name) : base(name) { }
    }


    

}