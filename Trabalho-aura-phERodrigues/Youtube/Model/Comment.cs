namespace Youtube.Model
{
    public record class Comment
    {

        public required string Id
        {
            get; set;
        }

        public required string Text
        {
            get; set;
        }

        public required string Writter
        {
            get; set;
        }
    }
}