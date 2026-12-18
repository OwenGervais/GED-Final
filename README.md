## INFR 3110 - GED - Final
Owen Gervais - 100884566

## Singleton
My Singleton is used to store the current and high score. The base singleton is an abstract class and the score manager is build on top of that.

## Factory
No Factory implementation

## Observer
My Observer notifies listeners whenever the player takes damage. When the player does take damage, the Health UI will lose one life and one of two sounds will play.

## State
No State Implementation

## Dirty Flag
I'm sure I've got one in there somewhere. I only update the score text whenever the score changes, that's kind of a dirty flag.

## Object Pooling
Whenever a player or enemy shoots their projectile is taken from an object pool. The Projectile is tagged with either Enemy Bullet or Player Bullet depending on who shot it.
After a couple seconds the bullet is put back into the object pool and reused.

## Plug in
I've implemented the FMOD middleware into my project, using it to make sounds like firing, losing a life or getting hit.

## Credits:
https://github.com/OwenGervais/Starter-Scripts
https://github.com/OwenGervais/Game-Engine-Design
https://www.unitydesignpatterns.com/
