using GENAI.Chunks;
using GENAI.Document;
using GENAI.History;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings;
using Microsoft.SemanticKernel.Text;

namespace GENAI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        #region MyRegion
        //        private readonly Kernel _kernel;
        //        private readonly ManageHistory manageHistory;
        //        private readonly RepairPlugin repairPlugin;

        //        public ChatController(Kernel kernel, ManageHistory manageHistory, RepairPlugin repairPlugin)
        //        {
        //            _kernel = kernel;
        //            this.manageHistory = manageHistory;
        //            this.repairPlugin = repairPlugin;
        //            _kernel.Plugins.AddFromObject(this.repairPlugin);
        //        }

        //        [HttpPost("ask")]
        //        public async Task<AskRequest> Ask([FromForm] string msg, [FromForm] IFormFile? image, [FromForm] string? userId = null)
        //        {
        //            ChatHistory _chatHistory;

        //            if (string.IsNullOrEmpty(userId))
        //            {
        //                userId = Guid.NewGuid().ToString();
        //                _chatHistory = new ChatHistory();

        //                // SYSTEM PROMPT: Enforces all the strict lab requirements
        //                string systemPrompt = @"You are a Smart Home Repair Assistant. Follow these strict rules:
        //1. Always analyze the provided image first to detect the problem.
        //2. Never guess tools or steps manually. You MUST call your tools to get tools and repair steps.
        //3. Make a clear decision whether the user can fix it ('DIY') or needs a professional ('Professional').
        //4. If it requires a professional, you MUST call tools to schedule an appointment and estimate cost.
        //5. You must ONLY return a valid JSON object as your final response. Do not include any markdown, code blocks (like ```json), or conversational explanations.

        //Expected JSON format:
        //{
        //  ""problemDetected"": ""description of issue"",
        //  ""decision"": ""DIY"" or ""Professional"",
        //  ""toolsRequired"": ""tools from tool"",
        //  ""repairSteps"": ""steps from tool"",
        //  ""appointmentStatus"": ""status from tool or null"",
        //  ""estimatedCost"": ""cost from tool or null""
        //}";
        //                _chatHistory.AddSystemMessage(systemPrompt);
        //            }
        //            else
        //            {
        //                _chatHistory = manageHistory.loadHistory(userId);
        //            }

        //            var chatService = _kernel.GetRequiredService<IChatCompletionService>("openApi");

        //            // Handle Text + Image upload
        //            var messageItems = new ChatMessageContentItemCollection();
        //            messageItems.Add(new TextContent(msg));

        //            if (image != null && image.Length > 0)
        //            {
        //                using var memoryStream = new MemoryStream();
        //                await image.CopyToAsync(memoryStream);
        //                var imageBytes = memoryStream.ToArray();
        //                messageItems.Add(new ImageContent(imageBytes, image.ContentType));
        //            }

        //            _chatHistory.Add(new ChatMessageContent(AuthorRole.User, messageItems));

        //            var executionSettings = new OpenAIPromptExecutionSettings
        //            {
        //                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
        //                Temperature = 0.2
        //            };

        //            var reply = await chatService.GetChatMessageContentAsync(_chatHistory, executionSettings, _kernel);
        //            _chatHistory.AddAssistantMessage(reply.Content);

        //            manageHistory.SaveHistory(_chatHistory, userId);

        //            return new AskRequest()
        //            {
        //                UserId = userId,
        //                Msg = reply.Content,
        //            };
        //        }
        //    }

        //    public class AskRequest
        //    {
        //        public string Msg { get; set; }
        //        public string UserId { get; set; }
        //    } 
        #endregion



        private Kernel kernel;
        private readonly ManageHistory manageHistory;
        public ChatController(IConfiguration _configuration, Kernel _kernel, ManageHistory _manageHistory)
        {
            kernel = _kernel;
            manageHistory = _manageHistory;
        }


        [HttpPost("store")]
        public async Task<string> Store([FromForm] List<IFormFile> files)
        {
            List<Data> docs = new List<Data>();
            var allchunks = new List<string>();
            foreach (var file in files)
            {
                documentPdf.DownloadPDF(file);
                
                var doc = documentPdf.loadDocument(file.FileName);

                var lines = TextChunker.SplitPlainTextLines(doc.Content, 100);

                allchunks = TextChunker.SplitPlainTextParagraphs(lines, 300, overlapTokens: 80);


                var embeddingservice = kernel.GetRequiredService<ITextEmbeddingGenerationService>("openaiembedding");
                var vectorstore = kernel.GetRequiredService<VectorStore>();
               
                var collection = vectorstore.GetCollection<Guid, DataChunk>("dbVector");
                await collection.EnsureCollectionExistsAsync();



                foreach (var chunk in allchunks)
                {
                    var vector = await embeddingservice.GenerateEmbeddingAsync(chunk);
                    await collection.UpsertAsync(new DataChunk()
                    {
                        Id = Guid.NewGuid(),
                        Content = chunk,
                        Source = doc.Source,
                        Metadata = doc.Metadata,
                        embeddingcontent = vector
                    }); 
                }

            }

            return "sucessfully added";
        }


        [HttpPost("search")]
        public async Task<Response> SearchRAG([FromForm] string prompt, [FromForm] string convid = null)
        {
            var embeddingservice = kernel.GetRequiredService<ITextEmbeddingGenerationService>("openaiembedding");
            var vectorstore = kernel.GetRequiredService<VectorStore>();
            var promptvector = await embeddingservice.GenerateEmbeddingAsync(prompt);
            var collection = vectorstore.GetCollection<Guid, DataChunk>("dbVector");

            var chunks = await collection.SearchAsync(promptvector, top: 2).ToListAsync();
            
            var chat = kernel.GetRequiredService<IChatCompletionService>("openApi");

            ChatHistory history;

            if (convid == null)
            {
                convid = Guid.NewGuid().ToString();
                history = new ChatHistory();
            }
            else
            {
                history = manageHistory.loadHistory(convid);
            }
            if (history.Count == 0)
            {
                string context = "";
                foreach (var chunk in chunks)
                {
                    context += chunk.Record.Content;
                }
               string systemprompt = @$"answer the question user input based on the 
               following context:{context} only not any external resources";
                history.AddSystemMessage(systemprompt);
            }
            history.AddUserMessage(prompt);
            var reducer = new ChatHistorySummarizationReducer(chat, targetCount: 3, thresholdCount: 8);
            ChatHistory newhistory = await history.ReduceAsync(reducer, new CancellationToken());
            var response = await chat.GetChatMessageContentAsync(newhistory);
            newhistory.AddAssistantMessage(response.Content);
            manageHistory.SaveHistory(newhistory , convid);
            return new Response()
            {
                content = response.Content,
                convid = convid,
            };
        }


    }
    public class Response
    {
        public string content { get; set; }
        public string convid { get; set; }


    }
}