using Microsoft.Extensions.DependencyInjection;

namespace Belchikov_453501.Application;

public static class DbInitializer
{
    public static async Task Initialize(IServiceProvider services)
    {
        var unitOfWork = services.GetRequiredService<IUnitOfWork>();
        await unitOfWork.DeleteDataBaseAsync();
        await unitOfWork.CreateDataBaseAsync();

        // Adding sets
        var set1 = new SushiSet("Токио Дрифт", 450, DateTime.Now);
        var set2 = new SushiSet("Самурайский Пир", 310, DateTime.Now.AddDays(-1));
        var set3 = new SushiSet("Веганская Гармония", 660, DateTime.Now.AddHours(-5));

        await unitOfWork.SushiSetRepository.AddAsync(set1);
        await unitOfWork.SushiSetRepository.AddAsync(set2);
        await unitOfWork.SushiSetRepository.AddAsync(set3);

        await unitOfWork.SaveAllAsync();

        // Adding items
        // 2. Добавляем предметы в Набор №1 (4 предмета)
        var random = new Random();
        string[] names1 = ["Филадельфия Классик", "Калифорния с крабом", "Острый лосось", "Ролл с авокадо"];
        for (int i = 0; i < 4; i++)
        {
            var item = new SushiSetItem(new Sushi(names1[i], Math.Round(random.NextDouble() * 100) + 200, i % 2 == 0),
                random.Next(2, 19));
            item.AddToSet(set1.Id); // Привязываем к ID первого сета
            await unitOfWork.SushiSetItemRepository.AddAsync(item);
        }

        // 3. Добавляем предметы в Набор №2 (6 предметов)
        string[] names2 =
            ["Дракон Унаги", "Креветка Темпура", "Маки с тунцом", "Чука ролл", "Запеченный окунь", "Икура Гункан"];
        for (int i = 0; i < 6; i++)
        {
            var item = new SushiSetItem(new Sushi(names2[i], Math.Round(random.NextDouble() * 100) + 200, i % 2 == 0),
                random.Next(2, 19));
            item.AddToSet(set2.Id);
            await unitOfWork.SushiSetItemRepository.AddAsync(item);
        }

        // 4. Добавляем предметы в Набор №3 (3 предмета)
        string[] names3 = ["Манго-ролл", "Огуречный маки", "Тофу нигири"];
        for (int i = 0; i < 3; i++)
        {
            var item = new SushiSetItem(new Sushi(names3[i], Math.Round(random.NextDouble() * 100) + 200, i % 2 == 0),
                random.Next(2, 19));
            item.AddToSet(set3.Id);
            await unitOfWork.SushiSetItemRepository.AddAsync(item);
        }

        await unitOfWork.SaveAllAsync();
    }
}