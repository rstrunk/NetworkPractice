# Audio System

## Overview

The audio system is a decoupled, event-driven pipeline for spatial and UI sound in NetworkPractice. Subsystems never touch `AudioManager` directly — they post events into `AudioService`, which acts as a thread-safe mailbox. `AudioManager` drains that mailbox once per frame and handles playback.

```
Simulation / Physics / Network
        │
        ▼
  AudioService.Post(...)       ← thread-safe queue
        │
        ▼
  AudioManager.Update(...)     ← drains queue each frame
        │
        ▼
  SoundEffectInstance          ← MonoGame playback
```

---

## Event Types

| Type | Description |
|---|---|
| `StaticListener` | Non-spatial sound. Full volume regardless of position. Menu clicks, global music. |
| `StaticSpatial` | Spatial sound anchored to a fixed world position. Environment emitters, machinery. |
| `TrackingSpatial` | Spatial sound that follows an entity each frame. Footsteps, engine loops. |
| `StopTracking` | Stops a looping `TrackingSpatial` sound for a specific entity. |
| `StopStatic` | Stops a looping `StaticSpatial` sound by emitter ID. |
| `StopStaticListener` | Stops a looping `StaticListener` sound by sound ID. |

---

## Posting Events

All events are created via static factory methods on `AudioEvent` and posted via `AudioService.Post()`.

### UI Sound (non-spatial)

```csharp
// One-shot
AudioService.Post(AudioEvent.StaticListener("menu_click"));

// Looping
AudioService.Post(AudioEvent.StaticListener("ambient_music", looping: true));

// Stop a looping UI sound
AudioService.Post(AudioEvent.StopStaticListener("ambient_music"));
```

### Static Spatial Sound

A static emitter is anchored to a fixed world position. Provide an explicit `emitterId` for any emitter you intend to stop later.

```csharp
// One-shot at a world position
AudioService.Post(AudioEvent.StaticSpatial("explosion", position));

// Looping with an explicit emitter ID
AudioService.Post(AudioEvent.StaticSpatial("waterfall", position, emitterId: "waterfall_lvl1", looping: true));

// Stop the looping emitter
AudioService.Post(AudioEvent.StopStatic("waterfall", emitterId: "waterfall_lvl1"));
```

> **Note:** If no `emitterId` is provided, the system generates one from the position (`"x_y"` rounded to 2 decimal places). This is a convenience for fire-and-forget sounds — do not rely on it for emitters you need to stop programmatically.

### Tracking Spatial Sound

A tracking emitter follows an entity's position every frame. The entity must exist in `WorldState` for the sound to play.

```csharp
// One-shot at an entity's current position
AudioService.Post(AudioEvent.TrackingSpatial("impact", entityId));

// Looping — follows the entity each frame
AudioService.Post(AudioEvent.TrackingSpatial("engine_loop", entityId, looping: true));

// Stop the looping sound
AudioService.Post(AudioEvent.StopTracking("engine_loop", entityId));
```

---

## Spatial Audio Behaviour

Volume, pan, and pitch are calculated automatically by `AudioCalculator` based on the listener's position (the local player) and the emitter's position.

| Property | Behaviour |
|---|---|
| **Volume** | Exponential drop-off from 1.0 at the listener to 0.0 at `maxHearingDistance` (default 800 units). |
| **Pan** | Linear stereo pan based on horizontal offset. Clamped to [-1.0, 1.0]. |
| **Pitch** | Stepped vertical cue. Source below listener: -0.15. Source above listener: +0.05. Dead zone of ±24 units around the listener's Y position. |

Sounds beyond `maxHearingDistance` are not played at all — `AudioManager` discards them before creating any instance.

---

## Duplicate Loop-Start Policy

If a looping event is posted for a sound that is already playing, **it is silently ignored** across all emitter types. This protects against redundant posts from reconciliation ticks or repeated state changes.

To restart a looping sound, post a stop event first, then re-post the start:

```csharp
AudioService.Post(AudioEvent.StopTracking("engine_loop", entityId));
AudioService.Post(AudioEvent.TrackingSpatial("engine_loop", entityId, looping: true));
```

---

## Registering Sound Assets

All sound assets are loaded in `AudioRegistry.LoadAllContent()`. Add an entry for each sound ID your game uses:

```csharp
public void LoadAllContent(ContentManager content)
{
    _soundBank.Add("menu_click",    content.Load<SoundEffect>("Audio/UI/click"));
    _soundBank.Add("engine_loop",   content.Load<SoundEffect>("Audio/Effects/engine"));
    _soundBank.Add("waterfall",     content.Load<SoundEffect>("Audio/Effects/waterfall"));
}
```

Sound IDs are plain strings. By convention, use `snake_case`. If `AudioManager` receives an event for an unregistered sound ID, it silently skips it — no crash, no playback.

---

## Scene Transitions

Call `AudioService.Clear()` when transitioning between scenes or resetting the server room. This drains any queued events that were posted before the transition and prevents them from playing in the new scene.

Note that `Clear()` only empties the queue — it does not stop sounds that are already playing. If you have active loops that should not carry over, stop them explicitly before clearing.

---

## Architecture Notes

- `AudioService` is a static class and globally accessible. Any subsystem can post events without holding a reference to `AudioManager`.
- `AudioManager` is the only class that should call `AudioService.TryDequeue()`.
- `AudioEvent` is a `readonly record struct`. All construction goes through the static factory methods — do not use the default constructor.
- Spatial loop cleanup is automatic. If a tracking sound's entity is removed from `WorldState`, the sound is stopped and disposed on the next frame.
