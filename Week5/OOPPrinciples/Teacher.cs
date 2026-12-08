namespace OOPPrinciples
{
    public class Teacher
    {
        public string Name = "";

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}: salary information cannot be overridden by child classes.");
        }
    }

    public class NepaliTeacher : Teacher
    {
        public override void Teaching()
        {
            Console.WriteLine("NepaliTeacher teaches in Nepali");
        }
    }

    public class EnglishTeacher : Teacher
    {
    }
}
