# Journal

## 12/26/2026

### Did

* Tested both Main and SessionManager branches.
* Got a status report from Claude.

### Learned

* The SessionManager branch crashes on the single player flow. This is because the footstep tracker is called but never created.
* On main, The jump sound isn't played when the player jumps. The jump works, but the sound doesn't play.

### Decided

* The SessionManager single player crash needs to be fixed before it can be merged because it does not crash on Main.

### Next steps

* Check out line 25 of GameSession.cs and determine why it is commented out. Then attempt to create the footstep manager.

## Earlier learning (Legacy format)

We're changing the WorldState to classes instead of structs. This is because we need to create independent snapshots of the world across time in order for a player's position to be able to be reconciled with the server's position.

Right now, if we keep using structs, the structs are copies, but the arrays inside of them are not. That means the structs change from snapshot to snapshot, but the arrays inside of them are all one shared array behind the scenes.

We're splitting NetworkManager so there are separate NetworkManager and PacketSerializer classes. Right now, NetworkManager knows way too much about the actual game itself. This means I couldn't use it elsewhere. With this change, I would change PacketSerializer and leave NetworkManager alone in a future project.
