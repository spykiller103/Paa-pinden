using PaaPinden.DTO;
using PaaPinden.Models;

namespace PaaPinden.Service
{
    public interface IPostService
    {
        Task<List<PostDTO>> GetAllPosts();

        Task<PostDTO> GetPostById(int id, PostCategory postCategory);
    }
}
