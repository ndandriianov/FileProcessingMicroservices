namespace DTOs;

public sealed record ResultDto(int Id, int WordCount, int SymbolCount, bool CloudReceivedSuccessfully);