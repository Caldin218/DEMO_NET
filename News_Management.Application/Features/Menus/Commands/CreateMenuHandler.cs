using MediatR;
using News_Management.Application.Interfaces;
using News_Management.Domain.Entities;

namespace News_Management.Application.Features.Menus.Commands
{
    public class CreateMenuHandler : IRequestHandler<CreateMenuCommand, int>
    {
        private readonly IMenuRepository _repository; //toancuc

        public CreateMenuHandler(IMenuRepository repository)
        {
            _repository = repository;
        }
 public async Task<int> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = new Menu
            {
                Name = request.Name,
                Slug = request.Slug,
                CreatedAt = DateTime.Now
            };

            await _repository.CreateAsync(menu);

            return menu.Id;
        }
       
    }
}