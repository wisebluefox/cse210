using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video(
            "How to Bake Chocolate Chip Cookies",
            "Cookies are Life",
            420);

        video1.AddComment(new Comment("Jordan", "These turned out great!"));
        video1.AddComment(new Comment("Avery", "Yummmmmmmyyyyyyy!"));
        video1.AddComment(new Comment("Sam", "THE BEST COOKIES EVER!"));

        Video video2 = new Video(
            "Beginner Guitar: Three Easy Chords",
            "Your guitar Sensei",
            365);

        video2.AddComment(new Comment("Taylor", "This was easy to follow."));
        video2.AddComment(new Comment("Morgan", "Could never play before but now I can!!!!!"));
        video2.AddComment(new Comment("Casey", "Next lesson please sensei!"));

        Video video3 = new Video(
            "A Walk Through the Forest",
            "All trails essentials",
            510);

        video3.AddComment(new Comment("Riley", "So peaceful and beautiful."));
        video3.AddComment(new Comment("Jamie", "What kind of birds are those?"));
        video3.AddComment(new Comment("Alex", "I would love to visit this trail. Is it on all trails?"));

        List<Video> videos = new List<Video>();
        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine("Title: " + video.GetTitle());
            Console.WriteLine("Author: " + video.GetAuthor());
            Console.WriteLine("Length: " + video.GetLength() + " seconds");
            Console.WriteLine("Number of comments: " + video.GetNumberOfComments());
            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine(
                    comment.GetCommenterName() + ": " +
                    comment.GetCommentText());
            }

            Console.WriteLine();
        }
    }
}
