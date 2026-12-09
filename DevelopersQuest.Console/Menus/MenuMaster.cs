namespace DevelopersQuest.Console.Menus
{
    public class MenuMaster
    {
        public MainMenu MainMenu { get; set; } = new MainMenu();
        public LoadCharacterMenu LoadCharacterMenu { get; set; } = new LoadCharacterMenu();
        public CharacterCreationMenu CharacterCreationMenu { get; set; } = new CharacterCreationMenu();
        public CharacterStatMenu CharacterInventoryMenu { get; set; } = new CharacterStatMenu();
    }
}