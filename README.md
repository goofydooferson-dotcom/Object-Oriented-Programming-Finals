# Cube Collector

A simple 3D Unity game. You move a blue cube with WASD or the arrow keys. Red cubes (enemies) take away your health, and green spheres (apples) give health back. If your health reaches 0, the game is over.

## Roles
- **Main character** = `Player` (the blue cube you control with the keyboard)
- **Protected value** = `Health` (guarded between 0 and maxHealth; `IsAlive` is the calculated property)
- **Decreases it** = `Enemy` (red cube, deals damage on touch)
- **Increases it** = `Pickup` (green sphere, heals on touch and disappears)
- **Data class** = `Collectible(name, points)`, created with `new` in `Pickup`
