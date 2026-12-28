# Fighter

# Overview

A 1v1 local multiplayer game

A fun fighter where each round you choose your abilities and bind them to the controller.

## Gameplay

Winning rounds: string several attacks together within a certain time between attacks to win a round.

Before rounds you select your abilities, perhaps you can change at any time or maybe only round loser can change to counter

Roguelike style where items can be selected in between rounds to help

Abilities and items to be chosen may be limited to only a few and you add them each round

## Levels

Each level type will be the same main background but with different platform configurations \(e.g. forest background with trees etc and you would play x rounds here for the whole game but with platforms in different places and maybe differing foreground graphics\)

Perhaps players can make their own levels

### Themes

Forest

Carnival

Gutters?

Beach

## Theme - Micro Melee?

Choose a micro-organism, each will have several starting moves but you can choose to absorb certain ‘spores’ at the end of each round which will give abilities \(rogue-like mode\)

May be the same ability pool for all, or each organism may have their own set to choose from

### Tardigrade - close combat wrestler

Bite - melee attack

Grapple - hold opponent for a moment, gives time for other cooldowns to finish? or opponents cooldowns don’t recover while grappled? i.e. you can attack, grapple, then attack again if time for cooldowns reset

Leap - lunge forward and grapple opponent or get away to escape

Slam - throw opponent to the ground, may stun or put them into fallen state

Trip - sweep the legs, fallen opponent

Roll - roll around quickly but can’t attack

Curl up - defensive mode, reflects ranged attacks

### Hydra - mid range fighter

Lash - strikes far forward with its tentacles

Bind - target stuck in place

Trip - grab and take the ankles from opponent making them fall

Flick - knock opponent back to keep distance

Helicopter - launch upwards with spinning attack

Chainsaw - drag self along the ground with tentacles like a wheel damaging opponent

### Bacteriophage - highly mobile with dashing attacks and traps

Inject - land on top of opponent and grab with legs to inject DNA \(could have multiple effects e.g. invert controllers, slow cooldown, temp removal of ability etc.\)

Kick - knock opponent away

Headbutt - knock opponent down

Fly - fly lunar lander style

Wall climb - climb walls or hang upside-down under platforms

DNA trap - similar to injecting DNA but a trap that is activated on touching or remotely detonated

## Abilities

### Melee strikes

Jab \(short melee punches that can be made in quick succession - get close and blast a few rapidly - no knockback or stifle effects\)

Kick \(long horizontal knockback\)

Uppercut \(very high knockback\)

Headbutt \(knockdown\)

Long strike \(longer melee attack but slower\)

Thorns \(auto melee damage for burst\)

Growing strike \(starts very short range but increases with each hit over course of round / rounds\)

Weapon you tap to recharge?

AOE blast \(emit flames or something in a sphere around you\)

### Ranged attacks

Shoot \(projectile moves in a straight line\)

Arrow \(fire an arrow over an arc - pullback and aim\)

Flying headbutt - surge forward headfirst damaging opponents along the way, hold down to charge a longer surge?

Lay trap \(damage / ensare / slow / knock etc\)

Remote trap \(trap as above but remotely activated by player with same button\)

Harpoon \(think Scorpion in MK - could have tap button to reel in and potential to get stuck\)

Spear \(or other projectile - thrown and picked up to use again instead of CD - if hit it lodges in opponent offering a hit until dislodged by other damage i.e. hit with spear then the next combat interaction will start with one hit already there\)

Flamethrower \(temporary fire burns any who touch\)

Fire a cannister that causes the opponent to leave a trail of something harmful \(acid?\) behind them, so that if they retreat they will be damaged

Robot Kiwi - deploy a robot kiwi to fight for you, you are frozen and vulnerable while you control it, use it to try and peck opponent, limited life span

### Movement

Dash \(quick but short distance\)

Double jump \(like the first jump - goes further than dash - binds to existing jump key\)

Teleport \(move in one direction a long distance\)

Dodge \(unhittable for a moment\)

Ninja rope \(probably not\) / grappling hook

Swap \(positions with other player\)

Tether \(temporarily tie yourself to opponent so they can’t run away - but neither can you\! - might be elastic?\)

### Ability

Shield \(directional, control with R stick? breaks on impact and cooldown starts?\)

Parry

Bubble shield \(temp immunity\)

Clone \(split into two identical, close moves mirrored to input but no damage\)

Rage \(activate to temporarily do double damage\)

Force push \(repel opponent, no damage\)

Ability that resets other cooldowns \(maybe just use it or maybe hit opponent to work?\)

Reflector \(projectiles\)

Pocket sand \(blind nearby opponent\)

Gravity pull \(attract nearby opponent / objects\)

Invisibility \(temporary invis, possibly some indicator like footsteps?\)

Smoke bomb - can’t see, reduces hit chance?

Sneezing powder - blow powder onto opponent, they will randomly sneeze for a bit, which interrupts their movement and actions

Summon - a familiar will fight for you for a short period

## Items

Items are not picked up in-game, they are chosen after x rounds and are a modifier for the player or existing abilities \(e.g. health or increase range etc\)

### Player

- Survive another hit
- Hits regenerate over time / striking opponent
- Increased move speed

### Abilities

- Additional damage \(every x strike does additional damage\)
- Reduced cooldown for abilities
- Longer range
- Faster attacks?
- Inflict ‘slow’ on opponents
- Attacks have a chance to stun
- Hits over course of round build up an attack

## Prototype

### Gameplay

- [x] Headbutt
- [x] Shoot
- [x] Scoring system
- [x] Scrolling level setup menus
- [x] Switch between ability categories
- [x] Round system
- [x] Dynamic population of menus
- [x] World template so different levels can be added
- [ ] Stunned state
- [x] Add sound effects
- [ ] Blood stains on environment
- [ ] Implement directional attacks
- [ ] Implement AI for solo mode?

### Graphics

- [ ] Finish parallax \(near trees\)
- [ ] Main screen art
- [ ] Button art
- [ ] HUD art
- [x] Headbutt animation
- [x] Shoot animation

### UI

- [ ] Main menu screen
- [ ] Ability selection screen
- [ ] Settings screen
- [ ] Level setup
- [ ] HUD for P2
- [ ] HUD for score

## To-do

- [ ] Finish Tackle
- [ ] Finish Tardigrade animations
- [ ] Animations for hydra / virus
- [ ] Add lighting
- [ ] Swamp background

## To do before demo

- [x] Fix dash
- [x] Dash particles
- [x] Fix run animation
- [x] Jump particles
- [x] Round based system
- [x] Implement at least 5 of each ability type
- [x] Rogue-like implementation?
- [x] Ledge climbing
- [x] UI graphics
- [x] Implement some sound effects
- [x] Music \(at least one song\)
- [x] Level system so different layouts can be added to level manager
- [x] Add at least 3 levels of a biome

