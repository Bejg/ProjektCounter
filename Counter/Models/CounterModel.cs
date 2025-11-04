namespace Counter.Models
{
    public class CounterModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Value { get; set; }
        public int InitialValue { get; set; }
        public string Color { get; set; }
        public void Reset()
        {
            Value = InitialValue;
        }
    }
}
