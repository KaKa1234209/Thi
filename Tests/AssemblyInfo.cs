using NUnit.Framework;

// Bật chạy song song theo từng Test Fixture (class) cho toàn bộ assembly (Câu 4)
[assembly: Parallelizable(ParallelScope.Fixtures)]
