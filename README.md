# Quasimorph Extra Deployment Checks

![thumbnail icon](media/thumbnail.png)

Just deployed on a mission to find that the merc wasn't reloaded from the previous mission's "unload all"? 

This mod includes optional loadout checks to the deployment window.

When deploying, the confirmation window will be shown if any of the optional checks below fail. Long warnings can be scrolled with the mouse wheel, scrollbar, or the game's controller scroll input.

# Configuration

This mod supports MCM.  The config can be changed in the Mods menu or directly in the config file.

The configuration file will be created on the first game run and can be found at `%AppData%\..\LocalLow\Magnum Scriptum Ltd\Quasimorph_ModConfigs\QM_ExtraDeployChecks\config.json`.

|Name|Description|Config Key| Default|
|--|--|--|--|
|Empty Inventory|The game's default check.  Checks if the merc's inventory is completely empty.|CheckEmptyInventory|true|
|Empty Backpack|Checks if there are no items in the backpack|CheckEmptyBackpack|true|
|Extra Reloads|Checks if any weapon does not have a matching stack of ammo in inventory.|CheckExtraReloads|true|
|Partially Loaded Weapons|Checks if a weapon is not fully loaded.  Ex:  12 out of 24 rounds|CheckPartiallyLoadedWeapons|true|
|Armor Slot Empty|Checks if any armor slot is not filled.  Head, body, legs, feet|CheckArmorSlotNotFilled|true|
|Weapon Slot Empty|Checks if any weapon slot is not filled.  Head, body, legs, feet|CheckWeaponSlotNotFilled|true|
|Food in Inventory|Checks if there is food in the inventory|CheckFoodInInventory|true|

# Support
If you enjoy my mods and want to buy me a coffee, check out my [Ko-Fi](https://ko-fi.com/nbkredspy71915) page.
Thanks!

# Source Code
Source code is available on GitHub at https://github.com/NBKRedSpy/QM_ExtraDeployChecks

# Change Log
https://github.com/NBKRedSpy/QM_ExtraDeployChecks/blob/main/CHANGELOG.md

# Credits
* Special thanks to Crynano for his excellent Mod Configuration Menu. 
