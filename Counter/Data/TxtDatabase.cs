
using Counter.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Counter.Data
{
    public class TxtDatabase
    {
        private readonly string _filePath;

        public TxtDatabase(string filePath)
        {
            _filePath = filePath;
        }

        public async Task<List<CounterModel>> GetCounters()
        {
            var counters = new List<CounterModel>();
            if (!File.Exists(_filePath))
            {
                return counters;
            }

            var lines = await File.ReadAllLinesAsync(_filePath);
            foreach (var line in lines)
            {
                var parts = line.Split(';');
                if (parts.Length == 5)
                {
                    counters.Add(new CounterModel
                    {
                        Id = int.Parse(parts[0]),
                        Title = parts[1],
                        Value = int.Parse(parts[2]),
                        InitialValue = int.Parse(parts[3]),
                        Color = parts[4]
                    });
                }
            }
            return counters;
        }

        public async Task<int> SaveCounter(CounterModel counter)
        {
            var counters = await GetCounters();
            if (counter.Id != 0)
            {
                var existingCounter = counters.FirstOrDefault(c => c.Id == counter.Id);
                if (existingCounter != null)
                {
                    existingCounter.Title = counter.Title;
                    existingCounter.Value = counter.Value;
                    existingCounter.InitialValue = counter.InitialValue;
                    existingCounter.Color = counter.Color;
                }
            }
            else
            {
                counter.Id = counters.Any() ? counters.Max(c => c.Id) + 1 : 1;
                counter.InitialValue = counter.Value;
                counters.Add(counter);
            }

            var lines = counters.Select(c => $"{c.Id};{c.Title};{c.Value};{c.InitialValue};{c.Color}");
            await File.WriteAllLinesAsync(_filePath, lines);

            return counter.Id;
        }

        public async Task<int> DeleteCounter(CounterModel counter)
        {
            var counters = await GetCounters();
            var counterToRemove = counters.FirstOrDefault(c => c.Id == counter.Id);
            if (counterToRemove != null)
            {
                counters.Remove(counterToRemove);
                var lines = counters.Select(c => $"{c.Id};{c.Title};{c.Value};{c.InitialValue};{c.Color}");
                await File.WriteAllLinesAsync(_filePath, lines);
                return 1;
            }
            return 0;
        }
    }
}
