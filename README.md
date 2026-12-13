# Cube Collector

A simple 3D Unity game. You move a blue cube with WASD or the arrow keys and try to eat 10 green apples to win, while red cubes chase you and take away your health. Apples give health back; if your health reaches 0 it's game over, and R restarts the game.

## Roles
- **Main character** = `Player` (the blue cube you control with the keyboard)
- **Protected value** = `Health` (guarded between 0 and maxHealth; `IsAlive`, `HasWon` and `IsPlaying` are calculated properties)
- **Decreases it** = `Enemy` (red cube that chases the player and deals damage on touch)
- **Increases it** = `Pickup` (green apple, heals and adds 1 to the score on touch, then moves to a new place)
- **Data class** = `Collectible(name, points)`, created with `new` in `Pickup`
