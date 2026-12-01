# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
There are about a million problems I could talk about so far with this game, but one of the most memorable was the animations, and wiring all of that up. I'm much stronger at the coding side of the game design, so working with the Unity assets is usually the biggest hurdle. My first attempt at it I was able to get the Jump animation to play, but that was it. So, I remembered from class that the first thing to do was look at the animator and start button mashing while the game is running, and I did that, only to see my Any State was wired directly to PlayerIdle. I deleted that, aaaaand nothing.

It was at this point where I really knew things were messed up, so I started checking every arrow and animation. I spent probably half an hour screwing around with those settings before realizing that it couldn't possibly be in the animator, so I checked my code. Sure enough, my worst enemy: Capitalization. Both my kick and walk animations were capitalized differently, and that totally bricked it. If I had to have a takeaway from that whole fiasco it's that even if coding is my strong suit, I'm still (VERY) prone to typos, so always check those first since they're easy fixes once you catch them.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
Game looks really good! Only thing I would say is that the jump animation is sort of delayed (not activating immediately off the ground), so maybe check the animation clip to see if there's a delay :).

#### Report 2
Nice game! The only real "bug" I found is that the player can sort of stick to the walls, but I think that is just a part of the game engine. No real flaws :P

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
