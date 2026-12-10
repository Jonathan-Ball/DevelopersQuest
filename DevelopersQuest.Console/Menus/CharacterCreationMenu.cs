//using DevelopersQuest.Console.Character;
//using DevelopersQuest.Console.Renderer;
//using DevelopersQuest.Core.Character;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Text.Json;

//namespace DevelopersQuest.Console.Menus
//{
//    public class CharacterCreationMenu
//    {
//        private readonly CharacterCreationRenderer _renderer;

//        public CharacterCreationMenu()
//        {
//            _renderer = new CharacterCreationRenderer();
//        }

//        public Player? Run()
//        {
//            System.Console.Clear();

//            System.Console.ForegroundColor = ConsoleColor.Yellow;
//            System.Console.WriteLine("==========================================");
//            System.Console.WriteLine("          CHARACTER CREATION");
//            System.Console.WriteLine("==========================================");
//            System.Console.WriteLine();

//            System.Console.ResetColor();

//            System.Console.Write("Enter character name: ");

//            string? name = System.Console.ReadLine();

//            if (string.IsNullOrWhiteSpace(name)) return null;

//            var creator = new CharacterCreator();

//            var attributes = Enum.GetValues<Character.Attribute>();

//            int selectedIndex = 0;

//            while (true)
//            {
//                _renderer.Render(creator, selectedIndex);

//                var key = System.Console.ReadKey(true).Key;

//                switch (key)
//                {
//                    case ConsoleKey.UpArrow:
//                        selectedIndex--;
//                        if (selectedIndex < 0)
//                            selectedIndex = attributes.Length - 1;
//                        break;
//                    case ConsoleKey.DownArrow:
//                        selectedIndex++;
//                        if (selectedIndex >= attributes.Length)
//                            selectedIndex = 0;
//                        break;
//                    case ConsoleKey.RightArrow:
//                        creator.IncreaseStat(attributes[selectedIndex]);
//                        break;
//                    case ConsoleKey.LeftArrow:
//                        creator.DecreaseStat(attributes[selectedIndex]);
//                        break;
//                    case ConsoleKey.Enter:
//                        if (creator.CanConfirm()) return creator.Save();
//                        break;
//                    case ConsoleKey.Escape:
//                        return null;
//                }
//            }
//        }
//    }
//}
