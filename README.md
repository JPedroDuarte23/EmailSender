# EmailSender - Função AWS Lambda para Envio de E-mails

## 📖 Sobre o Projeto

**EmailSender** é uma função serverless desenvolvida em .NET 8 para rodar na AWS Lambda. Sua principal responsabilidade é processar eventos de compra bem-sucedida e enviar um e-mail de confirmação para o cliente final.

Este projeto é um componente essencial em uma arquitetura orientada a eventos, desacoplando a notificação por e-mail do processo principal de pagamento.

## ✨ Arquitetura e Funcionamento

A função opera de forma assíncrona, seguindo um fluxo orientado a eventos:

1.  **Evento de Checkout**: Após um checkout ser concluído com sucesso no microserviço de pagamento (`fiap-srv-payment`), uma mensagem contendo os detalhes da compra é publicada em um tópico **AWS SNS** (Simple Notification Service).
2.  **Fila de Mensagens**: Uma fila **AWS SQS** (Simple Queue Service) está inscrita neste tópico SNS. Ela recebe e armazena a mensagem de forma durável, garantindo que nenhuma notificação seja perdida.
3.  **Ativação da Lambda**: A função `EmailSender` é configurada para ser acionada (`triggered`) sempre que uma nova mensagem chega à fila SQS.
4.  **Processamento e Envio**:
      - A Lambda lê a mensagem da fila.
      - Ela extrai os dados do comprador, como nome, e-mail e o valor total da compra (`UserName`, `UserEmail`, `TotalPrice`).
      - Utilizando o **AWS SES V2** (Simple Email Service), a função constrói e envia um e-mail de confirmação formatado em HTML para o endereço de e-mail do cliente.
      - Logs detalhados são registrados no CloudWatch para monitoramento.

Este design garante que o sistema seja resiliente e escalável, já que o processo de envio de e-mails não impacta a performance do serviço de pagamento.

## 🚀 Tecnologias Utilizadas

  - **.NET 8**: Framework de desenvolvimento da função.
  - **AWS Lambda**: Plataforma de computação serverless onde a função é executada.
  - **AWS SQS (Simple Queue Service)**: Utilizado como gatilho (trigger) para a função, fornecendo as mensagens a serem processadas.
  - **AWS SES V2 (Simple Email Service)**: Serviço utilizado para o envio dos e-mails de confirmação.
  - **AWS SDK for .NET**: Para interagir com os serviços da AWS de forma programática.

## ⚙️ Configuração e Deploy

A função é projetada para ser implantada como um pacote `.zip` na AWS Lambda. O arquivo `aws-lambda-tools-defaults.json` contém as configurações padrão para o deploy via AWS Toolkit for Visual Studio ou CLI:

  - **`function-name`**: `fiap-send-email-purchase`
  - **`function-handler`**: `EmailSender::EmailSender.Function::FunctionHandler`
  - **`function-role`**: O IAM Role associado, que deve ter permissões para ler da fila SQS e enviar e-mails via SES.

### Pré-requisitos para o Deploy

  - [AWS CLI](https://aws.amazon.com/cli/) configurada.
  - [.NET Core Global Tool for AWS Lambda](https://github.com/aws/aws-extensions-for-dotnet-cli).
  - Um perfil da AWS configurado em sua máquina local.

### Passos para o Deploy via CLI

1.  **Instale a ferramenta global da AWS Lambda (se ainda não tiver):**

    ```bash
    dotnet tool install -g Amazon.Lambda.Tools
    ```

2.  **Navegue até a pasta do projeto `EmailSender` e execute o comando de deploy:**

    ```bash
    cd EmailSender
    dotnet lambda deploy-function
    ```

    A CLI utilizará as configurações do arquivo `aws-lambda-tools-defaults.json` para realizar o deploy.
