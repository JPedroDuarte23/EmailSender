using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using Amazon.SimpleEmailV2;
using Amazon.SimpleEmailV2.Model;
using System.Text.Json;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EmailSender;

public class Function
{
    private readonly IAmazonSimpleEmailServiceV2 _sesClient;

    public Function()
    {
        _sesClient = new AmazonSimpleEmailServiceV2Client();
    }

    public async Task FunctionHandler(SQSEvent sqsEvent, ILambdaContext context)
    {
        foreach (var message in sqsEvent.Records)
        {
            await ProcessMessageAsync(message, context);
        }
    }

    private async Task ProcessMessageAsync(SQSEvent.SQSMessage message, ILambdaContext context)
    {
        context.Logger.LogInformation($"A processar a mensagem: {message.Body}");

        try
        {
            var snsMessage = JsonDocument.Parse(message.Body);
            var checkoutDataJson = snsMessage.RootElement.GetProperty("Message").GetString();

            var checkoutData = JsonDocument.Parse(checkoutDataJson!);
            var userEmail = checkoutData.RootElement.GetProperty("UserEmail").GetString();
            var userName = checkoutData.RootElement.GetProperty("UserName").GetString();
            var totalPrice = checkoutData.RootElement.GetProperty("TotalPrice").GetDouble();

            var request = new SendEmailRequest
            {
                FromEmailAddress = "lol.jaypy@gmail.com",
                Destination = new Destination
                {
                    ToAddresses = new List<string> { userEmail }
                },
                Content = new EmailContent
                {
                    Simple = new Message
                    {
                        Subject = new Content { Charset = "UTF-8", Data = "Confirmação da sua compra!" },
                        Body = new Body
                        {
                            Html = new Content
                            {
                                Charset = "UTF-8",
                                Data = $"<h1>Olá, {userName}!</h1><p>Obrigado pela sua compra no valor de <strong>${totalPrice}</strong>.</p><p>A sua biblioteca de jogos foi atualizada.</p>"
                            }
                        }
                    }
                }
            };

            context.Logger.LogInformation($"A enviar e-mail de confirmação para {userEmail}...");
            await _sesClient.SendEmailAsync(request);
            context.Logger.LogInformation("E-mail enviado com sucesso!");

        }
        catch (Exception ex)
        {
            context.Logger.LogError($"Erro ao processar a mensagem: {ex.Message}"); 
            throw;
        }
    }
}