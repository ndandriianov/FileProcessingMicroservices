using DTOs;
using FileAnalysis.Entities;

namespace FileAnalysis.UseCases;

public static class Mappings
{
    public static ResultDto ToDto(this AnalysisResult result) => new ResultDto(
        Id: result.Id,
        WordCount: result.WordCount,
        SymbolCount: result.SymbolCount,
        CloudReceivedSuccessfully: result.CloudLocation.Length > 0
    );
}