using Core_Layer.Entities;
using Core_Layer.InterfaceRepositories.IGenericRepo;

namespace Core_Layer.InterfaceRepositories
{
    public interface IConversationMemberRepo : IRepository<ConversationMember>
    {
        Task<ConversationMember> GetConversationMemberUserIdAsync(Guid UserID);
        Task<List<ConversationMember>> GetConversationMembersByUserIdAsync(Guid userId);
    }
}
