namespace RealEstate.Application.Houses.Queries
{
    public class GetHouseByIdQuery
    {
        public int Id { get; }

        public GetHouseByIdQuery(int id)
        {
            Id = id;
        }
    }
}
