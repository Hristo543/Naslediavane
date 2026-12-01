using System;

namespace nasledqvane_zad_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Person p1=new Person();
            p1.VuvediPerson();
            p1.Printperson();
            
            
            Student s1 = new Student();
            s1.Vuvedistudent();
            s1.Printstudent();*/
            Person[] listPerson = new Person[2] { new Person(), new Person("Ivan", 34566754, 23456786) };
            for (int i = 0; i < listPerson.Length; i++)
            {
                listPerson[i].VuvediPerson();
            }
            for (int i = 0; i < listPerson.Length; i++)
            {
                listPerson[i].Printperson();
            }
        }
    }
    class Person
    {
        protected string name;
        protected int egn;
        protected int lichcard;
        public Person()
        {

            name = "";
            egn = 0;
            lichcard = 0;
        }
        public Person(string name, int egn, int lichcard)
        {
            this.name = name;
            this.egn = egn;
            this.lichcard = lichcard;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Egn
        {
            get { return egn; }
            set { egn = value; }
        }
        public int Lichcard
        {
            get { return lichcard; }
            set { lichcard = value; }
        }
        public void VuvediPerson()
        {
            Console.WriteLine("ime ");
            name = Console.ReadLine();
            Console.WriteLine("egn ");
            egn = (int)Int64.Parse(Console.ReadLine());
            Console.WriteLine("Lichna carta -");
            lichcard = (int)Int64.Parse(Console.ReadLine());
        }
        public void Printperson()
        {
            Console.WriteLine($"Person -{name} - {egn} - {lichcard}");
        }
    }
    class Student : Person
    {
        protected string specialnost;
        protected string grupa;
        protected int facnumber;
       public Student() : base()
        {
            specialnost = "";
            grupa = "";
            facnumber = 0;
        }
        public Student(string name, int egn, int lichcard,string specialnost,string grupa,int facnumber) : base(name, egn, lichcard)
        {
            this.specialnost = specialnost;
            this.grupa = grupa;
            this.facnumber = facnumber;

        }
        public string Specialnost
        {
            get { return specialnost;}
            set { specialnost = value; }
        }
        public string Grupa
        {
            get { return grupa; }
            set { specialnost = grupa; }
        }
        public int Facnumber
        {
            get { return facnumber; }
            set { facnumber = value; }
        }
        public void Vuvedistudent()
        {
            Console.WriteLine("Person -");
           base.VuvediPerson();
            Console.WriteLine("student -");
            Console.WriteLine("Specialnost ");
            specialnost = Console.ReadLine();
            Console.WriteLine("Grupa");
            grupa = Console.ReadLine();
            Console.WriteLine("Fac number");
            facnumber = (int)Int64.Parse(Console.ReadLine());
        }
        public void Printstudent()
        {
            base.Printperson();
            Console.WriteLine($"Student -{specialnost} - {grupa} - {facnumber}");
        }
    }
}
