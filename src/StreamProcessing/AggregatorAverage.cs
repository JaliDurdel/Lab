using Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;


namespace StreamProcessing
{
    public class AggregatorAverage : IStreamProcessingOperation<double, IotMessage<double>?>
    {
        private readonly ILogger<AggregatorAverage> logger;
        private readonly Queue<IotMessage<double>> queue = new();

        public AggregatorAverage(ILogger<AggregatorAverage> logger)
        {
            this.logger = logger;
        }

        public IotMessage<double>? HandleMessage(IotMessage<double> message)
        {
            queue.Enqueue(message);
            logger.LogInformation("QueueLength: {length}", queue.Count);

            if (queue.Count < 10)
            {
                return null;
            }

            double average = queue.Average(m => m.Message);
            queue.Clear();

            return new IotMessage<double>(average, DateTimeOffset.UtcNow, "aggregate");
        }
    }
}
