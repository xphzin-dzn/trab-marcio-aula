// See https://aka.ms/new-console-template for more information
using Youtube.Model;
using static Youtube.Model.Video;
using static Youtube.Model.Comment;
Console.WriteLine("Hello, World!");

var MarcioTorres = new Account
{
    Id = Guid.NewGuid(),
    Name = "MarcioTorres"
};
var comment1 = new Comment
{
    Writter = "bshabhsba",
    Text = "asasasasasa"
};

