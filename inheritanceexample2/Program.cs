NIBScollege coll1 = new NIBScollege();
coll1.name = "NIBS College";
coll1.schoolmotto = "Knowledge is Power";
coll1.location = "Nairobi, Kenya";
coll1.establishedyear = 1999;
coll1.numberofstudents = 5000;
Console.WriteLine($"{coll1.name} is one of the best college in kenya,it was established in the year{coll1.establishedyear}" +
    $"at that time it was located in {coll1.location}" +
    $"at that time it  had admited over {coll1.numberofstudents}");
Console.WriteLine("------------------------------------------------");
ROOM1 von2 = new ROOM1();
von2.roomnumber = 101;
von2.capacity = 250;
von2.roomtype = "Lecture Hall";
von2.display();
Console.WriteLine($"john been a stubent at {coll1.name} they had a meeting with the student headquarters at the {von2.roomtype}" +
    $"the room was full to it capacity until {von2.capacity} student left out side" +
    $"they came with a decision to change there room number to{von2.roomnumber} which was a perfect idea.");
ROOM2 von3 = new ROOM2();
von3.performance();
ROOM3 von4 = new ROOM3();
von4.apperance();
ROOM4 von5 = new ROOM4();
von5.parenting();
ROOM5 von6 = new ROOM5();
von6.ABSENTISM();
Console.WriteLine($"");













class NIBScollege
{
    //data
    public string name;
    public string schoolmotto;
    public string location;
    public int establishedyear;
    public int numberofstudents;
}
class ROOM1 : NIBScollege
{
    //data
    public int roomnumber;
    public int capacity;
    public string roomtype;
    public void display()
    {
        Console.WriteLine("Room number: " + roomnumber);
        Console.WriteLine("Capacity: " + capacity);
        Console.WriteLine("Room type: " + roomtype);
    }
}
class ROOM2 : ROOM1
{
 public void performance()
    {
        Console.WriteLine("the college has been of great improvement over the last 5 years under the headofadministration profeser kolu");
    }
}



class ROOM3 : ROOM1
{
    public void apperance()
    {
        Console.WriteLine("the college is well developed from the front to the domitary");
    }
}
    class ROOM4 : NIBScollege
    {
        public void parenting()
        {
            Console.WriteLine("the college make shua the  displine is kept at all time with out miss conducted");
        }
    }
    class ROOM5 : ROOM1
    {
        public void ABSENTISM()
        {
            Console.WriteLine("the college has a very low absentism rate with the students and the staff");
        }
    }

    