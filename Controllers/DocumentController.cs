using Microsoft.AspNetCore.Mvc;
using DocMind.Api.Data;
using DocMind.Api.Models;
using DocMind.Api.Services;
using Pgvector;
using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;


namespace DocMind.Api.Controllers;

public class QuestionRequest
{
    public string Question { get; set; } = string.Empty;
}

[ApiController]
[Route("api/[controller]")]
public class DocumentController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly GroqService _groq;
    private readonly EmbeddingService _embedding;

    public DocumentController(AppDbContext db, GroqService groq, EmbeddingService embedding)
    {
        _db = db;
        _groq = groq;
        _embedding = embedding;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        using var reader = new StreamReader(file.OpenReadStream());
        var content = await reader.ReadToEndAsync();

        var embeddingVector = await _embedding.GetEmbeddingAsync(content);

        var document = new Document
        {
            Filename = file.FileName,
            Content = content,
            Embedding = new Vector(embeddingVector)
        };

        _db.Documents.Add(document);
        await _db.SaveChangesAsync();

        return Ok(new { document.Id, document.Filename });
    }

    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] string question)
    {
        var questionEmbedding = await _embedding.GetEmbeddingAsync(question);
        var vector = new Vector(questionEmbedding);

        var results = await _db.Documents
            .OrderBy(d=> d.Embedding!.CosineDistance(vector))
            .Take(3)
            .Select(d => new
            {
                d.Id,
                d.Filename,
                d.Content,
                Distance = d.Embedding!.CosineDistance(vector)
            })
            .ToListAsync();

        return Ok(results);
    }

    [HttpPost("query")]
    public async Task<IActionResult> Query([FromBody] QuestionRequest request)
    {

        //step1 : embed the question
        var questionEmbedding =await _embedding.GetEmbeddingAsync(request.Question);
        var vector = new Vector(questionEmbedding);

        //step2 : find the most similar documents 
        var relavantDocs = await _db.Documents
            .OrderBy(d => d.Embedding!.CosineDistance(vector))
            .Take(3)
            .Select(d => new { d.Filename, d.Content })
            .ToListAsync();

        if (!relavantDocs.Any())
        {
            return Ok(new { answer = "No documents found to answer your question." });
        }

        //step3 : build context for the retrieved documents
        var context = string.Join("\n\n", relavantDocs.Select(d => $"Document: {d.Filename}\n{d.Content}"));

        //step4 : Send context + question to GROQ
        var prompt = $"""
                    You are a helpful assistant. Answer the User's question based ONLY on the provided documents. 
                    If the answer is not in the documents, say " I don't have enough information to answer that."

            Documents:
            {context}

            Question:
            {request.Question}

            Answer:
            """;

        var answer = await _groq.AskAsync(prompt);

        return Ok(new
        {
            answer,
            sources = relavantDocs.Select(d => d.Filename).ToList()
        });

    }


}


