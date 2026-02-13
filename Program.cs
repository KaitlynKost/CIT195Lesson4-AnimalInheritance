namespace AnimalInheritance
{
    internal class Program
    {
        // base Class 
        class Animal
        {
            private string name; // only accessible within this class
            protected string type; //accessible from derived classes
            public string color;  // accessible from any class

            public void setName(string name)
            {
                this.name = name;
            }
            public virtual string getName()
            {
                return this.name;
            }
            public void setType(string type)
            {
                this.type = type;
            }
            public virtual string getType()
            {
                return this.type;
            }
            public void displayAnimal()
            {
                Console.WriteLine($"---Animal Information---\nName: {name}\nType: {type}\nColor: {color}\n");
            }
        }
        class Fish : Animal
        {
            public string nickname;
            protected char sex;
            private int age; 

            public void setSex(char sex)
            {
                this.sex = sex;
            }
            public virtual char getSex()
            {
                return sex;
            }

            public void setAge(int age)
            {
                this.age = age;
            }
            public virtual int getAge()
            {
                return age;
            }

            //override getName and getType methods
            public override string getName()
            {
                return base.getName();
            }
            public override string getType()
            {
                return type;
            }

            //display information
            public void displayFish()
            {
                Console.WriteLine($"---Fish Information---\nName: {this.getName()}\nType: {type}\nColor: {color}\nNickname: {nickname}\nSex: {sex}\nAge: {age}\n");
            }

        }

        static void Main(string[] args)
        {
            Animal myAnimal = new Animal();
            myAnimal.setName("Lorgort");
            myAnimal.setType("Chicken");
            myAnimal.color = ("Yellow");
            myAnimal.displayAnimal();

            Fish myFish = new Fish();
            myFish.setName("Fishy McFisherson");
            myFish.setType("Fish");
            myFish.color = "Blue";
            myFish.nickname = "fishy";
            myFish.setSex('F');
            myFish.setAge(2);
            myFish.displayFish();
        }
    }
}
