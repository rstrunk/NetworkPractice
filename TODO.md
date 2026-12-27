# To-do

## Now

### Get single-player running on SessionManager

Done when:

* I can press S, walk and jump, and hear both sounds.

## Next

### Get hosting working on SessionManager

Done when:

* I can press H, leave the lobby, and walk and jump as I can on main.

Start at: GameSession.cs

Notes:

* Nothing polls for network events on this branch yet. Decide who should do it when the host is also a player.

### Merge SessionManager into main

Done when:

* main contains the work and builds.
* Single-player and hosting both still work on main.

Notes:

* Test joining on main before merging. If it works there, it has to work on SessionManager too.

### Replace entity type strings with the EntityTypes enum

Done when:

* Entity types are referred to by the enum rather than strings.

Start at: SpawnEntity in ServerSimulation.cs

Notes:

* Create a separate branch when I'm ready to write the first code.
* This is about entity types (what kind it is), not entity IDs (which one it is).

### Build in a JSON file reader

Done when:

* The game reads a sample file and spawns the world accordingly.

Start at: The December 20 chat with Claude about JSON scenario files

Notes:

* Decide how the file should be laid out.
* The file should contain world dimensions, including grid size and number of floors.
* It should be able to spawn the requested players, structures, etc.
* Create a sample file.

### Make walls and pits appear in the game

Done when:

* Walls and pits can be created from a JSON file.
* I'm stopped by a wall and fall into a pit.

Start at: WorldFeatureSystem.cs

Notes:

* The methods that create these features exist, but the game never creates WorldFeatureSystem.

## Parked

### Get joining working

Waiting because: I need to test it on main first. The result decides whether this comes before or after the merge.

Notes:

* Send the world grid over the network.
* Move the client to playing when the server says it's ready.

### Decide whether entity coordinates mark the head or the feet

Waiting because: SessionManager needs to be merged first. This must be decided before safe spawning and world generation.

### Spawn players in safe, random positions

Waiting because: it needs walls and pits in the game, and a decision on head or feet coordinates.

Notes:

* FindSpawnPosition never ends if every column on a floor is blocked.
* It returns the top of the floor, which puts the player inside it if coordinates mark the head.
* Use one seeded Random, passed in.
* Replace the hardcoded positions in ServerSimulation.

### Start and stop feature sounds

Waiting because: it needs walls and pits in the game.

Notes:

* Sounds should play when a feature is spawned and stop when it disappears.

### Create features on everyone's computer, not just the host's

Waiting because: it needs walls and pits in the game, and joining.

### Set up proper world generation

Waiting because: it needs walls and pits in the game.

Notes:

* Includes spawn points and dividing the world into regions.
* Split this into smaller tasks before starting.

### Lobby features

Waiting because: multiplayer needs a lot of work first.

### Decide whether definitions should be read-only

Waiting because: nothing depends on it yet.

Notes:

* This would stop anything from changing them by accident.
