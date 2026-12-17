using NUnit.Framework;

// Giới hạn số worker chạy song song để tránh tạo quá nhiều ChromeDriver cùng lúc.
[assembly: LevelOfParallelism(4)]
