using MediatR;
using News_Management.Application.Interfaces;
using News_Management.Domain.Entities;

namespace News_Management.Application.Features.Menus.Commands
{
    public class DeleteMenuHandler : IRequestHandler<DeleteMenuCommand, bool>
    {
        private readonly IMenuRepository _repository;

        public DeleteMenuHandler(IMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = await _repository.GetByIdAsync(request.Id);

            if (menu == null)
                return false;

            // soft delete
            menu.IsDeleted = true;
            menu.UpdatedAt = DateTime.Now;

            await _repository.UpdateAsync(menu);

            return true;
        }
    }
}