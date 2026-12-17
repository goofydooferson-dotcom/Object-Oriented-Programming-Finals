# Cube Collector

A simple 3D Unity game. You move a blue cube with WASD or the arrow keys and try to eat 10 green apples to win, while red cubes chase you and purple spike traps hurt you. Apples give health back; if your health reaches 0 it's game over, and R restarts the game.

## Step 1 roles
- **Main character** = `Player` (the blue cube you control with the keyboard)
- **Protected value** = `Health` (guarded between 0 and maxHealth; `IsAlive`, `HasWon` and `IsPlaying` are calculated properties)
- **Decreases it** = `Enemy` (red cube that chases you) and `Spike` (purple trap that stays in place)
- **Increases it** = `Apple` (green sphere, heals and adds 1 to the score)
- **Data class** = `ItemInfo(name, amount)`, created with `new` in `Interactable`

## Step 2: inheritance
- **Base class** = `Interactable : MonoBehaviour`
  - has the shared touch code (`OnTriggerEnter`, `GetComponent<Player>()`) written once
  - has `protected` fields the children use (`info`, `target`)
  - has the virtual method `protected virtual void Apply(Player player)` (default: jump to a new place)
- **Child classes** (each overrides `Apply`):
  - `Apple` → heals, adds an apple, then calls `base.Apply()` to move
  - `Enemy` → deals damage, then calls `base.Apply()` to jump away (also chases the player)
  - `Spike` → deals damage and does **not** call `base.Apply()`, so it stays in place
