using PaaPinden.DTO;
using PaaPinden.Models;
using PaaPinden.Persistence;

namespace PaaPinden.Service
{
    public class PindService : IPindService
    {
        private readonly ICurrentUserService _currentUser;
        private readonly IFileUploadService _fileUpload;
        private readonly IPindRepo _pindRepo;

        public PindService(ICurrentUserService currentUser, IFileUploadService fileUpload, IPindRepo pindRepo)
        {
            _currentUser = currentUser;
            _fileUpload = fileUpload;
            _pindRepo = pindRepo;
        }


        public async Task CreatePindAsync(PindDTO dto)
        {
            string? userId = await _currentUser.GetUserIdAsync() ?? throw new UnauthorizedAccessException("Du skal være logget ind.");

            string mediaPath = await _fileUpload.SaveFileAsync(dto.MediaType, PostCategory.Pind);

            Pind pind = new Pind
            {
                MediaPath = mediaPath,
                Description = dto.Description,
                PostDate = DateTime.Now,
                ApplicationUserId = userId
            };
            await _pindRepo.CreatePindAsync(pind);
        }

        public async Task DeletePindAsync(int pindId)
        {
            string? userId = await _currentUser.GetUserIdAsync() ?? throw new UnauthorizedAccessException("Du skal være logget ind.");

            Pind? pind = await _pindRepo.GetPindByIdAsync(pindId);

            if (pind == null) return;

            if (pind.ApplicationUserId != userId)
            {
                throw new UnauthorizedAccessException("Du kan kun slette dine egne opslag.");
            }
            await _pindRepo.DeletePindAsync(pindId);
        }

        public async Task<Pind?> GetPindByIdAsync(int pindId)
        {
            return await _pindRepo.GetPindByIdAsync(pindId);
        }



        public async Task ToggleLikeAsync(int pindId)
        {
            string? userId = await _currentUser.GetUserIdAsync() ?? throw new UnauthorizedAccessException("Du skal være logget ind.");

            await _pindRepo.ToggleLikeAsync(pindId, userId);
        }


        public async Task AddCommentAsync(int pindId, string text)
        {
            string? userId = await _currentUser.GetUserIdAsync() ?? throw new UnauthorizedAccessException("Du skal være logget ind.");

            Comment comment = new Comment
            {
                PindId = pindId,
                Text = text,
                Date = DateTime.Now,
                ApplicationUserId = userId
            };

            await _pindRepo.AddCommentAsync(comment);
        }
    }
}
