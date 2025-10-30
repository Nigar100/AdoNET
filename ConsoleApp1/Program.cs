using ConsoleApp1.Data;

TestDBContext context = new TestDBContext();
var groups = context.Groups.ToList();