using MediatR;
using News_Management.Application.Interfaces;
using News_Management.Domain.Entities;

namespace News_Management.Application.Features.Menus.Queries
{
    public class GetAllMenusQueryHandler : IRequestHandler<GetAllMenusQuery, List<Menu>>
    {
        private readonly IMenuRepository _repository;
        //construct
        public GetAllMenusQueryHandler(IMenuRepository repository)
        {
            _repository = repository;
        }


        public async Task<List<Menu>> Handle(GetAllMenusQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetAllAsync();
            return result.ToList();
        }
    }
}