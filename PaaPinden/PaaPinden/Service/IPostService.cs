using PaaPinden.DTO;

namespace PaaPinden.Service
{
    public interface IPostService
    {
        Task<List<PostDTO>> GetAllPosts();
    }
}
