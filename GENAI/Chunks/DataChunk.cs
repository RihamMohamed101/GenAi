using Microsoft.Extensions.VectorData;

namespace GENAI.Chunks
{
    public class DataChunk
    {
        [VectorStoreKey]

        public Guid Id { get; set; }
        [VectorStoreData]
        public string Content { get; set; }
        [VectorStoreData]
        public string Source { get; set; }
        [VectorStoreData]
        public string Metadata { get; set; }

        [VectorStoreVector(Dimensions: 1536)] 
        public ReadOnlyMemory<float> embeddingcontent { get; set; }
    }
}
