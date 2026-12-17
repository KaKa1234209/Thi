using NUnit.Framework;

<<<<<<< HEAD
// Giới hạn số worker chạy song song để tránh tạo quá nhiều ChromeDriver cùng lúc.
[assembly: LevelOfParallelism(4)]
=======
// Bật chạy song song theo từng Test Fixture (class) cho toàn bộ assembly (Câu 4)
[assembly: Parallelizable(ParallelScope.Fixtures)]
>>>>>>> 0b2009b9afeac7f37c97e6b3ff7ea8b29630d79a
