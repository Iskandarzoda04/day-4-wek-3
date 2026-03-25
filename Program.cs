using task;

//1
// Console.Write("Enter teacher's name: ");
//          string teacherName = Console.ReadLine();
//          Console.Write("Enter Student's name: ");
//          string studentName = Console.ReadLine();
//          Console.Write("Enter Student1's name: ");
//          string studentName1 = Console.ReadLine();
//        
//         
//          Teacher teacher = new Teacher(teacherName);
//          Student student1 = new Student(studentName);
//          Student student2 = new Student(studentName1);
//          //----------------------------------------
//          teacher.Explain(); 
//          student1.Study();   
//          student2.Study(); 


   PhotoBook book1 = new PhotoBook();
        Console.WriteLine(book1.GetNumberPages());

       
        PhotoBook book2 = new PhotoBook(24);
        Console.WriteLine(book2.GetNumberPages());

       
        BigPhotoBook bigBook = new BigPhotoBook();
        Console.WriteLine(bigBook.GetNumberPages());

//task3
// string dogName = Console.ReadLine();
//
//        Dog dog = new Dog();
//        dog.SetName(dogName);
//
//        Console.WriteLine(dog.GetName());
//        dog.Eat();

