//using Classes___Objects.ClassesObjects;
using Classes___Objects.Constructors;
using Classes___Objects.Encapsulation;
//using Classes___Objects.Inheritance;
using Classes___Objects.Composition;
//using Classes___Objects.Polymorphism;
using Classes___Objects.Aggregation;
using Classes___Objects.Abstraction;
using Classes___Objects.DependencyInjection;
using Classes___Objects.ExceptionHandling;

//Using Employee Class
/*Employee emp1= new Employee(1,"Laiba","Se",90000);

Employee emp2 = new Employee(1, "Sara", "SE", 100000);

Employee emp3 = new Employee(1, "Samreen", "CS", 70000);

emp1.displayDetails();
emp2.displayDetails();
emp3.displayDetails();

int total = emp1.CalculateAnnualSalary();

Console.WriteLine(total);

//using Bank class
Bank b1= new Bank(1,"Talal",70000);

Bank b2 = new Bank(2, "Hifza", 80000);

b1.Deposit(1000);
b1.Withdraw(20000);

//Car class

Car car1 = new Car();

car1.Brand = "Toyota";

Car car2 = car1;

car2.Brand = "Honda";

Car car3 = new Car();

car3.Brand = "BMW";

Console.WriteLine(car1.Brand);
Console.WriteLine(car2.Brand);
Console.WriteLine(car3.Brand);


//Product class

ProductManagement p1 = new ProductManagement();

ProductManagement p2 = new ProductManagement(1,"Laptop",5,100000);

ProductManagement p3 = new ProductManagement("Bages", 800);

p1.displayProductDetails();
p2.displayProductDetails();
p3.displayProductDetails();

//DatabseClass

DatabaseConnection dbConn = new DatabaseConnection();

DatabaseConnection db1 = new DatabaseConnection();

DatabaseConnection db2 = new DatabaseConnection();

//Book class

Book book1 = new Book("A thousand splendid suns", 1,"Khalid Hosseni");
Book book2 = new Book(book1);

book1.display();
book2.display();

//Encapsulation
Product prod = new Product(1200, "Register", 200);
prod.StockQuantity = 90;
prod.sellProduct(10);


//Inheritance

/*Student std = new Student("Laiba",21,"laibatanveer@gmail.com","BSEF24M527","SE");
std.DisplayDetails();

Rectangle rec = new Rectangle(4.5, 7.2);
rec.CalculateArea();

//Composition

Student std1 = new Student("Lenovo", 7, "corei7", "Laiba");
std1.Details();


//Polymorphism

//Compile time polymorphism

Calculator c1 = new Calculator();
Console.WriteLine(c1.Multiply(3, 2));
Console.WriteLine(c1.Multiply(3, 2, 8));
Console.WriteLine(c1.Multiply(3.1, 2.2));

//Run-time Polymorphism

Notification n = new Notification();
n = new SMS();
n.sendNotification();

n=new Email();
n.sendNotification();

n = new Push();
n.sendNotification();


//Aggregation

Professors prof1 = new Professors("Ali", "B1d", "SE");
Professors prof2 = new Professors("Ahmed", "B2d", "IT");
Professors prof3 = new Professors("Badar", "B3d", "CS");

List<Professors> prof = new List<Professors>();
prof.Add(prof1);
prof.Add(prof2);
prof.Add(prof3);

Department dep = new Department("DS", prof);
dep.Details();*/


//Abstraction
Employee emp = new Developer();
emp.isEmployee();
IPayable emp1=new Developer();
emp1.isPay();
IReportable reportable = new Developer();
reportable.isReport();


//Dependency Injection

//builder.Services.AddScoped<INotificationService, SMSNotification>();



//Exception Handling
Calculator calculator = new Calculator();
Console.WriteLine(calculator.NumberDivision(7, 9));