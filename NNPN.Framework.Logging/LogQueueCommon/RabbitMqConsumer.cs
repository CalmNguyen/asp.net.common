using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;

namespace NNPN.Framework.Logging.DoLog
{
    public class RabbitMqConsumer
    {
        private readonly IModel _model;
        private readonly QueueingBasicConsumer _queue;

        public RabbitMqConsumer(IConnection conn, string queueName)
        {
            _model = conn.CreateModel();
            _model.BasicQos(0, 50, false);
            _queue = new QueueingBasicConsumer(_model);
            _model.BasicConsume(queueName, false, _queue);
        }

        public void ProcessMessage<T>(int timeout, Action<T> handler)
        {
            while (true)
            {
                BasicDeliverEventArgs msg = _queue.Queue.Dequeue();
                var message = Encoding.UTF8.GetString(msg.Body);
                T deserialized = JsonConvert.DeserializeObject<T>(message);
                handler(deserialized);
                _model.BasicAck(msg.DeliveryTag, false);
            }
        }
    }
}