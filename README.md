# Mage

A small 2D puzzle platformer where you move the platforms yourself. My first game, made in Unity.

## Controls

| | Mouse and keyboard | Gamepad |
| --- | --- | --- |
| Move | A / D or arrow keys | Left stick |
| Jump (also switches platforms off for a few seconds) | Space | A |
| Move a platform | Drag it with the left mouse button | |
| Cast a fireball | Right click or F | Right trigger |
| Slow motion | Middle click or Q | Left trigger |
| Restart the level | R | Start |

Aiming and dragging need a mouse.

## Working on it

Open the project with Unity 6000.3. You can press Play from any level.

- **Build for the browser:** choose **Mage > Build for itch.io**. It needs the Web Build Support module and creates `Builds/Mage-itch.zip`.
- **Run the tests:** open **Window > General > Test Runner**, then run the Play Mode tests. They play through the real levels.

### Uploading to itch.io

Upload `Mage-itch.zip` and tick **This file will be played in the browser**. Under **Embed options** choose
**Embed in page** and **Manually set size**, enter 960 x 540, and turn on the **Fullscreen button**. Auto-detect size does not
work with this game's web page. Remove older uploads, so that itch.io cannot run the wrong one.

## The original visual scripts

The game was first built entirely with Unity Visual Scripting. Those graphs are kept, with pictures, in
[Archive/VisualScripting](Archive/VisualScripting/README.md).

## Credits

- Sounds from [tgstation](https://github.com/tgstation/tgstation), [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/)
- Cavern background by Luis Zuno ([@ansimuz](https://ansimuz.itch.io)), CC0
- 16x16 Dungeon Tileset by [0x72](https://0x72.itch.io)
- Comic Runes font by [Adrian Candela](https://www.behance.net/takuminokami)
