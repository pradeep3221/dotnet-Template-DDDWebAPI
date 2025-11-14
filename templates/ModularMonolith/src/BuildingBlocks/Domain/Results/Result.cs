namespace BuildingBlocks.Domain.Results {
    public class Result<T> {
        public T Value { get; }
        public bool IsSuccess { get; }
        public string Error { get; }
        // ...existing code...
    }
}
