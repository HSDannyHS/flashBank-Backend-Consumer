using Confluent.Kafka;
using FlashBank.Application.DTO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlashBank.Application.Interfaces;

namespace FlashBank.Infrastructure.Kafka.Messaging
{
    public class KafkaConsumer : BackgroundService
    {
        private readonly KafkaOptions _opcionesKafka;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        //private readonly ILogger<TransactionInitiatedConsumerWorker> _logger;

        public KafkaConsumer(
            IOptions<KafkaOptions> opcionesKafka,
            IServiceScopeFactory serviceScopeFactory
            )
        {
            _opcionesKafka = opcionesKafka.Value;
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            ValidarOpciones();
            return Task.Run(() => Consumir(stoppingToken), stoppingToken);
        }

        private void Consumir(CancellationToken cancellationToken)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = _opcionesKafka.ServidoresBootstrap,
                GroupId = _opcionesKafka.ConsumerGroupTransacciones,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true,
                SecurityProtocol = ParseSecurityProtocol(_opcionesKafka.ProtocoloSeguridad),
                SaslMechanism = ParseSaslMechanism(_opcionesKafka.MecanismoSasl),
                SaslUsername = _opcionesKafka.UsuarioSasl,
                SaslPassword = _opcionesKafka.ContrasenasSasl
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
            consumer.Subscribe(_opcionesKafka.TopicoTransactionInicio);
            Console.WriteLine("Escuchando topico...");

            //_logger.LogInformation(
            //    "Consumer TransactionInitiated escuchando topic {Topic} con groupId {GroupId}",
            //    _opcionesKafka.TopicoTransactionInicio,
            //    _opcionesKafka.ConsumerGroupTransacciones);

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(cancellationToken);
                    if (string.IsNullOrWhiteSpace(result?.Message?.Value))
                    {
                        continue;
                    }

                    var evento = JsonSerializer.Deserialize<TransactionRecordDTO>(result.Message.Value);
                    if (evento is null)
                    {
                        //_logger.LogWarning("Se recibio un mensaje vacio o invalido en el topic {Topic}", _opcionesKafka.TopicoTransactionInicio);
                        continue;
                    }

                    using var scope = _serviceScopeFactory.CreateScope();
                    var procesador = scope.ServiceProvider.GetRequiredService<IKafkaConsumer>();

                    procesador.ProcessConsumerInitAsync(evento, cancellationToken).GetAwaiter().GetResult();
                    Console.WriteLine("Evento: " + evento);
                    //_logger.LogInformation(
                    //    "TransactionInitiated procesada. SagaId: {SagaId}, TransactionId: {TransactionId}",
                    //    evento.SagaId,
                    //    evento.TransactionId);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (ConsumeException ex)
                {
                    //_logger.LogError(ex, "Error de consumo Kafka: {Reason}", ex.Error.Reason);
                }
                catch (JsonException ex)
                {
                    //_logger.LogError(ex, "No se pudo deserializar el mensaje TransactionInitiated.");
                }
                catch (Exception ex)
                {
                    //_logger.LogError(ex, "Error al procesar el mensaje TransactionInitiated.");
                }
            }

            consumer.Close();
        }

        private void ValidarOpciones()
        {
            if (string.IsNullOrWhiteSpace(_opcionesKafka.ServidoresBootstrap))
            {
                throw new InvalidOperationException("Kafka.ServidoresBootstrap es requerido.");
            }

            if (string.IsNullOrWhiteSpace(_opcionesKafka.TopicoTransactionInicio))
            {
                throw new InvalidOperationException("Kafka.TopicoTransactionInicio es requerido.");
            }

            if (string.IsNullOrWhiteSpace(_opcionesKafka.ConsumerGroupTransacciones))
            {
                throw new InvalidOperationException("Kafka.ConsumerGroupTransacciones es requerido.");
            }
        }

        private static SecurityProtocol ParseSecurityProtocol(string value)
        {
            return Enum.TryParse<SecurityProtocol>(value, true, out var parsed)
                ? parsed
                : SecurityProtocol.SaslSsl;
        }

        private static SaslMechanism ParseSaslMechanism(string value)
        {
            return Enum.TryParse<SaslMechanism>(value, true, out var parsed)
                ? parsed
                : SaslMechanism.Plain;
        }
    }
}