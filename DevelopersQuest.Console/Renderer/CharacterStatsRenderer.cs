//using DevelopersQuest.Console.Character;
//using DevelopersQuest.Console.Stats;
//namespace DevelopersQuest.Console.Renderer
//{
//    public class CharacterStatsRenderer
//    {
//        public void Render(Player player, CombatStats stats, int selectedIndex)
//        {
//            System.Console.Clear();

//            System.Console.ForegroundColor = ConsoleColor.DarkYellow;
//            System.Console.WriteLine("==========================================");
//            System.Console.WriteLine("       WELCOME TO DEVELOPERS QUEST");
//            System.Console.WriteLine("==========================================");
//            System.Console.WriteLine();

//            RenderCharacterHeader(player);

//            System.Console.WriteLine();

//            RenderCombatStats(stats);

//            System.Console.WriteLine();

//            RenderBaseAttributes(player);

//            System.Console.WriteLine();

//            RenderEquipment();

//            System.Console.WriteLine();
//            RenderControls();
//        }

//        private void RenderCharacterHeader(Player player)
//        {
//            System.Console.ForegroundColor = ConsoleColor.Yellow;
//            System.Console.WriteLine($"CHARACTER: {player.Name.ToUpper()}");
//            System.Console.ResetColor();
//        }

//        private void RenderCombatStats(CombatStats stats)
//        {
//            System.Console.WriteLine("------------------------------------------------------");
//            System.Console.ForegroundColor = ConsoleColor.Cyan;
//            System.Console.WriteLine("COMBAT STATISTICS");
//            System.Console.ResetColor();

//            System.Console.WriteLine();

//            System.Console.WriteLine($"HEALTH           : {stats.MaxHealth} / {stats.MaxHealth}");
//            System.Console.WriteLine($"ATTACK DAMAGE    : {stats.AttackDamage} (Physical damage)");
//            System.Console.WriteLine($"ABILITY POWER    : {stats.AbilityPower} (Magical damage)");
//            System.Console.WriteLine($"ARMOUR           : {stats.Armor} (Physical defence)");
//            System.Console.WriteLine($"MAGIC RESISTANCE : {stats.MagicResistance} (Magical defence)");
//        }

//        private void RenderBaseAttributes(Player player)
//        {
//            System.Console.WriteLine("------------------------------------------------------");
//            System.Console.ForegroundColor = ConsoleColor.Cyan;
//            System.Console.WriteLine("BASE ATTRIBUTES");
//            System.Console.ResetColor();

//            System.Console.WriteLine();

//            System.Console.WriteLine($"{"ATTRIBUTE",-25} VALUE");
//            System.Console.WriteLine("--------------------------------------");

//            foreach (var attribute in player.BaseAttributes.Attributes)
//            {
//                System.Console.WriteLine($"{attribute.Key,-25} {attribute.Value}");
//            }
//        }

//        private void RenderEquipment()
//        {
//            System.Console.WriteLine("------------------------------------------------------");
//            System.Console.ForegroundColor = ConsoleColor.Cyan;
//            System.Console.WriteLine("EQUIPMENT");
//            System.Console.ResetColor();

//            System.Console.WriteLine();

//            System.Console.WriteLine($"{"Weapon",-20} Iron Sword");
//            System.Console.WriteLine($"{"Armour",-20} Leather Armour");
//            System.Console.WriteLine($"{"Accessory",-20} Empty");
//        }

//        private void RenderControls()
//        {
//            System.Console.WriteLine("======================================================");
//            System.Console.ForegroundColor = ConsoleColor.DarkGray;
//            System.Console.WriteLine("[I] Inventory   [C] Character   [E] Equipment   [ESC] Back");
//            System.Console.ResetColor();
//            System.Console.WriteLine("======================================================");
//        }
//    }
//}
