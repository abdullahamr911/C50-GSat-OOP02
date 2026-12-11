namespace C50_GSat_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1

            //a) What is the difference between a class and a struct?
            // A class is a reference type, while a struct is a value type. This means that when you create an instance of a class, it is stored on the heap and accessed through a reference, while an instance of a struct is stored on the stack and accessed directly, classes support inheritance and polymorphism, while structs do not.
            //b) Why are classes more suitable than structs for large applications?
            //because they support inheritance and polymorphism, which allows for code reuse and flexibility, classes can have constructors which can help manage resources and memory more effectively. Structs are better suited for small, lightweight data structures that do not require the overhead of a class.
            #endregion

            #region question2

            //a) Which class is the parent class?
            //shipment

            //b) Which class is the child class?
            //ExpressShipment

            //c) What members are inherited by ExpressShipment?
            //ExpressShipment inherits the TrackingCode property

            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //Inheritance allows for code reuse and reduces duplication, making the code easier to maintain and modify

            #endregion
        }
    }
}
