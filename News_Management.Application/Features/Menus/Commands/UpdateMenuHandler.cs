using MediatR;
using News_Management.Application.Interfaces;
using News_Management.Domain.Entities;

namespace News_Management.Application.Features.Menus.Commands
{
    public class UpdateMenuHandler : IRequestHandler<UpdateMenuCommand, bool>
    {
        private readonly IMenuRepository _repository;

        public UpdateMenuHandler(IMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = await _repository.GetByIdAsync(request.Id);

            if (menu == null)
                return false;

            menu.Name = request.Name;
            menu.UpdatedAt = DateTime.Now;

            await _repository.UpdateAsync(menu);

            return true;
        }
    }
}