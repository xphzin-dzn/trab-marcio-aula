namespace Youtube.Model
{
    public record class Video
    {
        //public int Like = 0;
        //public int Dislike = 0;


        public int Like
        {
           get; set;
        } = 0;

        public int Dislike
        {
            get; set;
        } = 0;

        public int Views
        {
           get; set;
        } = 0;


        public void giveLIKE()
        {
            Like++;

        }
        public void giveDISLIKE()
        {
            Dislike++;

        }

        public void viewed()
        {
            Views++;

        }

        public void AddComment(string Writter, string Text)
        {
            this.Comments.Add(new Comment
            {
                Id = Guid.newGuid(),
                Writter = Writter,
                Text = Text
            });

        }    
        public required string Title
        {
            get; set;
        }
        public required Guid Id
        {
            get; set;
        }

        public required string Owner
        {
            get; set;
        }
        public List<Comment> Comments
        {
            get;
        } = [];

    }
}