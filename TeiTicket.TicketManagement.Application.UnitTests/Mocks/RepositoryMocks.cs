using Moq;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Application.UnitTests.Mocks
{
    public class RepositoryMocks
    {
        public static Mock<IAsyncRepository<Category>> GetCategoryRepository()
        {
            var concertedGuid = Guid.Parse("99a6342d-6a05-4031-be59-65fdc3fc8014");
            var musicalGuid = Guid.Parse("7431793a-6a6b-49c3-a621-fb8f8e73cd51");
            var playGuid = Guid.Parse("14714ba9-882f-4f2c-91cd-30089ddc9ba2");
            var conferenceGuid = Guid.Parse("d7b17583-1a70-439b-a393-fd0cce8acef0");
    

            var categories = new List<Category>
            {
                new Category
                {
                    CategoryId = concertedGuid,
                    Name = "Concerts"
                },

               new Category
               {
                    CategoryId = musicalGuid,
                    Name = "Musics"
               },
                new Category
                {
                    CategoryId = playGuid,
                    Name = "Plays"
                },
                new Category
                {
                    CategoryId = conferenceGuid,
                    Name = "Conferences"
                },

            };

            var mockCategoryRepository = new Mock<IAsyncRepository<Category>>();
            mockCategoryRepository.Setup(repo => repo.ListAllAsync()).ReturnsAsync(categories);

            mockCategoryRepository.Setup(repo => repo.AddAsync(It.IsAny<Category>())).ReturnsAsync(
                (Category category) =>
                {
                    categories.Add(category);
                    return category;
                });

            return mockCategoryRepository;
        }

        public static Mock<ICategoryRepository> GetCategoryRepositoryWithEvent()
        {
            var concertedGuid = Guid.Parse("99a6342d-6a05-4031-be59-65fdc3fc8014");
            var musicalGuid = Guid.Parse("7431793a-6a6b-49c3-a621-fb8f8e73cd51");
            var playGuid = Guid.Parse("14714ba9-882f-4f2c-91cd-30089ddc9ba2");
            var conferenceGuid = Guid.Parse("d7b17583-1a70-439b-a393-fd0cce8acef0");

            var categories = new List<Category>
    {
        new Category
        {
            CategoryId = concertedGuid,
            Name = "Concerts",
            // Adding mock events here
            Events = new List<Event>
            {
                new Event
                {
                    EventId = Guid.Parse("cf93f8f3-0bd5-45bd-b576-bff501378ff4"),
                    Name = "Musical Concert Rapper Night Show",
                    Price = 6500,
                    Artist = "Pako Hustler",
                    Date = DateTime.Now.AddMonths(6),
                    CategoryId = concertedGuid
                }
            }
        },
        new Category { CategoryId = musicalGuid, Name = "Musics", Events = new List<Event>() },
        new Category { CategoryId = playGuid, Name = "Plays", Events = new List<Event>() },
        new Category { CategoryId = conferenceGuid, Name = "Conferences", Events = new List<Event>() },
    };

            // Note: Use ICategoryRepository if your method "GetCategoriesWithEvents" 
            // is defined there. If it's just ListAllAsync, use IAsyncRepository.
            var mockCategoryRepository = new Mock<ICategoryRepository>();

            // Mocking the specific method used for "List with Events"
            mockCategoryRepository.Setup(repo => repo.GetCategoriesWithEvent(It.IsAny<bool>()))
                .ReturnsAsync(categories);

            // Standard list mock
            mockCategoryRepository.Setup(repo => repo.ListAllAsync()).ReturnsAsync(categories);

            mockCategoryRepository.Setup(repo => repo.AddAsync(It.IsAny<Category>())).ReturnsAsync(
                (Category category) =>
                {
                    categories.Add(category);
                    return category;
                });

            return mockCategoryRepository;
        }


    }
}
