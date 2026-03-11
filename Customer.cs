namespace BankSystem
{
    public class Customer
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public int PhoneNumber { get; set; }
        
        public Customer(int id, string fName, string lName, int phoneNumber)
        {
            Id = id;
            FName = fName;
            LName = lName;
            PhoneNumber = phoneNumber;
        }
        public override string ToString()
        {
            return $"Full Name: {FName} {LName}\n" +
                   $"ID: {Id}\n" +
                   $"Phone Number: {PhoneNumber}\n";
        }

        public string FullName() => $"{FName} {LName}\n";


    }

}
