namespace Youtube.Model
{
    public record class Account
    {

        public required string Id
        {
            get; set;
        }

        public required string Description
        {
            get; set;
        }

        public required string Name
        {
            get; set;
        }
        public int Subscribers
        {
            get; set;
        } = 0;
        public int Inscricoes
        {
            get; set;
        } = 0;
        public void giveSubscribers()
        {
            Subscribers++;

        }
        public void giveInscricoes()
        {
            Inscricoes++;

        }
        public List<Videos> Video_id
        {
            get;
        } = [];
    }
}