using Microsoft.Extensions.Caching.Memory;
using Microsoft.SemanticKernel.ChatCompletion;

namespace GENAI.History
{
    public class ManageHistory
    {
        private readonly IMemoryCache memory;

        public ManageHistory(IMemoryCache _memory)
        {
          
            memory = _memory;
        }

        public void SaveHistory(ChatHistory history , string userId)
        {

            // Save the chat history to memory cache with a unique key (e.g., user ID)

            memory.Set(userId, history);
            
           
        }

        public ChatHistory loadHistory(string userId)
        {


            ChatHistory history;
            // Load the chat history from memory cache using the unique key (e.g., user ID)
            if (memory.Get(userId)!=null)
            {
                history = memory.Get<ChatHistory>(userId);
            }
            else
            {
               history = new ChatHistory(); // Return an empty history if not found
            }
            return history;
        }

       
    }
}
