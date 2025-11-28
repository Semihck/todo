using System;
using System.Collections.Generic;

namespace ConsoleToDoApp
{
    // Takım üyesi
    class TeamMember
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public TeamMember(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public override string ToString() => $"{Id} - {Name}";
    }

    // Kart büyüklüğü
    enum CardSize
    {
        XS = 1,
        S,
        M,
        L,
        XL
    }

    // Kart
    class Card
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public TeamMember AssignedPerson { get; set; }
        public CardSize Size { get; set; }

        public Card(string title, string content, TeamMember person, CardSize size)
        {
            Title = title;
            Content = content;
            AssignedPerson = person;
            Size = size;
        }

        public override string ToString()
        {
            return $"Başlık   : {Title}\n" +
                   $"İçerik   : {Content}\n" +
                   $"Kişi     : {AssignedPerson?.Name}\n" +
                   $"Büyüklük : {Size}";
        }
    }

    // Board sütunları
    enum Column
    {
        TODO = 1,
        IN_PROGRESS,
        DONE
    }

    // Board
    class Board
    {
        public List<Card> Todo { get; } = new List<Card>();
        public List<Card> InProgress { get; } = new List<Card>();
        public List<Card> Done { get; } = new List<Card>();

        public List<Card> GetColumn(Column col)
        {
            return col switch
            {
                Column.TODO => Todo,
                Column.IN_PROGRESS => InProgress,
                Column.DONE => Done,
                _ => Todo
            };
        }
    }

    // Tüm işlemler
    class BoardService
    {
        private readonly Board _board;
        private readonly List<TeamMember> _teamMembers;

        public BoardService()
        {
            _board = new Board();

            // Örnek takım üyeleri
            _teamMembers = new List<TeamMember>
            {
                new TeamMember(1, "Ali"),
                new TeamMember(2, "Ayşe"),
                new TeamMember(3, "Mehmet"),
                new TeamMember(4, "Zeynep")
            };

            // Örnek kartlar
            _board.Todo.Add(new Card("Login ekranı", "Login sayfası tasarlanacak", _teamMembers[0], CardSize.M));
            _board.InProgress.Add(new Card("Veritabanı", "Tablolar oluşturuluyor", _teamMembers[1], CardSize.L));
            _board.Done.Add(new Card("Analiz", "İş analizi tamamlandı", _teamMembers[2], CardSize.S));
        }

        public void ListBoard()
        {
            Console.WriteLine("\n\tTODO Line");
            Console.WriteLine("\t************************");
            PrintColumn(_board.Todo);

            Console.WriteLine("\n\tIN PROGRESS Line");
            Console.WriteLine("\t************************");
            PrintColumn(_board.InProgress);

            Console.WriteLine("\n\tDONE Line");
            Console.WriteLine("\t************************");
            PrintColumn(_board.Done);
        }

        private void PrintColumn(List<Card> column)
        {
            if (column.Count == 0)
            {
                Console.WriteLine("\tBoş");
                return;
            }

            foreach (var card in column)
            {
                Console.WriteLine($"\tBaşlık   : {card.Title}");
                Console.WriteLine($"\tİçerik   : {card.Content}");
                Console.WriteLine($"\tAtanan   : {card.AssignedPerson?.Name}");
                Console.WriteLine($"\tBüyüklük : {card.Size}");
                Console.WriteLine("\t---");
            }
        }

        public void AddCard()
        {
            Console.Write("Başlık: ");
            string title = Console.ReadLine();

            Console.Write("İçerik: ");
            string content = Console.ReadLine();

            TeamMember person = SelectTeamMember();
            CardSize size = SelectCardSize();

            var card = new Card(title, content, person, size);
            _board.Todo.Add(card);

            Console.WriteLine("\nKart TODO kolonuna eklendi.");
        }

        public void DeleteCard()
        {
            Console.Write("Silmek istediğiniz kartın başlığını giriniz: ");
            string title = Console.ReadLine();

            if (TryFindCard(title, out var card, out var columnList))
            {
                columnList.Remove(card);
                Console.WriteLine("Kart silindi.");
            }
            else
            {
                Console.WriteLine("Aradığınız kriterlere uygun kart bulunamadı.");
            }
        }

        public void UpdateCard()
        {
            Console.Write("Güncellemek istediğiniz kartın başlığını giriniz: ");
            string title = Console.ReadLine();

            if (TryFindCard(title, out var card, out _))
            {
                Console.Write("Yeni başlık (boş bırakırsan değişmez): ");
                string newTitle = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newTitle))
                    card.Title = newTitle;

                Console.Write("Yeni içerik (boş bırakırsan değişmez): ");
                string newContent = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newContent))
                    card.Content = newContent;

                Console.Write("Atanan kişiyi değiştirmek ister misin? (E/H): ");
                string changePerson = Console.ReadLine()?.Trim().ToUpper();
                if (changePerson == "E")
                    card.AssignedPerson = SelectTeamMember();

                Console.Write("Kart büyüklüğünü değiştirmek ister misin? (E/H): ");
                string changeSize = Console.ReadLine()?.Trim().ToUpper();
                if (changeSize == "E")
                    card.Size = SelectCardSize();

                Console.WriteLine("Kart güncellendi.");
            }
            else
            {
                Console.WriteLine("Aradığınız kriterlere uygun kart bulunamadı.");
            }
        }

        public void MoveCard()
        {
            Console.Write("Taşımak istediğiniz kartın başlığını giriniz: ");
            string title = Console.ReadLine();

            if (!TryFindCard(title, out var card, out var currentColumn))
            {
                Console.WriteLine("Aradığınız kriterlere uygun kart bulunamadı.");
                return;
            }

            Console.WriteLine("\nBulunan Kart:");
            Console.WriteLine(card);

            Console.WriteLine("\nHangi kolona taşımak istiyorsunuz?");
            Console.WriteLine("(1) TODO");
            Console.WriteLine("(2) IN PROGRESS");
            Console.WriteLine("(3) DONE");
            Console.Write("Seçim: ");

            if (!int.TryParse(Console.ReadLine(), out int colChoice) ||
                colChoice < 1 || colChoice > 3)
            {
                Console.WriteLine("Geçersiz kolon seçimi.");
                return;
            }

            var targetColumn = _board.GetColumn((Column)colChoice);

            // aynı kolona taşıma durumu
            if (targetColumn == currentColumn)
            {
                Console.WriteLine("Kart zaten bu kolonda.");
                return;
            }

            currentColumn.Remove(card);
            targetColumn.Add(card);

            Console.WriteLine("Kart taşındı.");
        }

        private bool TryFindCard(string title, out Card card, out List<Card> columnList)
        {
            foreach (Column col in Enum.GetValues(typeof(Column)))
            {
                var list = _board.GetColumn(col);
                card = list.Find(c => string.Equals(c.Title, title, StringComparison.OrdinalIgnoreCase));
                if (card != null)
                {
                    columnList = list;
                    return true;
                }
            }

            card = null;
            columnList = null;
            return false;
        }

        private TeamMember SelectTeamMember()
        {
            while (true)
            {
                Console.WriteLine("\nTakım Üyeleri:");
                foreach (var member in _teamMembers)
                {
                    Console.WriteLine(member);
                }

                Console.Write("Atanacak kişi ID: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    var member = _teamMembers.Find(m => m.Id == id);
                    if (member != null)
                        return member;
                }

                Console.WriteLine("Geçersiz seçim, tekrar deneyiniz.");
            }
        }

        private CardSize SelectCardSize()
        {
            while (true)
            {
                Console.WriteLine("\nKart Büyüklüğü Seçiniz:");
                foreach (var value in Enum.GetValues(typeof(CardSize)))
                {
                    Console.WriteLine($"{(int)value} - {value}");
                }

                Console.Write("Seçim: ");
                if (int.TryParse(Console.ReadLine(), out int sizeInt) &&
                    Enum.IsDefined(typeof(CardSize), sizeInt))
                {
                    return (CardSize)sizeInt;
                }

                Console.WriteLine("Geçersiz seçim, tekrar deneyiniz.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var service = new BoardService();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== PROJE-2 : Console ToDo Uygulaması ===");
                Console.WriteLine("1 - Board Listele");
                Console.WriteLine("2 - Kart Ekle");
                Console.WriteLine("3 - Kart Sil");
                Console.WriteLine("4 - Kart Güncelle");
                Console.WriteLine("5 - Kart Taşı");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        service.ListBoard();
                        break;
                    case "2":
                        service.AddCard();
                        break;
                    case "3":
                        service.DeleteCard();
                        break;
                    case "4":
                        service.UpdateCard();
                        break;
                    case "5":
                        service.MoveCard();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        break;
                }

                Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                Console.ReadKey();
            }
        }
    }
}
