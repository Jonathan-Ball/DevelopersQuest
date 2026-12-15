using System.Numerics;
using DevelopersQuest.Core.Extensions;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Consumables;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;
using Raylib_cs;

namespace DevelopersQuest.Desktop.UI.Screens.Overlays
{
    /// <summary>
    /// Read-only detail view of one inventory item.
    /// Left: name (in rarity ink), rarity + kind, description.
    /// Right: properties (bonuses or effects) and facts (weight, value, quantity).
    /// The dimming, panel, title and × close come from OverlayScreen.
    /// </summary>
    public sealed class ItemInspectionOverlay : OverlayScreen
    {
        private static readonly Vector2 PanelSize = new(1300f, 820f);

        private const float ColumnGap = 60f;
        private const float LeftShare = 0.52f;   // left column gets 52% of the content width

        private readonly InventoryItem _entry;
        private readonly IReadOnlyList<string> _propertyLines;   // built once - the item doesn't change while open

        public ItemInspectionOverlay(InventoryItem entry, ScreenStack stack, UiTheme theme)
            : base("Inspect", PanelSize, stack, theme)
        {
            _entry = entry;
            _propertyLines = BuildPropertyLines(entry.Item);
        }

        protected override void RenderContent()
        {
            Item item = _entry.Item;

            float leftWidth = ContentArea.Width * LeftShare - ColumnGap / 2f;
            float rightX = ContentArea.X + ContentArea.Width * LeftShare + ColumnGap / 2f;
            float rightWidth = ContentArea.X + ContentArea.Width - rightX;
            float bottom = ContentArea.Y + ContentArea.Height;

            // --- Left column: identity + description ---
            float y = ContentArea.Y;

            Theme.DrawTextWrapped(item.Name ?? "Unnamed item",
                new Rectangle(ContentArea.X, y, leftWidth, 130f), 52f, Theme.ForRarity(item.Rarity), TextStyle.Title);
            y += 130f;

            Theme.DrawText($"{item.Rarity} {KindOf(item)}", new(ContentArea.X, y), 32f, Theme.InkFaded);
            y += 65f;

            if (!string.IsNullOrWhiteSpace(item.Description))
                Theme.DrawTextWrapped(item.Description, new Rectangle(ContentArea.X, y, leftWidth, bottom - y), 34f, Theme.Ink);

            // Faint divider between the columns.
            float dividerX = rightX - ColumnGap / 2f;
            Raylib.DrawLineEx(new(dividerX, ContentArea.Y), new(dividerX, bottom), 1f, Theme.HoverBand);

            // --- Right column: properties ---
            y = ContentArea.Y;
            Theme.DrawText("Properties", new(rightX, y), 30f, Theme.GoldLeaf, TextStyle.Title);
            y += 55f;

            if (_propertyLines.Count == 0)
            {
                Theme.DrawText("No special properties.", new(rightX, y), 30f, Theme.InkFaded);
            }
            else
            {
                foreach (var line in _propertyLines)
                {
                    Theme.DrawText(line, new(rightX, y), 32f, Theme.Ink);
                    y += 44f;
                }
            }

            // --- Right column: facts, pinned to the bottom ---
            var facts = new List<(string Label, string Value)>
            {
                ("Weight", $"{item.Weight:0.0} kg"),
                ("Value", $"{item.Value} gold")
            };
            if (_entry.Quantity > 1)
            {
                facts.Add(("Quantity", _entry.Quantity.ToString()));
                facts.Add(("Total weight", $"{item.Weight * _entry.Quantity:0.0} kg"));
            }

            float factY = bottom - facts.Count * 42f;
            foreach (var (label, value) in facts)
            {
                Theme.DrawText(label, new(rightX, factY), 30f, Theme.InkFaded);
                float valueWidth = Theme.MeasureText(value, 30f).X;
                Theme.DrawText(value, new(rightX + rightWidth - valueWidth, factY), 30f, Theme.Ink);
                factY += 42f;
            }
        }

        // --- Text building (presentation only - reads Core data, changes nothing) ---------

        /// <summary>One line per bonus (equipment) or effect (consumables). Type patterns pick the right lists.</summary>
        private static IReadOnlyList<string> BuildPropertyLines(Item item) => item switch
        {
            EquipmentItem equipment =>
            [
                .. equipment.BonusCombatStatModifiers.Select(m => FormatBonus(m.ModifierValue, m.ModifierType, m.Target.GetDescription())),
                .. equipment.BonusAttributeModifiers.Select(m => FormatBonus(m.ModifierValue, m.ModifierType, m.Target.GetDescription()))
            ],
            Consumable consumable => consumable.Effects.Select(FormatEffect).ToList(),
            _ => []
        };

        // "+10 Attack Damage", "+10% STRENGTH", "-5 Armour"
        private static string FormatBonus(double value, ModifierType type, string target)
        {
            string sign = value >= 0 ? "+" : "";
            string amount = type == ModifierType.Percentage ? $"{value:0.#}%" : $"{value:0.#}";
            return $"{sign}{amount} {target}";
        }

        // "Restore Health: 40", "Poison: 50 for 30 seconds"
        private static string FormatEffect(ItemEffect effect)
        {
            string text = $"{effect.Type.GetDescription()}: {effect.Amount:0.#}";
            return effect.DurationSeconds > 0 ? $"{text} for {effect.DurationSeconds:0.#} seconds" : text;
        }

        private static string KindOf(Item item) => item switch
        {
            Weapon => "Weapon",
            Armor => "Armour",
            Accessory => "Accessory",
            Consumable => "Consumable",
            _ => "Item"
        };
    }
}