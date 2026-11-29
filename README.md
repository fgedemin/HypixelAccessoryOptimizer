# Hypixel Accessory Optimizer

A Windows Forms desktop calculator that searches for the highest-damage accessory reforge distribution (`Forceful`, `Itchy`, `Godly/Zealous`, `Strong`) across all rarities (`Common` through `Legendary`), supporting:

- Target Critical Chance goal (`CritGoal`)
- Combat level & weapon enchantment modifiers
- Red Claw accessory tiers & Day/Night Crystals
- **Tarantula Helmet** *(using the pre-patch double-scaling bug)* and **Mastiff Armor + Shaman/Pooch Sword**

## Target Game Version

Built for **Hypixel SkyBlock `v0.7.2` – `v0.7.5`**

## Prerequisites & Build

- Windows with **.NET Framework 4.8** Developer Pack
- Visual Studio (or MSBuild + NuGet restore for `WindowsUI/packages.config`)

Open `HypixelAccessoryOptimizer.sln`, restore NuGet packages, and build/run the `WindowsUI` startup project.

## Usage

1. Equip your target armor, clear potion effects, and remove **all** accessories from your Inventory and Accessory Bag (including Piggy Bank).
2. Hold your main weapon, open `/sbmenu`, and enter your base **Strength**, **Critical Chance**, **Critical Damage**, **Weapon Damage**, and **Combat Level**.
3. Count your **unique** accessories by rarity (only one per accessory family: Talisman / Ring / Artifact).
4. Select applicable weapon enchantments, **Red Claw** tier, **Day/Night Crystals**, **Tarantula Helmet**, or **Mastiff Armor** (base health), then set your **Crit Chance Goal**.
5. Click **Generate**. Results show the optimal reforge counts per rarity, total stats, and crit/non-crit damage with a toggle to compare with vs. without accessories.

## Project Structure

- `AccessoryReccomendator/` — Core reforge tables, stars-and-bars combination generator, and damage formula
- `ETRCalculator/` — Sliding-window estimated time remaining calculator
- `WindowsUI/` — An interactable user interface in WinForms

## Known Limitations

Preserved as-is to reflect the original December 2019 implementation:

- **Combinatorial brute force:** Evaluates a 5-deep Cartesian product across rarities single-threaded with a `BigInteger` counter in the inner loop. With 20+ accessories, combinations scale into tens of billions and can take minutes to hours.
- **Enchantment quirks:** Mutually exclusive UI groups prevent stacking compatible enchants (`First Strike` + `Execute`, `Cubism` + `Ender Slayer`); `First Strike` overcounts by `+25%` (`25 * level + 25`); `Snipe` (20–29 block bonus) is labeled as `Aiming`; `Execute` assumes 50% missing enemy HP.

## License

Licensed under the [MIT License](LICENSE).
