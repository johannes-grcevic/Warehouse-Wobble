# Warehouse Wobble

Warehouse Wobble is a 3D physics-based stacking game built in **Unity (6000.7.1f1 / URP)** where players drag items from a moving conveyor belt and stack them onto a storage shelf without breaking fragile goods or letting the tower topple over.

This repository reflects the **Sprint 2 Game Enhancement and Completion** release (2-week / 10-working-day Agile/Scrum sprint), building on the Sprint 1 core gameplay prototype.

---

## Implemented Features

### Sprint 2 Additions
* **Shipment Flow & Economy**: A red shipment trigger button with a 3-second stability countdown (`00:03` → `00:01`) and a cash reward system (verified at `$50` upon completing a shipment).
* **HUD / User Interface**: On-screen overlays for the active stability timer and cash balance positioned to keep the shelf unobstructed.
* **Environmental Hazards**: Warehouse ventilation fan crosswinds, floor rumbles/vibrations, and heavy-on-fragile crushing mechanics (fragile items shatter under load).
* **Expanded Item Variety**: Gas cylinders, barrels, and cardboard boxes alongside the heavy, bouncy, and fragile physics categories.
* **Audio-Visual Polish**: Destruction VFX, camera shake on item break, and dedicated SFX for collisions, item breaks, and shipments.

### Retained from Sprint 1
* **Warehouse Environment**: A 3D warehouse scene with a fixed camera framing both the conveyor belt and storage shelf, plus ventilation fan environment elements.
* **Conveyor Belt System**: An animated conveyor belt that spawns items at the entry point and moves them along the track.
* **Physics Drag-and-Drop**: Mouse-driven manipulation integrated with Sprint 1 stacking and spawning.
* **Shelf Stacking**: Collision handling on the shelf and warehouse floor for stacking towers.
* **Positional Collision Audio**: Spatial impact audio triggered during item-to-item collisions.

---

## Controls

| Action | Input |
| :--- | :--- |
| Grab and drag an item | Hold Left Mouse Button |
| Drop an item | Release Left Mouse Button |
| Trigger shipment & stability check | Click Red Shipment Button |

---

## Core Architecture & Project Structure

The Unity project (`6000.7.1f1 / URP`) follows a modular folder layout (`Assets/Scripts`, `Assets/Prefabs`, `Assets/Audio`, `Assets/Materials`, `Assets/Scenes`, etc.):

* **Scene & Game Flow**: Initializes the warehouse scene, manages the red shipment button, runs the 3-second stability countdown, and updates cash balances.
* **Conveyor Spawner & Movement**: Controls continuous belt animation and spawns configured physics items (boxes, barrels, gas cylinders).
* **Physics Item Controller**: Handles drag-and-drop manipulation, shelf/floor stacking, and heavy-vs.-fragile crush/break behavior.
* **Hazard Systems**: Applies ventilation fan crosswinds and floor rumble/vibration forces to the playfield.
* **Audio & VFX Feedback**: Coordinates positional collision SFX, break SFX, shipment SFX, destruction particle bursts, and camera shake.

---

## Sprint 2 Status & Known Issues

* **Trello Tracking**: 19 items in **Done** and 1 item (**Drag-and-drop polish**, ~90%) in **Review / Polish**.
* **Deferred / Partial Items**: Main menu flow (partial/deferred) and pause/resume pacing controls (deferred).

### Known Issues
* Dragging an item near the side of the shelf can cause jittery physics interactions.
* Placing an item inside the shelf and pulling it back out can allow dragging outside warehouse bounds.
* Picking up an item from the conveyor belt and placing it back down stops it from resuming belt movement.
* Ground impact SFX can occasionally trigger more than once.
* Repeatedly pressing the shipment button can over-trigger shipment audio.

---

## Development Workflow

* **Methodology**: Individual Agile / Scrum project with tasks estimated using T-shirt sizing (`S`–`XL`) and tracked on Trello.
* **Version Control & QA**: Features are verified in Play Mode, integrated into the build, and committed to Git with Trello statuses updated.

---

## Author

* **Johannes Grcevic**
