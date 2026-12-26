# The original visual scripts

Mage was my first game, and all of its logic was built with Unity Visual Scripting. The game now runs on C#,
but every original graph is kept here: the assets themselves, and a picture of each one in [Images](Images).

## Opening the original project

The git tag `visual-scripting-original` is the finished 2024 version, before any C#. To get it as its own folder:

```
git worktree add ../Mage-VisualScripting visual-scripting-original
```

Then open `Mage-VisualScripting` with Unity 2022.3 and double-click any graph.

## What each graph became

| Graph | What it did | Now |
| --- | --- | --- |
| [playerMovement](Images/playerMovement.svg) | Walking, jumping, slow motion, R to restart | `PlayerMovement2D`, `SlowMotion`, `PlayerLife` |
| [shoot](Images/shoot.svg) | Aimed at the mouse, drew the rune, cast the fireball | `PlayerShooting` |
| [fireball](Images/fireball.svg), [destroyFireball](Images/destroyFireball.svg) | Flew towards the mouse and exploded on contact | `Fireball` |
| [Spike Death](Images/Spike%20Death.svg) | Reloaded the level on touching an obstacle | `PlayerLife` |
| [vsDraggable](Images/vsDraggable.svg) | Dragged a platform with the mouse | `DraggablePlatform` |
| [disableDraggable](Images/disableDraggable.svg) | Switched a platform off on jump or contact, then back on | `DraggablePlatform` |
| [inhibitDraggable](Images/inhibitDraggable.svg) | Same, but stayed off while an inhibitor existed | `DraggablePlatform` (Blocked By Inhibitors) |
| [fallingDraggable](Images/fallingDraggable.svg) | Same, and dropped once the inhibitor was gone | `DraggablePlatform` (Falls When Unblocked) |
| [target](Images/target.svg) | Destroyed an inhibitor when hit | `Inhibitor` |
| [destructableBlocks](Images/destructableBlocks.svg) | Made a block fall when hit by a fireball | `DestructibleBlock` |
| [finishPoint](Images/finishPoint.svg), [nextLevel](Images/nextLevel.svg) | Reached the exit, faded, loaded the next level | `LevelExitTrigger2D`, `SceneTransitionManager` |
| [dontDestroy](Images/dontDestroy.svg) | Kept the game manager between levels | `GameManager` |
| [ambience](Images/ambience.svg) | Played a random ambience clip every 18 seconds | `AmbiencePlayer` |
| [soundTrigger](Images/soundTrigger.svg) | Played a sound once when walked through | `SoundTrigger` |
| [textFade](Images/textFade.svg) | Faded out the level hints | `FadingHint` |

Some objects had their own graph stored inside the scene instead of in a file:

| Graph | What it did | Now |
| --- | --- | --- |
| Level 3 blocks ([1](Images/Level%203%20-%20Destructable%20Block.svg), [2](Images/Level%203%20-%20Destructable%20Block%20%281%29.svg)) | Fell through the floor for a moment before turning solid | `DestructibleBlock` (Ghost Time) |
| Sound triggers in [level 3](Images/Level%203%20-%20Sound%20Trigger.svg), [level 5](Images/Level%205%20-%20Sound%20Trigger.svg), level 6 ([1](Images/Level%206%20-%20Sound%20Trigger.svg), [2](Images/Level%206%20-%20Sound%20Trigger%20%281%29.svg)) | The voices and the heartbeat | `SoundTrigger` |
| [Death border in the last scene](Images/End%20-%20Death%20border.svg) | Quit the game | `QuitBorder` |

Not used in the finished game, so they have no C# version:
[movablePlatform](Images/movablePlatform.svg) and [gcMovingPlat2](Images/gcMovingPlat2.svg) (moving platforms),
[gcMovingPlat](Images/gcMovingPlat.svg), [Background](Images/Background.svg), [disableTest](Images/disableTest.svg),
[finishPoint 2](Images/finishPoint%202.svg), [fireballAnimation](Images/fireballAnimation.svg),
[invisibleDisabler](Images/invisibleDisabler.svg), [offAnimator](Images/offAnimator.svg),
[vsDraggableOLD](Images/vsDraggableOLD.svg).
