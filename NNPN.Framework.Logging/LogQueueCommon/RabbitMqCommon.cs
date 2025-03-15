using NNPN.Framework.Logging.Entities;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Collections.Generic;
using System.Text;

namespace NNPN.Framework.Logging.DoLog
{
    public class RabbitMqPublisher
    {
        private static IConnection _connection;
        private static IModel _model;
        public static object ObjLock = new object();
        public static string QueueName;

        public RabbitMqPublisher(IConnection conn, string queueName)
        {
            _connection = conn;
            _model = conn.CreateModel();
            RabbitMqPublisher.QueueName = queueName;
            _model.QueueDeclare(queueName, false, false, false, null);
            _model.QueueBind(queueName, "amq.direct", queueName);
        }

        public void PublishMessage(string routingKey, byte[] body)
        {
            lock (ObjLock)
            {
                ReConnect();
                var props = _model.CreateBasicProperties();
                props.DeliveryMode = 2;

                if (props.Headers == null)
                {
                    props.Headers = new Dictionary<string, object>();
                }

                _model.BasicPublish("amq.direct", routingKey, props, body);
            }
        }

        public static void PublishMessage(string routingKey, object obj)
        {
            lock (ObjLock)
            {
                ReConnect();
                var props = _model.CreateBasicProperties();
                props.DeliveryMode = 2;

                if (props.Headers == null)
                {
                    props.Headers = new Dictionary<string, object>();
                }

                var byteData = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(obj));
                _model.BasicPublish("amq.direct", routingKey, props, byteData);
            }
        }

        public static void PublishMessage(object obj)
        {
            lock (ObjLock)
            {
                ReConnect();
                var props = _model.CreateBasicProperties();
                props.DeliveryMode = 2;

                if (props.Headers == null)
                {
                    props.Headers = new Dictionary<string, object>();
                }

                var byteData = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(obj));
                _model.BasicPublish("amq.direct", ConstantValue.QueueName, props, byteData);
            }
        }

        public static void ReConnect()
        {
            if (!_connection.IsOpen || _model.IsClosed)
            {
                _connection = RabbitMqConnection.Current.GetConnection;
                _model = _connection.CreateModel();
                _model.QueueDeclare(QueueName, false, false, false, null);
                _model.QueueBind(QueueName, "amq.direct", QueueName);
            }
        }
    }
}