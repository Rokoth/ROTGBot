using Microsoft.Extensions.Configuration;
using ROTGBot.Service;
using Moq;
using Telegram.BotAPI.GettingUpdates;
using Microsoft.Extensions.Logging;
using Telegram.BotAPI.AvailableTypes;

namespace XUnitTests
{
    public class TelegramMessageHandlerTests
    {
        private IConfiguration configuration;

        public TelegramMessageHandlerTests()
        {
            ConfigurationBuilder builder = new ConfigurationBuilder();
            builder.AddJsonFile("appsettings.json");
            configuration = builder.Build();
        }

        /// <summary>
        /// 0.0.22.2.4
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task HandleUpdates_Success_Async()
        {            
            var messageHandler = new Mock<IHandler<Message>>();
            var callbackHandler = new Mock<IHandler<CallbackQuery>>();
            var chatMemberHandler = new Mock<IHandler<ChatMemberUpdated>>();
            var logger = new Mock<ILogger<TelegramMessageHandler>>();

            messageHandler.Setup(s => s.Handle(It.IsAny<Message?>(), It.IsAny<CancellationToken>()))
                .Returns<Message?, CancellationToken>((message,token) => Task.FromResult<bool>(message != null));
            callbackHandler.Setup(s => s.Handle(It.IsAny<CallbackQuery?>(), It.IsAny<CancellationToken>()))
                .Returns<CallbackQuery?, CancellationToken>((message, token) => Task.FromResult<bool>(message != null));
            chatMemberHandler.Setup(s => s.Handle(It.IsAny<ChatMemberUpdated?>(), It.IsAny<CancellationToken>()))
                .Returns<ChatMemberUpdated?, CancellationToken>((message, token) => Task.FromResult<bool>(message != null));

            var tgMainService = new TelegramMessageHandler(
                logger.Object,
                messageHandler.Object,
                callbackHandler.Object,
                chatMemberHandler.Object);
            
            var result = await tgMainService.HandleUpdates(
            [
                new Update()
                {
                    Message = new Message() { },
                    UpdateId = 1
                }
            ], CancellationToken.None);

            Assert.True(result);
        }

        /// <summary>
        /// 0.0.22.2.5
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task HandleUpdates_Error1_Async()
        {
            var messageHandler = new Mock<IHandler<Message>>();
            var callbackHandler = new Mock<IHandler<CallbackQuery>>();
            var chatMemberHandler = new Mock<IHandler<ChatMemberUpdated>>();
            var logger = new Mock<ILogger<TelegramMessageHandler>>();

            messageHandler.Setup(s => s.Handle(It.IsAny<Message?>(), It.IsAny<CancellationToken>()))
                .Returns<Message?, CancellationToken>((message, token) => HandleMessage(message));
            callbackHandler.Setup(s => s.Handle(It.IsAny<CallbackQuery?>(), It.IsAny<CancellationToken>()))
                .Returns<CallbackQuery?, CancellationToken>((message, token) => Task.FromResult<bool>(message != null));
            chatMemberHandler.Setup(s => s.Handle(It.IsAny<ChatMemberUpdated?>(), It.IsAny<CancellationToken>()))
                .Returns<ChatMemberUpdated?, CancellationToken>((message, token) => Task.FromResult<bool>(message != null));

            var tgMainService = new TelegramMessageHandler(
                logger.Object,
                messageHandler.Object,
                callbackHandler.Object,
                chatMemberHandler.Object);

            var result = await tgMainService.HandleUpdates(
            [
                new Update()
                {
                    Message = new Message() { },
                    UpdateId = 1
                }
            ], CancellationToken.None);

            Assert.False(result);
        }

        private static Task<bool> HandleMessage(Message? message)
        {
            throw  new Exception("Throws message handle error");
        }
    }
}