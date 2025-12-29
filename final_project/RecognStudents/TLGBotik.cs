using AForge.WindowsForms;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace NeuralNetwork1
{
    class TLGBotik
    {
        public Telegram.Bot.TelegramBotClient botik = null;

        private BaseNetwork perseptron = null;

        private AForge.WindowsForms.Controller controller;
        private AForge.WindowsForms.FeatureConfig featureConfig;

        private string[] classLabels;

        public delegate string TalkToAIML(string phrase, Telegram.Bot.Types.User tlgUsr);

        private TalkToAIML talk;

        public TLGBotik(AForge.WindowsForms.Controller ctrl, TalkToAIML talkTo)
        {
            controller = ctrl;
            featureConfig = new AForge.WindowsForms.FeatureConfig
            {
                Mode = AForge.WindowsForms.FeatureMode.Zoning,
                InputSize = 32,
                ZoningGrid = 10
            };
            talk = new TalkToAIML(talkTo);

            var key = System.IO.File.ReadAllText("..\\..\\TGToken.txt");
            botik = new TelegramBotClient(key);
            botik.OnMessage += OnMessage;
        }

        async Task OnMessage(Message msg, UpdateType type)
        {
            if (msg.Text == "/start")
            {
                var result = talk("СТАРТ", msg.From);
                await botik.SendMessage(msg.Chat, result);
            }
            else if (msg.Type == MessageType.Photo)
            {
                var fileId = msg.Photo.Last().FileId;
                var fileInfo = await botik.GetFile(fileId);
                var filePath = fileInfo.FilePath;

                using (var stream = new MemoryStream())
                {
                    await botik.DownloadFile(filePath, stream);
                    stream.Position = 0;
                    var img = Image.FromStream(stream) as Bitmap;

                    await controller.ProcessImage(img);
                    var pred = controller.PredictCurrent(featureConfig);

                    if (pred == BrandType.Undef)
                    {
                        await botik.SendMessage(msg.Chat, "Не могу понять, что за буква");
                    }
                    else
                    {
                        var result = talk(pred.ToString(), msg.From);
                        await botik.SendMessage(msg.Chat, $"Не уверен, но напоминает: {pred}\n{result}");
                    }
                }
            }
            else if (msg.Type == MessageType.Text)
            {
                var result = talk(msg.Text, msg.From);
                await botik.SendMessage(msg.Chat, result);
            }
            else
            {
                var result = talk("Никогда ничего подобного не видел", msg.From);
                await botik.SendMessage(msg.Chat, result);
            }
        }

    }
}
