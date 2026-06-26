namespace WindowsFormsApp3
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Sex { get; set; }

        // 构造函数，初始化三条数据
        public Person(string name, int age, string sex)
        {
            Name = name;
            Age = age;
            Sex = sex;
        }
    }
}