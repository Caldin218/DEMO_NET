using MediatR;
using News_Management.Domain.Entities;

namespace News_Management.Application.Features.Menus.Queries
{
        public class GetAllMenusQuery : IRequest<List<Menu>>
        {

         ///mark request
        }
}