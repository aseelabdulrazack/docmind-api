using System.ComponentModel.DataAnnotations.Schema;
using Pgvector;

namespace DocMind.Api.Models;
public class Document
{
    [Column("Id")]
    public int Id { get; set; }

    [Column("Filename")]
    public string Filename { get; set; } = string.Empty;

    [Column("Content")]
    public string Content { get; set; } = string.Empty;

    [Column("Embedding")]
    public Vector? Embedding { get; set; }
}
